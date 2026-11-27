using System;
using System.IO;
using System.Windows.Forms;

namespace SDRSharp.Radiosonde
{
    // The GPX / KML export command shared by the plugin panel and the map: asks for the file (default name
    // <serial>_<date>, default folder the processor's ExportFolder), writes it on the UI thread.
    public static class TrackExport
    {
        // serial: the track to export; null = the sonde heard last.
        public static void Run(IWin32Window owner, SondeProcessor processor, string serial, bool kml)
        {
            var track = TrackSnapshot.Take(processor.Tracks, serial);
            if (track == null)
            {
                MessageBox.Show(owner, "No track to export: no position has been decoded yet.", "Radiosonde Decoder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var extension = kml ? "kml" : "gpx";
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = kml ? "KML files (*.kml)|*.kml" : "GPX files (*.gpx)|*.gpx";
                dialog.FileName = TrackExporter.FileName(track, extension);
                var folder = processor.ExportFolder;
                try
                {
                    Directory.CreateDirectory(folder);
                    dialog.InitialDirectory = folder;
                }
                catch (Exception)
                {
                    // An unusable folder: the dialog opens where Windows chooses.
                }
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    if (kml)
                    {
                        TrackExporter.WriteKml(dialog.FileName, track);
                    }
                    else
                    {
                        TrackExporter.WriteGpx(dialog.FileName, track);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "Export failed: " + ex.Message, "Radiosonde Decoder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
