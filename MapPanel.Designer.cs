namespace SDRSharp.Radiosonde
{
    partial class MapPanel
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
            errorLabel = new System.Windows.Forms.Label();
            refreshTimer = new System.Windows.Forms.Timer(components);
            tileTimer = new System.Windows.Forms.Timer(components);
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // errorLabel
            //
            errorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            errorLabel.AutoSize = true;
            errorLabel.Margin = new System.Windows.Forms.Padding(3);
            errorLabel.Name = "errorLabel";
            errorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            errorLabel.Visible = false;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(errorLabel, 0, 1);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(600, 450);
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // tileTimer
            //
            tileTimer.Interval = 50;
            tileTimer.Tick += tileTimer_Tick;
            //
            // MapPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            Controls.Add(mainTableLayoutPanel);
            Name = "MapPanel";
            Size = new System.Drawing.Size(600, 450);
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Label errorLabel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Timer tileTimer;
    }
}
