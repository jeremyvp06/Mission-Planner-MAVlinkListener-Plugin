namespace MavlinkListenerPlugin
{
    partial class LinkHealthUI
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartLinkHealth = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblHealthIndicator = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartLinkHealth)).BeginInit();
            this.SuspendLayout();
            // 
            // chartLinkHealth
            // 
            chartArea2.Name = "ChartArea1";
            this.chartLinkHealth.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartLinkHealth.Legends.Add(legend2);
            this.chartLinkHealth.Location = new System.Drawing.Point(12, 12);
            this.chartLinkHealth.Name = "chartLinkHealth";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartLinkHealth.Series.Add(series2);
            this.chartLinkHealth.Size = new System.Drawing.Size(776, 364);
            this.chartLinkHealth.TabIndex = 0;
            this.chartLinkHealth.Text = "chartLinkHealth";
            // 
            // lblHealthIndicator
            // 
            this.lblHealthIndicator.AutoSize = true;
            this.lblHealthIndicator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHealthIndicator.Location = new System.Drawing.Point(276, 415);
            this.lblHealthIndicator.Name = "lblHealthIndicator";
            this.lblHealthIndicator.Size = new System.Drawing.Size(228, 29);
            this.lblHealthIndicator.TabIndex = 1;
            this.lblHealthIndicator.Text = " Link Health: Good";
            // 
            // LinkHealthUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 464);
            this.Controls.Add(this.lblHealthIndicator);
            this.Controls.Add(this.chartLinkHealth);
            this.Name = "LinkHealthUI";
            this.Text = "LinkHealthUI";
            ((System.ComponentModel.ISupportInitialize)(this.chartLinkHealth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartLinkHealth;
        private System.Windows.Forms.Label lblHealthIndicator;
    }
}