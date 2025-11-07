using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace MavlinkListenerPlugin
{
    public partial class LinkHealthUI : Form
    {
        private string logFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "MissionPlanner",
            "LinkHealthLog.csv"
        );

        public LinkHealthUI()
        {
            InitializeComponent();
            SetupChart();
        }

        private void SetupChart()
        {
            chartLinkHealth.ChartAreas.Clear();
            var chartArea = new ChartArea("MainArea");
            chartLinkHealth.ChartAreas.Add(chartArea);

            chartLinkHealth.Series.Clear();

            var rssiSeries = new Series("RSSI")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.Green,
                BorderWidth = 2
            };
            var remrssiSeries = new Series("Remote RSSI")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.Blue,
                BorderWidth = 2
            };
            var packetLossSeries = new Series("Packet Loss %")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.Red,
                BorderWidth = 2
            };
            var delaySeries = new Series("Delay (ms)")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.Orange,
                BorderWidth = 2,
                YAxisType = AxisType.Secondary
            };

            chartLinkHealth.Series.Add(rssiSeries);
            chartLinkHealth.Series.Add(remrssiSeries);
            chartLinkHealth.Series.Add(packetLossSeries);
            chartLinkHealth.Series.Add(delaySeries);

            chartArea.AxisX.Title = "Samples (Time)";
            chartArea.AxisY.Title = "Signal / Loss";
            chartArea.AxisY2.Title = "Delay (ms)";
            chartArea.AxisY2.Enabled = AxisEnabled.True;
        }

        public void UpdateMetrics (int rssi, int remrssi, double packetLoss, double delayMS)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateMetrics(rssi, remrssi, packetLoss, delayMS)));
                return;
            }

            chartLinkHealth.Series["RSSI"].Points.AddY(rssi);
            chartLinkHealth.Series["Remote RSSI"].Points.AddY(remrssi);
            chartLinkHealth.Series["Packet Loss %"].Points.AddY(packetLoss);
            chartLinkHealth.Series["Delay (ms)"].Points.AddY(delayMS);

            foreach (var s in chartLinkHealth.Series)
                if (s.Points.Count > 100)
                    s.Points.RemoveAt(0);

            chartLinkHealth.ChartAreas[0].RecalculateAxesScale();

            UpdateHealthIndicator(rssi, packetLoss);

            LogMetricsToCSV(DateTime.Now, rssi, packetLoss, delayMS);
        }

        private void UpdateHealthIndicator(int rssi, double packetLoss)
        {
            string status;
            System.Drawing.Color color;

            if (rssi > 180 && packetLoss < 1)
            {
                status = "Excellent";
                color = System.Drawing.Color.LimeGreen;
            }
            else if (rssi > 160 && packetLoss < 5)
            {
                status = "Good";
                color= System.Drawing.Color.Yellow;
            }
            else if (rssi > 140 && packetLoss < 10)
            {
                status = "Weak";
                color = System.Drawing.Color.Orange;
            }
            else
            {
                status = "Critical";
                color = System.Drawing.Color.Red;
            }

            lblHealthIndicator.Text = $"Link Health: {status}";
            lblHealthIndicator.ForeColor = color;
        }

        private void LogMetricsToCSV(DateTime time, int rssi, double packetLoss, double delayMs)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));
                bool fileExists = File.Exists(logFilePath);
                using (var writer = new StreamWriter(logFilePath, true))
                {
                    if (!fileExists)
                        writer.WriteLine("Time,RSSI,PacketLoss(%),Delay(ms)");

                    writer.WriteLine($"{time:yyyy-MM-dd HH:mm:ss},{rssi},{packetLoss:F2},{delayMs:F0}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CSV Log Error] {ex.Message}");
            }
        }

    }

}
