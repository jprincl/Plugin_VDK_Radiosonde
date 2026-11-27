// Radiosonde map page. The host (MapPanel) sends JSON messages through window.chrome.webview; the page sends
// commands back with postMessage. Point arrays: [timeUtc, lat, lon, alt, climb, speed, heading, temp, rh, pressure,
// pressureEstimated, sats, battery, frame]; null = no value.
(function () {
    "use strict";

    var P_TIME = 0, P_LAT = 1, P_LON = 2, P_ALT = 3, P_CLIMB = 4, P_SPEED = 5, P_HEADING = 6, P_TEMP = 7, P_RH = 8,
        P_PRESSURE = 9, P_PEST = 10, P_SATS = 11, P_BATT = 12, P_FRAME = 13;
    var ASCENT_COLOR = "#dc143c";
    var DESCENT_COLOR = "#1478dc";
    var OBSERVER_COLOR = "#2e8b57";
    var INACTIVE_OPACITY = 0.35;
    var WIND_LAYER = 250; // m, WindProfile.LayerThickness

    var host = window.chrome && window.chrome.webview ? window.chrome.webview : null;
    var renderer = L.canvas({ padding: 0.2, tolerance: 6 });
    var map = L.map("map", { preferCanvas: true, renderer: renderer, zoomControl: true }).setView([50.0, 14.0], 7);

    var osm = L.tileLayer("https://radiosonde.local/tiles/osm/{z}/{x}/{y}.png", {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    });
    var topo = L.tileLayer("https://radiosonde.local/tiles/topo/{z}/{x}/{y}.png", {
        maxZoom: 17,
        attribution: 'Map data: &copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors, SRTM | Map style: &copy; <a href="https://opentopomap.org">OpenTopoMap</a> (<a href="https://creativecommons.org/licenses/by-sa/3.0/">CC-BY-SA</a>)'
    });
    osm.addTo(map);
    L.control.layers({ "OpenStreetMap": osm, "OpenTopoMap": topo }, null, { position: "topright" }).addTo(map);
    L.control.scale({ imperial: false }).addTo(map);

    var tracks = {}; // serial -> track
    var order = [];
    var activeSerial = "";
    var follow = true;
    var observer = null; // { lat, lon, alt }
    var observerMarker = null;
    var observerLine = null;

    // ---- helpers ----------------------------------------------------------------------------------------------

    function fmt(value, digits, unit) {
        if (value === null || value === undefined || isNaN(value)) {
            return "-";
        }
        return value.toFixed(digits) + unit;
    }

    function signed(value, digits, unit) {
        if (value === null || value === undefined || isNaN(value)) {
            return "-";
        }
        return (value > 0 ? "+" : "") + value.toFixed(digits) + unit;
    }

    function timeText(p) {
        return p[P_TIME] ? p[P_TIME].replace("T", " ").replace("Z", " UTC") : "-";
    }

    function send(command, serial) {
        if (host) {
            host.postMessage({ cmd: command, serial: serial || null });
        }
    }

    // WGS84 look angles (Geodesy.LookAngles): azimuth deg, elevation deg, range m.
    function lookAngles(lat, lon, alt, lat0, lon0, alt0) {
        var a = 6378137.0, f = 1 / 298.257223563, e2 = f * (2 - f), d = Math.PI / 180;
        function ecef(la, lo, h) {
            var s = Math.sin(la * d), n = a / Math.sqrt(1 - e2 * s * s);
            return [(n + h) * Math.cos(la * d) * Math.cos(lo * d), (n + h) * Math.cos(la * d) * Math.sin(lo * d), (n * (1 - e2) + h) * s];
        }
        var p = ecef(lat, lon, alt), o = ecef(lat0, lon0, alt0);
        var dx = p[0] - o[0], dy = p[1] - o[1], dz = p[2] - o[2];
        var sl = Math.sin(lat0 * d), cl = Math.cos(lat0 * d), so = Math.sin(lon0 * d), co = Math.cos(lon0 * d);
        var east = -so * dx + co * dy;
        var north = -sl * co * dx - sl * so * dy + cl * dz;
        var up = cl * co * dx + cl * so * dy + sl * dz;
        var az = Math.atan2(east, north) / d;
        if (az < 0) {
            az += 360;
        }
        return { az: az, el: Math.atan2(up, Math.sqrt(east * east + north * north)) / d, range: Math.sqrt(east * east + north * north + up * up) };
    }

    // ---- icons ------------------------------------------------------------------------------------------------

    function sondeIcon(phase, active) {
        var color = phase === "descent" ? DESCENT_COLOR : (phase === "landed" ? "#808080" : ASCENT_COLOR);
        var opacity = active ? 1 : 0.5;
        var svg;
        if (phase === "descent") {
            // parachute
            svg = '<svg xmlns="http://www.w3.org/2000/svg" width="28" height="36" viewBox="0 0 28 36" opacity="' + opacity + '">' +
                '<path d="M2 14 A12 12 0 0 1 26 14 Z" fill="' + color + '" stroke="#000" stroke-width="1"/>' +
                '<path d="M2 14 L14 30 M26 14 L14 30 M14 14 L14 30" stroke="#000" stroke-width="1"/>' +
                '<rect x="11" y="29" width="6" height="6" fill="#ffffff" stroke="#000" stroke-width="1"/></svg>';
        } else if (phase === "landed") {
            svg = '<svg xmlns="http://www.w3.org/2000/svg" width="28" height="36" viewBox="0 0 28 36" opacity="' + opacity + '">' +
                '<rect x="8" y="22" width="12" height="12" fill="' + color + '" stroke="#000" stroke-width="1"/>' +
                '<path d="M6 20 L22 36 M22 20 L6 36" stroke="#000" stroke-width="2"/></svg>';
        } else {
            // balloon
            svg = '<svg xmlns="http://www.w3.org/2000/svg" width="28" height="36" viewBox="0 0 28 36" opacity="' + opacity + '">' +
                '<ellipse cx="14" cy="11" rx="10" ry="11" fill="' + color + '" stroke="#000" stroke-width="1"/>' +
                '<path d="M14 22 L14 30" stroke="#000" stroke-width="1"/>' +
                '<rect x="11" y="29" width="6" height="6" fill="#ffffff" stroke="#000" stroke-width="1"/></svg>';
        }
        return L.divIcon({ className: "sonde-icon", html: svg, iconSize: [28, 36], iconAnchor: [14, 35], popupAnchor: [0, -30], tooltipAnchor: [14, -18] });
    }

    function pinIcon(text, color) {
        var svg = '<svg xmlns="http://www.w3.org/2000/svg" width="22" height="30" viewBox="0 0 22 30">' +
            '<path d="M11 29 C11 29 1 16 1 10 A10 10 0 0 1 21 10 C21 16 11 29 11 29 Z" fill="' + color + '" stroke="#000" stroke-width="1"/>' +
            '<text x="11" y="14" font-size="10" font-family="Segoe UI" font-weight="700" text-anchor="middle" fill="#fff">' + text + '</text></svg>';
        return L.divIcon({ className: "sonde-icon", html: svg, iconSize: [22, 30], iconAnchor: [11, 29], popupAnchor: [0, -26] });
    }

    // ---- telemetry text -----------------------------------------------------------------------------------------

    function windText(track, alt) {
        var layer = Math.floor(alt / WIND_LAYER);
        var w = track.wind[layer];
        if (!w) {
            return "-";
        }
        return w[1].toFixed(1) + " m/s from " + w[2].toFixed(0) + "° (" + (layer * WIND_LAYER) + "-" + ((layer + 1) * WIND_LAYER) + " m)";
    }

    function row(name, value) {
        return "<tr><td>" + name + "</td><td class=\"value\">" + value + "</td></tr>";
    }

    function popupHtml(track, p, title) {
        var pressure = fmt(p[P_PRESSURE], 1, " hPa") + (p[P_PEST] ? " (est.)" : "");
        return "<b>" + track.serial + "</b> " + title + "<table class=\"telemetry\">" +
            row("Time", timeText(p)) +
            row("Frame", p[P_FRAME] !== null ? "#" + p[P_FRAME] : "-") +
            row("Latitude", fmt(p[P_LAT], 5, "°")) +
            row("Longitude", fmt(p[P_LON], 5, "°")) +
            row("Altitude", fmt(p[P_ALT], 0, " m")) +
            row("Climb", signed(p[P_CLIMB], 1, " m/s")) +
            row("Speed", fmt(p[P_SPEED], 1, " m/s") + " (" + fmt(p[P_SPEED] * 3.6, 0, " km/h") + ")") +
            row("Heading", fmt(p[P_HEADING], 0, "°")) +
            row("Temperature", fmt(p[P_TEMP], 1, " °C")) +
            row("Humidity", fmt(p[P_RH], 0, " %")) +
            row("Pressure", pressure) +
            row("Satellites", p[P_SATS] !== null ? p[P_SATS] : "-") +
            row("Battery", fmt(p[P_BATT], 1, " V")) +
            row("Wind (ascent)", windText(track, p[P_ALT])) +
            "</table>";
    }

    function tooltipText(p) {
        return fmt(p[P_ALT], 0, " m") + ", " + signed(p[P_CLIMB], 1, " m/s") + ", " + fmt(p[P_SPEED], 1, " m/s") + "<br>" + timeText(p);
    }

    // ---- tracks -------------------------------------------------------------------------------------------------

    function createTrack(serial) {
        var t = {
            serial: serial,
            pts: [],
            burst: -1,
            phase: "unknown",
            maxAlt: null,
            wind: {},
            ascent: L.polyline([], { color: ASCENT_COLOR, weight: 3, renderer: renderer }).addTo(map),
            descent: L.polyline([], { color: DESCENT_COLOR, weight: 3, renderer: renderer }).addTo(map),
            marker: null,
            launch: null,
            burstMarker: null
        };
        t.ascent.on("click", function (e) { pointPopup(t, e.latlng); });
        t.descent.on("click", function (e) { pointPopup(t, e.latlng); });
        tracks[serial] = t;
        order.push(serial);
        return t;
    }

    function pointPopup(track, latlng) {
        var best = -1, bestDistance = Infinity;
        for (var i = 0; i < track.pts.length; i++) {
            var p = track.pts[i];
            var dLat = p[P_LAT] - latlng.lat, dLon = (p[P_LON] - latlng.lng) * Math.cos(latlng.lat * Math.PI / 180);
            var distance = dLat * dLat + dLon * dLon;
            if (distance < bestDistance) {
                bestDistance = distance;
                best = i;
            }
        }
        if (best >= 0) {
            var p2 = track.pts[best];
            L.popup().setLatLng([p2[P_LAT], p2[P_LON]]).setContent(popupHtml(track, p2, "track point")).openOn(map);
        }
    }

    function splitLines(t) {
        var ascent = [], descent = [];
        for (var i = 0; i < t.pts.length; i++) {
            var ll = [t.pts[i][P_LAT], t.pts[i][P_LON]];
            if (t.burst < 0 || i <= t.burst) {
                ascent.push(ll);
            }
            if (t.burst >= 0 && i >= t.burst) {
                descent.push(ll);
            }
        }
        t.ascent.setLatLngs(ascent);
        t.descent.setLatLngs(descent);
    }

    function updateMarker(t) {
        var last = t.pts[t.pts.length - 1];
        var active = t.serial === activeSerial;
        if (!t.marker) {
            t.marker = L.marker([last[P_LAT], last[P_LON]], { icon: sondeIcon(t.phase, active), zIndexOffset: 1000 }).addTo(map);
            t.marker.bindTooltip("", { direction: "right" });
            t.marker.on("click", function () {
                t.marker.bindPopup(popupHtml(t, t.pts[t.pts.length - 1], "last position")).openPopup();
            });
        } else {
            t.marker.setLatLng([last[P_LAT], last[P_LON]]);
        }
        t.marker.setTooltipContent("<b>" + t.serial + "</b><br>" + tooltipText(last));
        if (!t.launch) {
            var first = t.pts[0];
            t.launch = L.marker([first[P_LAT], first[P_LON]], { icon: pinIcon("S", "#2e8b57") }).addTo(map);
            t.launch.on("click", function () {
                t.launch.bindPopup(popupHtml(t, t.pts[0], "launch (first position)")).openPopup();
            });
        }
    }

    function updateBurst(t) {
        if (t.burst >= 0 && t.burst < t.pts.length) {
            var b = t.pts[t.burst];
            if (!t.burstMarker) {
                t.burstMarker = L.marker([b[P_LAT], b[P_LON]], { icon: pinIcon("B", "#ff8c00") }).addTo(map);
            } else {
                t.burstMarker.setLatLng([b[P_LAT], b[P_LON]]);
            }
            t.burstMarker.unbindPopup();
            t.burstMarker.bindPopup(popupHtml(t, b, "burst, " + fmt(b[P_ALT], 0, " m")));
            t.burstMarker.bindTooltip("Burst " + fmt(b[P_ALT], 0, " m"));
        }
    }

    function applyStyles() {
        for (var i = 0; i < order.length; i++) {
            var t = tracks[order[i]];
            var active = t.serial === activeSerial;
            var opacity = active ? 1 : INACTIVE_OPACITY;
            t.ascent.setStyle({ opacity: opacity, weight: active ? 4 : 2 });
            t.descent.setStyle({ opacity: opacity, weight: active ? 4 : 2 });
            if (t.marker) {
                t.marker.setIcon(sondeIcon(t.phase, active));
                t.marker.setZIndexOffset(active ? 2000 : 1000);
            }
        }
        if (activeSerial && tracks[activeSerial]) {
            tracks[activeSerial].ascent.bringToFront();
            tracks[activeSerial].descent.bringToFront();
        }
        updateLegend();
        updateObserver();
    }

    function clearAll() {
        for (var i = 0; i < order.length; i++) {
            var t = tracks[order[i]];
            map.removeLayer(t.ascent);
            map.removeLayer(t.descent);
            if (t.marker) {
                map.removeLayer(t.marker);
            }
            if (t.launch) {
                map.removeLayer(t.launch);
            }
            if (t.burstMarker) {
                map.removeLayer(t.burstMarker);
            }
        }
        tracks = {};
        order = [];
        activeSerial = "";
        updateLegend();
        updateObserver();
    }

    // ---- observer -----------------------------------------------------------------------------------------------

    var infoControl = L.control({ position: "bottomright" });
    infoControl.onAdd = function () {
        this._div = L.DomUtil.create("div", "panel");
        this._div.style.display = "none";
        return this._div;
    };
    infoControl.addTo(map);

    function updateObserver() {
        if (!observer) {
            if (observerMarker) {
                map.removeLayer(observerMarker);
                observerMarker = null;
            }
            if (observerLine) {
                map.removeLayer(observerLine);
                observerLine = null;
            }
            infoControl._div.style.display = "none";
            return;
        }
        if (!observerMarker) {
            observerMarker = L.circleMarker([observer.lat, observer.lon], { radius: 7, color: "#000", weight: 1, fillColor: OBSERVER_COLOR, fillOpacity: 1 }).addTo(map);
            observerMarker.bindTooltip("My position");
        } else {
            observerMarker.setLatLng([observer.lat, observer.lon]);
        }
        var t = tracks[activeSerial];
        if (!t || t.pts.length === 0) {
            if (observerLine) {
                map.removeLayer(observerLine);
                observerLine = null;
            }
            infoControl._div.style.display = "none";
            return;
        }
        var last = t.pts[t.pts.length - 1];
        var latlngs = [[observer.lat, observer.lon], [last[P_LAT], last[P_LON]]];
        if (!observerLine) {
            observerLine = L.polyline(latlngs, { color: OBSERVER_COLOR, weight: 2, dashArray: "6 6", renderer: renderer, interactive: false }).addTo(map);
        } else {
            observerLine.setLatLngs(latlngs);
        }
        var look = lookAngles(last[P_LAT], last[P_LON], last[P_ALT], observer.lat, observer.lon, observer.alt);
        infoControl._div.style.display = "block";
        infoControl._div.innerHTML = "<b>" + t.serial + "</b> from my position<br>Distance " + (look.range / 1000).toFixed(2) + " km<br>Azimuth " +
            look.az.toFixed(1) + "°<br>Elevation " + look.el.toFixed(1) + "°";
    }

    // ---- legend -------------------------------------------------------------------------------------------------

    var legend = L.control({ position: "bottomleft" });
    legend.onAdd = function () {
        this._div = L.DomUtil.create("div", "panel legend");
        L.DomEvent.disableClickPropagation(this._div);
        return this._div;
    };
    legend.addTo(map);

    function updateLegend() {
        var div = legend._div;
        if (order.length === 0) {
            div.style.display = "none";
            return;
        }
        div.style.display = "block";
        var html = "<span class=\"swatch\" style=\"background:" + ASCENT_COLOR + "\"></span>ascent " +
            "<span class=\"swatch\" style=\"background:" + DESCENT_COLOR + "\"></span>descent";
        for (var i = 0; i < order.length; i++) {
            var t = tracks[order[i]];
            var last = t.pts[t.pts.length - 1];
            html += "<div class=\"item" + (t.serial === activeSerial ? " active" : "") + "\" data-serial=\"" + t.serial + "\">" +
                t.serial + " - " + t.phase + ", " + fmt(last ? last[P_ALT] : NaN, 0, " m") + "</div>";
        }
        div.innerHTML = html;
        var items = div.querySelectorAll(".item");
        for (var j = 0; j < items.length; j++) {
            items[j].onclick = function () {
                var t2 = tracks[this.getAttribute("data-serial")];
                if (t2 && t2.pts.length > 0) {
                    var p = t2.pts[t2.pts.length - 1];
                    map.panTo([p[P_LAT], p[P_LON]]);
                }
            };
        }
    }

    // ---- toolbar ------------------------------------------------------------------------------------------------

    var toolbar = L.control({ position: "topleft" });
    var followButton;
    toolbar.onAdd = function () {
        var div = L.DomUtil.create("div", "leaflet-bar toolbar");
        function button(text, title, handler) {
            var a = L.DomUtil.create("a", "", div);
            a.href = "#";
            a.textContent = text;
            a.title = title;
            L.DomEvent.on(a, "click", function (e) {
                L.DomEvent.preventDefault(e);
                L.DomEvent.stopPropagation(e);
                handler();
            });
            return a;
        }
        followButton = button("Follow", "Follow the sonde (a manual pan stops following)", function () {
            setFollow(!follow);
            if (follow) {
                panToActive();
            }
        });
        button("Me", "Centre the map on my position", function () {
            if (observer) {
                setFollow(false);
                map.panTo([observer.lat, observer.lon]);
            }
        });
        button("Clear", "Clear all tracks", function () { send("clear"); });
        button("GPX", "Export the active track as GPX", function () { send("gpx", activeSerial); });
        button("KML", "Export the active track as KML", function () { send("kml", activeSerial); });
        L.DomEvent.disableClickPropagation(div);
        return div;
    };
    toolbar.addTo(map);

    function setFollow(value) {
        follow = value;
        followButton.className = follow ? "on" : "";
    }
    setFollow(true);

    map.on("dragstart", function () {
        setFollow(false);
    });

    function panToActive() {
        var t = tracks[activeSerial];
        if (t && t.pts.length > 0) {
            var p = t.pts[t.pts.length - 1];
            map.panTo([p[P_LAT], p[P_LON]], { animate: true });
        }
    }

    // ---- messages from the host --------------------------------------------------------------------------------

    function onPoints(m) {
        var t = tracks[m.serial] || createTrack(m.serial);
        var firstFix = t.pts.length === 0;
        for (var i = 0; i < m.pts.length; i++) {
            var p = m.pts[i];
            t.pts.push(p);
            if (t.burst < 0) {
                t.ascent.addLatLng([p[P_LAT], p[P_LON]]);
            } else {
                t.descent.addLatLng([p[P_LAT], p[P_LON]]);
            }
        }
        if (t.pts.length > 0) {
            updateMarker(t);
            if (m.serial === activeSerial && follow) {
                if (firstFix) {
                    map.setView([t.pts[t.pts.length - 1][P_LAT], t.pts[t.pts.length - 1][P_LON]], Math.max(map.getZoom(), 10));
                } else {
                    panToActive();
                }
            }
        }
        updateLegend();
        if (m.serial === activeSerial) {
            updateObserver();
        }
    }

    function onTrack(m) {
        var t = tracks[m.serial] || createTrack(m.serial);
        var burstChanged = t.burst !== m.burst;
        t.burst = m.burst;
        t.phase = m.phase;
        t.maxAlt = m.maxAlt;
        t.wind = {};
        for (var i = 0; i < m.wind.length; i++) {
            t.wind[m.wind[i][0]] = m.wind[i];
        }
        if (burstChanged) {
            splitLines(t);
        }
        updateBurst(t);
        if (t.marker) {
            t.marker.setIcon(sondeIcon(t.phase, t.serial === activeSerial));
        }
        updateLegend();
    }

    function onMessage(m) {
        switch (m.type) {
            case "reset":
                clearAll();
                break;
            case "theme":
                document.body.className = m.dark ? "dark" : "";
                break;
            case "observer":
                observer = m.set ? { lat: m.lat, lon: m.lon, alt: m.alt } : null;
                updateObserver();
                break;
            case "points":
                onPoints(m);
                break;
            case "track":
                onTrack(m);
                break;
            case "active":
                activeSerial = m.serial;
                applyStyles();
                if (follow) {
                    panToActive();
                }
                updateObserver();
                break;
        }
    }

    if (host) {
        host.addEventListener("message", function (e) {
            onMessage(e.data);
        });
        send("ready");
    }
})();
