using System;
using System.Security.Principal;
using MissionPlanner;
using MissionPlanner.Plugin;
using System.Windows.Forms;

namespace MavlinkListenerPlugin
{
    public class MavlinkListenerPlugin : MissionPlanner.Plugin.Plugin
    {
        //Basic pluging meta data
        public override string Name => "MAVLink Listener";
        public string Description => "Captures HEARTBEAT and RADIO_STATUS messages";
        public override string Author => "Jeremy";
        public override string Version => "1.0";

        //Variables used to track RADIO_STATUS metrics
        private DateTime lastRadioMsgTime = DateTime.MinValue;
        private int totalPackets = 0;
        private int lostPackets = 0;
        private ushort lastRxErrors = 0;

        private LinkHealthUI linkHealthUI;

        //Called when Mission Planner starts and loads the plugin
        public override bool Init()
        {
            linkHealthUI = new LinkHealthUI();
            linkHealthUI.Show();

            MainV2.comPort.OnPacketReceived += OnMavlinkPacketReceived;
            return true;
        }

        //Called when Mission Planner finishes loading all plugins
        public override bool Loaded()
        {
            Console.WriteLine("[MAVLinkListener] Plugin succesfully loaded.");
            return true;
        }

        //Core function: triggered every time a MAVLink message is received
        private void OnMavlinkPacketReceived(object sender, MAVLink.MAVLinkMessage e)
        {
            try
            {
                switch (e.msgid)
                {
                    //HEARTBEAT 
                    case (byte)MAVLink.MAVLINK_MSG_ID.HEARTBEAT:
                        var hb = e.ToStructure<MAVLink.mavlink_heartbeat_t>();
                        Console.WriteLine($"[HEARTBEAT] Type={hb.type}, Autopilot={hb.autopilot}");
                        break;

                    //RADIO_STATUS
                    case (byte)MAVLink.MAVLINK_MSG_ID.RADIO_STATUS:
                        var rs = e.ToStructure<MAVLink.mavlink_radio_status_t>();

                        //Compute total and lost packets
                        totalPackets++;
                        int newlyLost = rs.rxerrors - lastRxErrors;
                        if (newlyLost > 0)
                        { 
                            lostPackets += newlyLost;
                        }
                        lastRxErrors = rs.rxerrors;

                        double packetLossPercent = totalPackets > 0 ? (lostPackets / (double)totalPackets) * 100 : 0;

                        //Compute inter-message delay
                        DateTime now = DateTime.Now;
                        double delayMs = (lastRadioMsgTime == DateTime.MinValue)
                            ? 0
                            : (now - lastRadioMsgTime).TotalMilliseconds;
                        lastRadioMsgTime = now;

                        //Extract signal strength metrics
                        int rssi = rs.rssi;
                        int remrssi = rs.remrssi;

                        Console.WriteLine($"[RADIO_STATUS] RSSI={rs.rssi}, REMRSSI={rs.remrssi}, " + $"PacketLoss={packetLossPercent:F2}%, Delay={delayMs:F0} ms");

                        linkHealthUI?.UpdateMetrics(rs.rssi, rs.remrssi, packetLossPercent, delayMs);
                        break;

                }
            }
            catch (Exception ex)
            {
                //Print any parsing or runtime errors for debugging 
                Console.WriteLine($"[MAVLinkListener Error] {ex.Message}");
            }
        }

        //Called when Mission Planner closes or disables the plugin
        public override bool Exit()
        {
            MainV2.comPort.OnPacketReceived -= OnMavlinkPacketReceived;
            linkHealthUI?.Close();
            return true;
        }
    }

}
