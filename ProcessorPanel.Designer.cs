namespace SDRSharp.Radiosonde
{
    partial class ProcessorPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            folderTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            enableCheckBox = new System.Windows.Forms.CheckBox();
            statusLabel = new System.Windows.Forms.Label();
            framesCaption = new System.Windows.Forms.Label();
            framesLabel = new System.Windows.Forms.Label();
            correctionsCaption = new System.Windows.Forms.Label();
            correctionsLabel = new System.Windows.Forms.Label();
            crcCaption = new System.Windows.Forms.Label();
            crcLabel = new System.Windows.Forms.Label();
            frameCaption = new System.Windows.Forms.Label();
            frameLabel = new System.Windows.Forms.Label();
            offsetCaption = new System.Windows.Forms.Label();
            offsetLabel = new System.Windows.Forms.Label();
            typeCaption = new System.Windows.Forms.Label();
            typeLabel = new System.Windows.Forms.Label();
            serialCaption = new System.Windows.Forms.Label();
            serialLabel = new System.Windows.Forms.Label();
            batteryCaption = new System.Windows.Forms.Label();
            batteryLabel = new System.Windows.Forms.Label();
            burstKillCaption = new System.Windows.Forms.Label();
            burstKillLabel = new System.Windows.Forms.Label();
            timeCaption = new System.Windows.Forms.Label();
            timeLabel = new System.Windows.Forms.Label();
            latitudeCaption = new System.Windows.Forms.Label();
            latitudeLabel = new System.Windows.Forms.Label();
            longitudeCaption = new System.Windows.Forms.Label();
            longitudeLabel = new System.Windows.Forms.Label();
            altitudeCaption = new System.Windows.Forms.Label();
            altitudeLabel = new System.Windows.Forms.Label();
            climbCaption = new System.Windows.Forms.Label();
            climbLabel = new System.Windows.Forms.Label();
            speedCaption = new System.Windows.Forms.Label();
            speedLabel = new System.Windows.Forms.Label();
            headingCaption = new System.Windows.Forms.Label();
            headingLabel = new System.Windows.Forms.Label();
            satellitesCaption = new System.Windows.Forms.Label();
            satellitesLabel = new System.Windows.Forms.Label();
            temperatureCaption = new System.Windows.Forms.Label();
            temperatureLabel = new System.Windows.Forms.Label();
            humidityCaption = new System.Windows.Forms.Label();
            humidityLabel = new System.Windows.Forms.Label();
            dewPointCaption = new System.Windows.Forms.Label();
            dewPointLabel = new System.Windows.Forms.Label();
            pressureCaption = new System.Windows.Forms.Label();
            pressureLabel = new System.Windows.Forms.Label();
            calibrationCaption = new System.Windows.Forms.Label();
            calibrationLabel = new System.Windows.Forms.Label();
            distanceCaption = new System.Windows.Forms.Label();
            distanceLabel = new System.Windows.Forms.Label();
            azimuthCaption = new System.Windows.Forms.Label();
            azimuthLabel = new System.Windows.Forms.Label();
            elevationCaption = new System.Windows.Forms.Label();
            elevationLabel = new System.Windows.Forms.Label();
            myLatitudeCaption = new System.Windows.Forms.Label();
            myLatitudeNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            myLongitudeCaption = new System.Windows.Forms.Label();
            myLongitudeNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            myAltitudeCaption = new System.Windows.Forms.Label();
            myAltitudeNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            csvLogCheckBox = new System.Windows.Forms.CheckBox();
            debugLogCheckBox = new System.Windows.Forms.CheckBox();
            logFolderCaption = new System.Windows.Forms.Label();
            logFolderTextBox = new SDRSharp.PanView.DoubleBufferedTextBox();
            browseButton = new System.Windows.Forms.Button();
            logCaption = new System.Windows.Forms.Label();
            logStatusLabel = new System.Windows.Forms.Label();
            resetButton = new System.Windows.Forms.Button();
            exportButton = new System.Windows.Forms.Button();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            exportFolderTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            tcpTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            actionsTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            exportFolderCaption = new System.Windows.Forms.Label();
            exportFolderTextBox = new SDRSharp.PanView.DoubleBufferedTextBox();
            exportBrowseButton = new System.Windows.Forms.Button();
            tcpCheckBox = new System.Windows.Forms.CheckBox();
            tcpHostTextBox = new SDRSharp.PanView.DoubleBufferedTextBox();
            tcpPortNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            tcpStatusCaption = new System.Windows.Forms.Label();
            tcpStatusLabel = new System.Windows.Forms.Label();
            mapCheckBox = new System.Windows.Forms.CheckBox();
            gpxButton = new System.Windows.Forms.Button();
            kmlButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)tcpPortNumericUpDown).BeginInit();
            exportFolderTableLayoutPanel.SuspendLayout();
            tcpTableLayoutPanel.SuspendLayout();
            actionsTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)myLatitudeNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)myLongitudeNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)myAltitudeNumericUpDown).BeginInit();
            mainTableLayoutPanel.SuspendLayout();
            folderTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // statusLabel
            //
            statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            statusLabel.AutoSize = true;
            statusLabel.Margin = new System.Windows.Forms.Padding(3);
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Off";
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // framesCaption
            //
            framesCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            framesCaption.AutoSize = true;
            framesCaption.Margin = new System.Windows.Forms.Padding(3);
            framesCaption.Name = "framesCaption";
            framesCaption.Text = "Frames Good / Bad";
            framesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // framesLabel
            //
            framesLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            framesLabel.AutoSize = true;
            framesLabel.Margin = new System.Windows.Forms.Padding(3);
            framesLabel.Name = "framesLabel";
            framesLabel.Text = "-";
            framesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // correctionsCaption
            //
            correctionsCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            correctionsCaption.AutoSize = true;
            correctionsCaption.Margin = new System.Windows.Forms.Padding(3);
            correctionsCaption.Name = "correctionsCaption";
            correctionsCaption.Text = "RS Corrections";
            correctionsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // correctionsLabel
            //
            correctionsLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            correctionsLabel.AutoSize = true;
            correctionsLabel.Margin = new System.Windows.Forms.Padding(3);
            correctionsLabel.Name = "correctionsLabel";
            correctionsLabel.Text = "-";
            correctionsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // crcCaption
            //
            crcCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            crcCaption.AutoSize = true;
            crcCaption.Margin = new System.Windows.Forms.Padding(3);
            crcCaption.Name = "crcCaption";
            crcCaption.Text = "Block CRC Errors";
            crcCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // crcLabel
            //
            crcLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            crcLabel.AutoSize = true;
            crcLabel.Margin = new System.Windows.Forms.Padding(3);
            crcLabel.Name = "crcLabel";
            crcLabel.Text = "-";
            crcLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // frameCaption
            //
            frameCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            frameCaption.AutoSize = true;
            frameCaption.Margin = new System.Windows.Forms.Padding(3);
            frameCaption.Name = "frameCaption";
            frameCaption.Text = "Frame";
            frameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // frameLabel
            //
            frameLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            frameLabel.AutoSize = true;
            frameLabel.Margin = new System.Windows.Forms.Padding(3);
            frameLabel.Name = "frameLabel";
            frameLabel.Text = "-";
            frameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // offsetCaption
            //
            offsetCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            offsetCaption.AutoSize = true;
            offsetCaption.Margin = new System.Windows.Forms.Padding(3);
            offsetCaption.Name = "offsetCaption";
            offsetCaption.Text = "Frequency Offset";
            offsetCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // offsetLabel
            //
            offsetLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            offsetLabel.AutoSize = true;
            offsetLabel.Margin = new System.Windows.Forms.Padding(3);
            offsetLabel.Name = "offsetLabel";
            offsetLabel.Text = "-";
            offsetLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // typeCaption
            //
            typeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            typeCaption.AutoSize = true;
            typeCaption.Margin = new System.Windows.Forms.Padding(3);
            typeCaption.Name = "typeCaption";
            typeCaption.Text = "Type";
            typeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // typeLabel
            //
            typeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            typeLabel.AutoSize = true;
            typeLabel.Margin = new System.Windows.Forms.Padding(3);
            typeLabel.Name = "typeLabel";
            typeLabel.Text = "-";
            typeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // serialCaption
            //
            serialCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            serialCaption.AutoSize = true;
            serialCaption.Margin = new System.Windows.Forms.Padding(3);
            serialCaption.Name = "serialCaption";
            serialCaption.Text = "Serial";
            serialCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // serialLabel
            //
            serialLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            serialLabel.AutoSize = true;
            serialLabel.Margin = new System.Windows.Forms.Padding(3);
            serialLabel.Name = "serialLabel";
            serialLabel.Text = "-";
            serialLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // batteryCaption
            //
            batteryCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            batteryCaption.AutoSize = true;
            batteryCaption.Margin = new System.Windows.Forms.Padding(3);
            batteryCaption.Name = "batteryCaption";
            batteryCaption.Text = "Battery";
            batteryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // batteryLabel
            //
            batteryLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            batteryLabel.AutoSize = true;
            batteryLabel.Margin = new System.Windows.Forms.Padding(3);
            batteryLabel.Name = "batteryLabel";
            batteryLabel.Text = "-";
            batteryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // burstKillCaption
            //
            burstKillCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            burstKillCaption.AutoSize = true;
            burstKillCaption.Margin = new System.Windows.Forms.Padding(3);
            burstKillCaption.Name = "burstKillCaption";
            burstKillCaption.Text = "Burst Kill Timer";
            burstKillCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // burstKillLabel
            //
            burstKillLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            burstKillLabel.AutoSize = true;
            burstKillLabel.Margin = new System.Windows.Forms.Padding(3);
            burstKillLabel.Name = "burstKillLabel";
            burstKillLabel.Text = "-";
            burstKillLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // timeCaption
            //
            timeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            timeCaption.AutoSize = true;
            timeCaption.Margin = new System.Windows.Forms.Padding(3);
            timeCaption.Name = "timeCaption";
            timeCaption.Text = "GPS Time";
            timeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // timeLabel
            //
            timeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            timeLabel.AutoSize = true;
            timeLabel.Margin = new System.Windows.Forms.Padding(3);
            timeLabel.Name = "timeLabel";
            timeLabel.Text = "-";
            timeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // latitudeCaption
            //
            latitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            latitudeCaption.AutoSize = true;
            latitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            latitudeCaption.Name = "latitudeCaption";
            latitudeCaption.Text = "Latitude";
            latitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // latitudeLabel
            //
            latitudeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            latitudeLabel.AutoSize = true;
            latitudeLabel.Margin = new System.Windows.Forms.Padding(3);
            latitudeLabel.Name = "latitudeLabel";
            latitudeLabel.Text = "-";
            latitudeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // longitudeCaption
            //
            longitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            longitudeCaption.AutoSize = true;
            longitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            longitudeCaption.Name = "longitudeCaption";
            longitudeCaption.Text = "Longitude";
            longitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // longitudeLabel
            //
            longitudeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            longitudeLabel.AutoSize = true;
            longitudeLabel.Margin = new System.Windows.Forms.Padding(3);
            longitudeLabel.Name = "longitudeLabel";
            longitudeLabel.Text = "-";
            longitudeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // altitudeCaption
            //
            altitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            altitudeCaption.AutoSize = true;
            altitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            altitudeCaption.Name = "altitudeCaption";
            altitudeCaption.Text = "Altitude";
            altitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // altitudeLabel
            //
            altitudeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            altitudeLabel.AutoSize = true;
            altitudeLabel.Margin = new System.Windows.Forms.Padding(3);
            altitudeLabel.Name = "altitudeLabel";
            altitudeLabel.Text = "-";
            altitudeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // climbCaption
            //
            climbCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            climbCaption.AutoSize = true;
            climbCaption.Margin = new System.Windows.Forms.Padding(3);
            climbCaption.Name = "climbCaption";
            climbCaption.Text = "Climb Rate";
            climbCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // climbLabel
            //
            climbLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            climbLabel.AutoSize = true;
            climbLabel.Margin = new System.Windows.Forms.Padding(3);
            climbLabel.Name = "climbLabel";
            climbLabel.Text = "-";
            climbLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // speedCaption
            //
            speedCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            speedCaption.AutoSize = true;
            speedCaption.Margin = new System.Windows.Forms.Padding(3);
            speedCaption.Name = "speedCaption";
            speedCaption.Text = "Speed";
            speedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // speedLabel
            //
            speedLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            speedLabel.AutoSize = true;
            speedLabel.Margin = new System.Windows.Forms.Padding(3);
            speedLabel.Name = "speedLabel";
            speedLabel.Text = "-";
            speedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // headingCaption
            //
            headingCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            headingCaption.AutoSize = true;
            headingCaption.Margin = new System.Windows.Forms.Padding(3);
            headingCaption.Name = "headingCaption";
            headingCaption.Text = "Heading";
            headingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // headingLabel
            //
            headingLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            headingLabel.AutoSize = true;
            headingLabel.Margin = new System.Windows.Forms.Padding(3);
            headingLabel.Name = "headingLabel";
            headingLabel.Text = "-";
            headingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // satellitesCaption
            //
            satellitesCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            satellitesCaption.AutoSize = true;
            satellitesCaption.Margin = new System.Windows.Forms.Padding(3);
            satellitesCaption.Name = "satellitesCaption";
            satellitesCaption.Text = "Satellites";
            satellitesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // satellitesLabel
            //
            satellitesLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            satellitesLabel.AutoSize = true;
            satellitesLabel.Margin = new System.Windows.Forms.Padding(3);
            satellitesLabel.Name = "satellitesLabel";
            satellitesLabel.Text = "-";
            satellitesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // temperatureCaption
            //
            temperatureCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            temperatureCaption.AutoSize = true;
            temperatureCaption.Margin = new System.Windows.Forms.Padding(3);
            temperatureCaption.Name = "temperatureCaption";
            temperatureCaption.Text = "Temperature";
            temperatureCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // temperatureLabel
            //
            temperatureLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            temperatureLabel.AutoSize = true;
            temperatureLabel.Margin = new System.Windows.Forms.Padding(3);
            temperatureLabel.Name = "temperatureLabel";
            temperatureLabel.Text = "-";
            temperatureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // humidityCaption
            //
            humidityCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            humidityCaption.AutoSize = true;
            humidityCaption.Margin = new System.Windows.Forms.Padding(3);
            humidityCaption.Name = "humidityCaption";
            humidityCaption.Text = "Humidity";
            humidityCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // humidityLabel
            //
            humidityLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            humidityLabel.AutoSize = true;
            humidityLabel.Margin = new System.Windows.Forms.Padding(3);
            humidityLabel.Name = "humidityLabel";
            humidityLabel.Text = "-";
            humidityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dewPointCaption
            //
            dewPointCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dewPointCaption.AutoSize = true;
            dewPointCaption.Margin = new System.Windows.Forms.Padding(3);
            dewPointCaption.Name = "dewPointCaption";
            dewPointCaption.Text = "Dew Point";
            dewPointCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dewPointLabel
            //
            dewPointLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            dewPointLabel.AutoSize = true;
            dewPointLabel.Margin = new System.Windows.Forms.Padding(3);
            dewPointLabel.Name = "dewPointLabel";
            dewPointLabel.Text = "-";
            dewPointLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pressureCaption
            //
            pressureCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pressureCaption.AutoSize = true;
            pressureCaption.Margin = new System.Windows.Forms.Padding(3);
            pressureCaption.Name = "pressureCaption";
            pressureCaption.Text = "Pressure";
            pressureCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pressureLabel
            //
            pressureLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            pressureLabel.AutoSize = true;
            pressureLabel.Margin = new System.Windows.Forms.Padding(3);
            pressureLabel.Name = "pressureLabel";
            pressureLabel.Text = "-";
            pressureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // calibrationCaption
            //
            calibrationCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            calibrationCaption.AutoSize = true;
            calibrationCaption.Margin = new System.Windows.Forms.Padding(3);
            calibrationCaption.Name = "calibrationCaption";
            calibrationCaption.Text = "Calibration";
            calibrationCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // calibrationLabel
            //
            calibrationLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            calibrationLabel.AutoSize = true;
            calibrationLabel.Margin = new System.Windows.Forms.Padding(3);
            calibrationLabel.Name = "calibrationLabel";
            calibrationLabel.Text = "-";
            calibrationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // distanceCaption
            //
            distanceCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            distanceCaption.AutoSize = true;
            distanceCaption.Margin = new System.Windows.Forms.Padding(3);
            distanceCaption.Name = "distanceCaption";
            distanceCaption.Text = "Distance";
            distanceCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // distanceLabel
            //
            distanceLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            distanceLabel.AutoSize = true;
            distanceLabel.Margin = new System.Windows.Forms.Padding(3);
            distanceLabel.Name = "distanceLabel";
            distanceLabel.Text = "-";
            distanceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // azimuthCaption
            //
            azimuthCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            azimuthCaption.AutoSize = true;
            azimuthCaption.Margin = new System.Windows.Forms.Padding(3);
            azimuthCaption.Name = "azimuthCaption";
            azimuthCaption.Text = "Azimuth";
            azimuthCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // azimuthLabel
            //
            azimuthLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            azimuthLabel.AutoSize = true;
            azimuthLabel.Margin = new System.Windows.Forms.Padding(3);
            azimuthLabel.Name = "azimuthLabel";
            azimuthLabel.Text = "-";
            azimuthLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // elevationCaption
            //
            elevationCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            elevationCaption.AutoSize = true;
            elevationCaption.Margin = new System.Windows.Forms.Padding(3);
            elevationCaption.Name = "elevationCaption";
            elevationCaption.Text = "Elevation";
            elevationCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // elevationLabel
            //
            elevationLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            elevationLabel.AutoSize = true;
            elevationLabel.Margin = new System.Windows.Forms.Padding(3);
            elevationLabel.Name = "elevationLabel";
            elevationLabel.Text = "-";
            elevationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // myLatitudeCaption
            //
            myLatitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myLatitudeCaption.AutoSize = true;
            myLatitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            myLatitudeCaption.Name = "myLatitudeCaption";
            myLatitudeCaption.Text = "My Latitude (\u00B0)";
            myLatitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // myLatitudeNumericUpDown
            //
            myLatitudeNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myLatitudeNumericUpDown.DecimalPlaces = 5;
            myLatitudeNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            myLatitudeNumericUpDown.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            myLatitudeNumericUpDown.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            myLatitudeNumericUpDown.Minimum = new decimal(new int[] { 90, 0, 0, -2147483648 });
            myLatitudeNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            myLatitudeNumericUpDown.Name = "myLatitudeNumericUpDown";
            myLatitudeNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            myLatitudeNumericUpDown.ValueChanged += myLatitudeNumericUpDown_ValueChanged;
            //
            // myLongitudeCaption
            //
            myLongitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myLongitudeCaption.AutoSize = true;
            myLongitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            myLongitudeCaption.Name = "myLongitudeCaption";
            myLongitudeCaption.Text = "My Longitude (\u00B0)";
            myLongitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // myLongitudeNumericUpDown
            //
            myLongitudeNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myLongitudeNumericUpDown.DecimalPlaces = 5;
            myLongitudeNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            myLongitudeNumericUpDown.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            myLongitudeNumericUpDown.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            myLongitudeNumericUpDown.Minimum = new decimal(new int[] { 180, 0, 0, -2147483648 });
            myLongitudeNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            myLongitudeNumericUpDown.Name = "myLongitudeNumericUpDown";
            myLongitudeNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            myLongitudeNumericUpDown.ValueChanged += myLongitudeNumericUpDown_ValueChanged;
            //
            // myAltitudeCaption
            //
            myAltitudeCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myAltitudeCaption.AutoSize = true;
            myAltitudeCaption.Margin = new System.Windows.Forms.Padding(3);
            myAltitudeCaption.Name = "myAltitudeCaption";
            myAltitudeCaption.Text = "My Altitude (m)";
            myAltitudeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // myAltitudeNumericUpDown
            //
            myAltitudeNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            myAltitudeNumericUpDown.DecimalPlaces = 0;
            myAltitudeNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            myAltitudeNumericUpDown.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            myAltitudeNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            myAltitudeNumericUpDown.Minimum = new decimal(new int[] { 500, 0, 0, -2147483648 });
            myAltitudeNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            myAltitudeNumericUpDown.Name = "myAltitudeNumericUpDown";
            myAltitudeNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            myAltitudeNumericUpDown.ValueChanged += myAltitudeNumericUpDown_ValueChanged;
            //
            // csvLogCheckBox
            //
            csvLogCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            csvLogCheckBox.AutoSize = true;
            csvLogCheckBox.Name = "csvLogCheckBox";
            csvLogCheckBox.Text = "CSV Log";
            csvLogCheckBox.CheckedChanged += csvLogCheckBox_CheckedChanged;
            //
            // debugLogCheckBox
            //
            debugLogCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            debugLogCheckBox.AutoSize = true;
            debugLogCheckBox.Name = "debugLogCheckBox";
            debugLogCheckBox.Text = "Debug Log";
            debugLogCheckBox.CheckedChanged += debugLogCheckBox_CheckedChanged;
            //
            // logFolderCaption
            //
            logFolderCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logFolderCaption.AutoSize = true;
            logFolderCaption.Margin = new System.Windows.Forms.Padding(3);
            logFolderCaption.Name = "logFolderCaption";
            logFolderCaption.Text = "Log Folder";
            logFolderCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // logFolderTextBox
            //
            logFolderTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logFolderTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            logFolderTextBox.Name = "logFolderTextBox";
            logFolderTextBox.Leave += logFolderTextBox_Leave;
            //
            // browseButton
            //
            browseButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            browseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            browseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            browseButton.Name = "browseButton";
            browseButton.Size = new System.Drawing.Size(32, 29);
            browseButton.Click += browseButton_Click;
            //
            // folderTableLayoutPanel
            //
            folderTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderTableLayoutPanel.AutoSize = true;
            folderTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            folderTableLayoutPanel.ColumnCount = 2;
            folderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            folderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            folderTableLayoutPanel.Controls.Add(logFolderTextBox, 0, 0);
            folderTableLayoutPanel.Controls.Add(browseButton, 1, 0);
            folderTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            folderTableLayoutPanel.Name = "folderTableLayoutPanel";
            folderTableLayoutPanel.RowCount = 1;
            folderTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // logCaption
            //
            logCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logCaption.AutoSize = true;
            logCaption.Margin = new System.Windows.Forms.Padding(3);
            logCaption.Name = "logCaption";
            logCaption.Text = "Log File";
            logCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // logStatusLabel
            //
            //
            // logStatusLabel
            //
            logStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logStatusLabel.AutoEllipsis = true;
            logStatusLabel.Margin = new System.Windows.Forms.Padding(3);
            logStatusLabel.Name = "logStatusLabel";
            logStatusLabel.Size = new System.Drawing.Size(150, 21);
            logStatusLabel.Text = "-";
            logStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // exportFolderCaption
            //
            exportFolderCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            exportFolderCaption.AutoSize = true;
            exportFolderCaption.Margin = new System.Windows.Forms.Padding(3);
            exportFolderCaption.Name = "exportFolderCaption";
            exportFolderCaption.Text = "Export Folder";
            exportFolderCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // exportFolderTextBox
            //
            exportFolderTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            exportFolderTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            exportFolderTextBox.Name = "exportFolderTextBox";
            exportFolderTextBox.Leave += exportFolderTextBox_Leave;
            //
            // exportBrowseButton
            //
            exportBrowseButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            exportBrowseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            exportBrowseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            exportBrowseButton.Name = "exportBrowseButton";
            exportBrowseButton.Size = new System.Drawing.Size(32, 29);
            exportBrowseButton.Click += exportBrowseButton_Click;
            //
            // exportFolderTableLayoutPanel
            //
            exportFolderTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            exportFolderTableLayoutPanel.AutoSize = true;
            exportFolderTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            exportFolderTableLayoutPanel.ColumnCount = 2;
            exportFolderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            exportFolderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            exportFolderTableLayoutPanel.Controls.Add(exportFolderTextBox, 0, 0);
            exportFolderTableLayoutPanel.Controls.Add(exportBrowseButton, 1, 0);
            exportFolderTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            exportFolderTableLayoutPanel.Name = "exportFolderTableLayoutPanel";
            exportFolderTableLayoutPanel.RowCount = 1;
            exportFolderTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // tcpCheckBox
            //
            tcpCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            tcpCheckBox.AutoSize = true;
            tcpCheckBox.Name = "tcpCheckBox";
            tcpCheckBox.Text = "TCP Output";
            tcpCheckBox.CheckedChanged += tcpCheckBox_CheckedChanged;
            //
            // tcpHostTextBox
            //
            tcpHostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcpHostTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            tcpHostTextBox.Name = "tcpHostTextBox";
            tcpHostTextBox.Leave += tcpHostTextBox_Leave;
            //
            // tcpPortNumericUpDown
            //
            tcpPortNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcpPortNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            tcpPortNumericUpDown.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            tcpPortNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            tcpPortNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            tcpPortNumericUpDown.Name = "tcpPortNumericUpDown";
            tcpPortNumericUpDown.Size = new System.Drawing.Size(80, 27);
            tcpPortNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            tcpPortNumericUpDown.Value = new decimal(new int[] { 50000, 0, 0, 0 });
            tcpPortNumericUpDown.ValueChanged += tcpPortNumericUpDown_ValueChanged;
            //
            // tcpTableLayoutPanel
            //
            tcpTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcpTableLayoutPanel.AutoSize = true;
            tcpTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tcpTableLayoutPanel.ColumnCount = 2;
            tcpTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tcpTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            tcpTableLayoutPanel.Controls.Add(tcpHostTextBox, 0, 0);
            tcpTableLayoutPanel.Controls.Add(tcpPortNumericUpDown, 1, 0);
            tcpTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            tcpTableLayoutPanel.Name = "tcpTableLayoutPanel";
            tcpTableLayoutPanel.RowCount = 1;
            tcpTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // tcpStatusCaption
            //
            tcpStatusCaption.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcpStatusCaption.AutoSize = true;
            tcpStatusCaption.Margin = new System.Windows.Forms.Padding(3);
            tcpStatusCaption.Name = "tcpStatusCaption";
            tcpStatusCaption.Text = "TCP Status";
            tcpStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tcpStatusLabel
            //
            tcpStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcpStatusLabel.AutoEllipsis = true;
            tcpStatusLabel.Margin = new System.Windows.Forms.Padding(3);
            tcpStatusLabel.Name = "tcpStatusLabel";
            tcpStatusLabel.Size = new System.Drawing.Size(150, 21);
            tcpStatusLabel.Text = "-";
            tcpStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // resetButton
            //
            resetButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            resetButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            resetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resetButton.Margin = new System.Windows.Forms.Padding(3);
            resetButton.Name = "resetButton";
            resetButton.Size = new System.Drawing.Size(40, 40);
            resetButton.Click += resetButton_Click;
            //
            // exportButton
            //
            exportButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            exportButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            exportButton.Margin = new System.Windows.Forms.Padding(3);
            exportButton.Name = "exportButton";
            exportButton.Size = new System.Drawing.Size(40, 40);
            exportButton.Click += exportButton_Click;
            //
            // gpxButton
            //
            gpxButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            gpxButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            gpxButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            gpxButton.Margin = new System.Windows.Forms.Padding(3);
            gpxButton.Name = "gpxButton";
            gpxButton.Size = new System.Drawing.Size(40, 40);
            gpxButton.Click += gpxButton_Click;
            //
            // kmlButton
            //
            kmlButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            kmlButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            kmlButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            kmlButton.Margin = new System.Windows.Forms.Padding(3);
            kmlButton.Name = "kmlButton";
            kmlButton.Size = new System.Drawing.Size(40, 40);
            kmlButton.Click += kmlButton_Click;
            gpxButton.Text = "GPX";
            kmlButton.Text = "KML";
            //
            // mapCheckBox
            //
            mapCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mapCheckBox.Appearance = System.Windows.Forms.Appearance.Button;
            mapCheckBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            mapCheckBox.FlatAppearance.BorderSize = 0;
            mapCheckBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            mapCheckBox.Margin = new System.Windows.Forms.Padding(3);
            mapCheckBox.Name = "mapCheckBox";
            mapCheckBox.Size = new System.Drawing.Size(40, 40);
            mapCheckBox.CheckedChanged += mapCheckBox_CheckedChanged;
            //
            // actionsTableLayoutPanel
            //
            actionsTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            actionsTableLayoutPanel.AutoSize = true;
            actionsTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            actionsTableLayoutPanel.ColumnCount = 5;
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            actionsTableLayoutPanel.Controls.Add(resetButton, 0, 0);
            actionsTableLayoutPanel.Controls.Add(exportButton, 1, 0);
            actionsTableLayoutPanel.Controls.Add(mapCheckBox, 2, 0);
            actionsTableLayoutPanel.Controls.Add(gpxButton, 3, 0);
            actionsTableLayoutPanel.Controls.Add(kmlButton, 4, 0);
            actionsTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            actionsTableLayoutPanel.Name = "actionsTableLayoutPanel";
            actionsTableLayoutPanel.RowCount = 1;
            actionsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.AutoSize = true;
            mainTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(statusLabel, 1, 0);
            mainTableLayoutPanel.Controls.Add(framesCaption, 0, 1);
            mainTableLayoutPanel.Controls.Add(framesLabel, 1, 1);
            mainTableLayoutPanel.Controls.Add(correctionsCaption, 0, 2);
            mainTableLayoutPanel.Controls.Add(correctionsLabel, 1, 2);
            mainTableLayoutPanel.Controls.Add(crcCaption, 0, 3);
            mainTableLayoutPanel.Controls.Add(crcLabel, 1, 3);
            mainTableLayoutPanel.Controls.Add(frameCaption, 0, 4);
            mainTableLayoutPanel.Controls.Add(frameLabel, 1, 4);
            mainTableLayoutPanel.Controls.Add(offsetCaption, 0, 5);
            mainTableLayoutPanel.Controls.Add(offsetLabel, 1, 5);
            mainTableLayoutPanel.Controls.Add(typeCaption, 0, 6);
            mainTableLayoutPanel.Controls.Add(typeLabel, 1, 6);
            mainTableLayoutPanel.Controls.Add(serialCaption, 0, 7);
            mainTableLayoutPanel.Controls.Add(serialLabel, 1, 7);
            mainTableLayoutPanel.Controls.Add(batteryCaption, 0, 8);
            mainTableLayoutPanel.Controls.Add(batteryLabel, 1, 8);
            mainTableLayoutPanel.Controls.Add(burstKillCaption, 0, 9);
            mainTableLayoutPanel.Controls.Add(burstKillLabel, 1, 9);
            mainTableLayoutPanel.Controls.Add(timeCaption, 0, 10);
            mainTableLayoutPanel.Controls.Add(timeLabel, 1, 10);
            mainTableLayoutPanel.Controls.Add(latitudeCaption, 0, 11);
            mainTableLayoutPanel.Controls.Add(latitudeLabel, 1, 11);
            mainTableLayoutPanel.Controls.Add(longitudeCaption, 0, 12);
            mainTableLayoutPanel.Controls.Add(longitudeLabel, 1, 12);
            mainTableLayoutPanel.Controls.Add(altitudeCaption, 0, 13);
            mainTableLayoutPanel.Controls.Add(altitudeLabel, 1, 13);
            mainTableLayoutPanel.Controls.Add(climbCaption, 0, 14);
            mainTableLayoutPanel.Controls.Add(climbLabel, 1, 14);
            mainTableLayoutPanel.Controls.Add(speedCaption, 0, 15);
            mainTableLayoutPanel.Controls.Add(speedLabel, 1, 15);
            mainTableLayoutPanel.Controls.Add(headingCaption, 0, 16);
            mainTableLayoutPanel.Controls.Add(headingLabel, 1, 16);
            mainTableLayoutPanel.Controls.Add(satellitesCaption, 0, 17);
            mainTableLayoutPanel.Controls.Add(satellitesLabel, 1, 17);
            mainTableLayoutPanel.Controls.Add(temperatureCaption, 0, 18);
            mainTableLayoutPanel.Controls.Add(temperatureLabel, 1, 18);
            mainTableLayoutPanel.Controls.Add(humidityCaption, 0, 19);
            mainTableLayoutPanel.Controls.Add(humidityLabel, 1, 19);
            mainTableLayoutPanel.Controls.Add(dewPointCaption, 0, 20);
            mainTableLayoutPanel.Controls.Add(dewPointLabel, 1, 20);
            mainTableLayoutPanel.Controls.Add(pressureCaption, 0, 21);
            mainTableLayoutPanel.Controls.Add(pressureLabel, 1, 21);
            mainTableLayoutPanel.Controls.Add(calibrationCaption, 0, 22);
            mainTableLayoutPanel.Controls.Add(calibrationLabel, 1, 22);
            mainTableLayoutPanel.Controls.Add(distanceCaption, 0, 23);
            mainTableLayoutPanel.Controls.Add(distanceLabel, 1, 23);
            mainTableLayoutPanel.Controls.Add(azimuthCaption, 0, 24);
            mainTableLayoutPanel.Controls.Add(azimuthLabel, 1, 24);
            mainTableLayoutPanel.Controls.Add(elevationCaption, 0, 25);
            mainTableLayoutPanel.Controls.Add(elevationLabel, 1, 25);
            mainTableLayoutPanel.Controls.Add(myLatitudeCaption, 0, 26);
            mainTableLayoutPanel.Controls.Add(myLatitudeNumericUpDown, 1, 26);
            mainTableLayoutPanel.Controls.Add(myLongitudeCaption, 0, 27);
            mainTableLayoutPanel.Controls.Add(myLongitudeNumericUpDown, 1, 27);
            mainTableLayoutPanel.Controls.Add(myAltitudeCaption, 0, 28);
            mainTableLayoutPanel.Controls.Add(myAltitudeNumericUpDown, 1, 28);
            mainTableLayoutPanel.Controls.Add(csvLogCheckBox, 0, 29);
            mainTableLayoutPanel.Controls.Add(debugLogCheckBox, 1, 29);
            mainTableLayoutPanel.Controls.Add(logFolderCaption, 0, 30);
            mainTableLayoutPanel.Controls.Add(folderTableLayoutPanel, 1, 30);
            mainTableLayoutPanel.Controls.Add(logCaption, 0, 31);
            mainTableLayoutPanel.Controls.Add(logStatusLabel, 1, 31);
            mainTableLayoutPanel.Controls.Add(exportFolderCaption, 0, 32);
            mainTableLayoutPanel.Controls.Add(exportFolderTableLayoutPanel, 1, 32);
            mainTableLayoutPanel.Controls.Add(tcpCheckBox, 0, 33);
            mainTableLayoutPanel.Controls.Add(tcpTableLayoutPanel, 1, 33);
            mainTableLayoutPanel.Controls.Add(tcpStatusCaption, 0, 34);
            mainTableLayoutPanel.Controls.Add(tcpStatusLabel, 1, 34);
            mainTableLayoutPanel.Controls.Add(actionsTableLayoutPanel, 0, 35);
            mainTableLayoutPanel.SetColumnSpan(actionsTableLayoutPanel, 2);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 36;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(280, 900);
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(280, 900);
            ((System.ComponentModel.ISupportInitialize)myLatitudeNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)myLongitudeNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)myAltitudeNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)tcpPortNumericUpDown).EndInit();
            folderTableLayoutPanel.ResumeLayout(false);
            folderTableLayoutPanel.PerformLayout();
            exportFolderTableLayoutPanel.ResumeLayout(false);
            exportFolderTableLayoutPanel.PerformLayout();
            tcpTableLayoutPanel.ResumeLayout(false);
            tcpTableLayoutPanel.PerformLayout();
            actionsTableLayoutPanel.ResumeLayout(false);
            actionsTableLayoutPanel.PerformLayout();
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel folderTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel exportFolderTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel tcpTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel actionsTableLayoutPanel;
        private System.Windows.Forms.Label exportFolderCaption;
        private SDRSharp.PanView.DoubleBufferedTextBox exportFolderTextBox;
        private System.Windows.Forms.Button exportBrowseButton;
        private System.Windows.Forms.CheckBox tcpCheckBox;
        private SDRSharp.PanView.DoubleBufferedTextBox tcpHostTextBox;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown tcpPortNumericUpDown;
        private System.Windows.Forms.Label tcpStatusCaption;
        private System.Windows.Forms.Label tcpStatusLabel;
        private System.Windows.Forms.CheckBox mapCheckBox;
        private System.Windows.Forms.Button gpxButton;
        private System.Windows.Forms.Button kmlButton;
        private System.Windows.Forms.CheckBox enableCheckBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label framesCaption;
        private System.Windows.Forms.Label framesLabel;
        private System.Windows.Forms.Label correctionsCaption;
        private System.Windows.Forms.Label correctionsLabel;
        private System.Windows.Forms.Label crcCaption;
        private System.Windows.Forms.Label crcLabel;
        private System.Windows.Forms.Label frameCaption;
        private System.Windows.Forms.Label frameLabel;
        private System.Windows.Forms.Label offsetCaption;
        private System.Windows.Forms.Label offsetLabel;
        private System.Windows.Forms.Label typeCaption;
        private System.Windows.Forms.Label typeLabel;
        private System.Windows.Forms.Label serialCaption;
        private System.Windows.Forms.Label serialLabel;
        private System.Windows.Forms.Label batteryCaption;
        private System.Windows.Forms.Label batteryLabel;
        private System.Windows.Forms.Label burstKillCaption;
        private System.Windows.Forms.Label burstKillLabel;
        private System.Windows.Forms.Label timeCaption;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.Label latitudeCaption;
        private System.Windows.Forms.Label latitudeLabel;
        private System.Windows.Forms.Label longitudeCaption;
        private System.Windows.Forms.Label longitudeLabel;
        private System.Windows.Forms.Label altitudeCaption;
        private System.Windows.Forms.Label altitudeLabel;
        private System.Windows.Forms.Label climbCaption;
        private System.Windows.Forms.Label climbLabel;
        private System.Windows.Forms.Label speedCaption;
        private System.Windows.Forms.Label speedLabel;
        private System.Windows.Forms.Label headingCaption;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label satellitesCaption;
        private System.Windows.Forms.Label satellitesLabel;
        private System.Windows.Forms.Label temperatureCaption;
        private System.Windows.Forms.Label temperatureLabel;
        private System.Windows.Forms.Label humidityCaption;
        private System.Windows.Forms.Label humidityLabel;
        private System.Windows.Forms.Label dewPointCaption;
        private System.Windows.Forms.Label dewPointLabel;
        private System.Windows.Forms.Label pressureCaption;
        private System.Windows.Forms.Label pressureLabel;
        private System.Windows.Forms.Label calibrationCaption;
        private System.Windows.Forms.Label calibrationLabel;
        private System.Windows.Forms.Label distanceCaption;
        private System.Windows.Forms.Label distanceLabel;
        private System.Windows.Forms.Label azimuthCaption;
        private System.Windows.Forms.Label azimuthLabel;
        private System.Windows.Forms.Label elevationCaption;
        private System.Windows.Forms.Label elevationLabel;
        private System.Windows.Forms.Label myLatitudeCaption;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown myLatitudeNumericUpDown;
        private System.Windows.Forms.Label myLongitudeCaption;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown myLongitudeNumericUpDown;
        private System.Windows.Forms.Label myAltitudeCaption;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown myAltitudeNumericUpDown;
        private System.Windows.Forms.CheckBox csvLogCheckBox;
        private System.Windows.Forms.CheckBox debugLogCheckBox;
        private System.Windows.Forms.Label logFolderCaption;
        private SDRSharp.PanView.DoubleBufferedTextBox logFolderTextBox;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.Label logCaption;
        private System.Windows.Forms.Label logStatusLabel;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
