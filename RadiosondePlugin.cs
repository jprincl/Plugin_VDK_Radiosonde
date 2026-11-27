using SDRSharp.Common;
using SDRSharp.Radio;
using System.IO;
using System.Windows.Forms;

namespace SDRSharp.Radiosonde
{
    public class RadiosondePlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private ISharpControl _control;
        private SondeProcessor _processor;
        private MapPanel _mapPanel;
        private ProcessorPanel _configGui;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "Radiosonde Decoder";

        public string Category => SharpConstants.CategoryNameFFT;

        public string MenuItemName => "Radiosonde Decoder";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            var dataFolder = Path.GetFullPath("Radiosonde");

            _processor = new SondeProcessor();
            _processor.CsvLog = Utils.GetBooleanSetting("plugin.sonde.csvLog", true);
            _processor.DebugLog = Utils.GetBooleanSetting("plugin.sonde.debugLog");
            _processor.LogFolder = Utils.GetStringSetting("plugin.sonde.logFolder", dataFolder);
            _processor.ExportFolder = Utils.GetStringSetting("plugin.sonde.exportFolder", Path.Combine(dataFolder, "Export"));
            _processor.ObserverLatitude = Utils.GetDoubleSetting("plugin.sonde.observerLatitude", 0.0);
            _processor.ObserverLongitude = Utils.GetDoubleSetting("plugin.sonde.observerLongitude", 0.0);
            _processor.ObserverAltitude = Utils.GetDoubleSetting("plugin.sonde.observerAltitude", 0.0);
            _processor.Tcp.Host = Utils.GetStringSetting("plugin.sonde.tcpHost", "localhost");
            _processor.Tcp.Port = Utils.GetIntSetting("plugin.sonde.tcpPort", 50000);
            _processor.Tcp.Enabled = Utils.GetBooleanSetting("plugin.sonde.tcpEnabled");

            _control.RegisterStreamHook(_processor, ProcessorType.PreIF);

            _mapPanel = new MapPanel(_control, _processor, dataFolder);
            _control.RegisterFrontControl(_mapPanel, PluginPosition.Right);

            _processor.Enabled = Utils.GetBooleanSetting("plugin.sonde.enabled");
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.sonde.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.sonde.csvLog", _processor.CsvLog);
            Utils.SaveSetting("plugin.sonde.debugLog", _processor.DebugLog);
            Utils.SaveSetting("plugin.sonde.logFolder", _processor.LogFolder);
            Utils.SaveSetting("plugin.sonde.exportFolder", _processor.ExportFolder);
            Utils.SaveSetting("plugin.sonde.observerLatitude", _processor.ObserverLatitude);
            Utils.SaveSetting("plugin.sonde.observerLongitude", _processor.ObserverLongitude);
            Utils.SaveSetting("plugin.sonde.observerAltitude", _processor.ObserverAltitude);
            Utils.SaveSetting("plugin.sonde.tcpEnabled", _processor.Tcp.Enabled);
            Utils.SaveSetting("plugin.sonde.tcpHost", _processor.Tcp.Host);
            Utils.SaveSetting("plugin.sonde.tcpPort", _processor.Tcp.Port);

            _processor.Enabled = false;
            if (_configGui != null)
            {
                _configGui.StopRefresh();
            }
            _mapPanel.StopMap();

            _processor.Dispose();
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor, _control, _mapPanel);
            }
        }
    }
}
