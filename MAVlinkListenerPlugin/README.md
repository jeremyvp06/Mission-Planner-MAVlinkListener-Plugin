# MAVLink Listener Plugin

## Overview
The **MAVLink Listener Plugin** is a Mission Planner extension developed to monitor, analyze, and visualize real-time MAVLink telemetry data, specifically **HEARTBEAT** and **RADIO_STATUS** messages.  
It provides a live chart display of **RSSI**, **Remote RSSI**, **Packet Loss**, and **Inter-Message Delay**, along with a color-coded **link health indicator** and automatic **CSV logging** for post-flight analysis.

This tool is ideal for debugging and monitoring communication link performance during UAV simulation or testing with SITL or a real MAVLink connection.

---

## Features
- Captures and displays **HEARTBEAT** and **RADIO_STATUS** messages.  
- Real-time graph visualization for:
  . RSSI and Remote RSSI  
  . Packet Loss (%)  
  . Delay (ms)
- Dynamic color indicator for link quality:
  . **Green** = Excellent  
  . **Yellow** = Good  
  . **Orange** = Weak  
  . **Red** = Critical  
- Automatically creates a Mission Planner folder at: C:\Users<YourName>\Documents\ and logs telemetry to: C:\Users<YourName>\Documents\MissionPlanner\LinkHealthLog.csv

---

## Build Instructions

### 1. Prerequisites
- **Mission Planner source** (latest build)
- **Visual Studio 2019 or 2022**
- **.NET Framework 4.7.2**
- Basic C# environment setup with: MissionPlanner\ExtLibs\MAVLink.dll

### 2. Add the Plugin
1. Clone your plugin project inside: MissionPlanner\bin\<Build>\<Framework>\plugins\ 

  Here, I created a folder called "MAVlinkListenerPlugin" inside: MissionPlanner\bin\Debug\net461\plugins\ and created the `.sln` folder there.

![Adding the plugin step 1](images/Adding_plugin_step_1.png)
2. Include the following references:
 - MissionPlanner.Controls.`.dll`
 - MissionPlanner.ArduPilot.`.dll`
 - MissionPlanner.Utilities.`.dll`
 - MAVLink.`.dll`
 - MissionPlanner.`.exe`
 
![Adding the plugin step 2](images/Adding_plugin_step_2.png)

3. Build your solution in **Release/Debug (x64/x86)** mode — match Mission Planner’s build architecture.

![Adding the plugin step 3](images/Adding_plugin_step_3.png)

4. The resulting `.dll` file will appear in: MissionPlanner\bin\<Build>\<Framework>\plugins\

Here, my `.dll` file appeared under this file path: MissionPlanner\bin\Debug\net461\plugins\MavlinkListenerPlugin\MavlinkListenerPlugin\bin\x86\Debug\MavlinkListenerPlugin.dll

![Adding the plugin step 4](images/Adding_plugin_step_4.png)

---

## Installation Steps
1. Copy your compiled `.dll` plugin file to: C:\Program Files (x86)\Mission Planner\Plugins

Here, my file path is: C:\Program Files (x86)\MissionPlanner\bin\Debug\net461\plugins\MavlinkListenerPlugin.dll

![Installation step 1](images/Installation_step_1.png)

2. Launch **Mission Planner**.
3. Open the **Plugins** tab (Ctrl+P) to verify the plugin loaded successfully.

![Installation step 3](images/Installation_step_3.png)

4. If the plugin doesn’t appear, check:
- That you built Mission Planner for **x86** platform.
- The `.dll` name matches your plugin’s class namespace.

![Installation step 4](images/Installation_step_4.png)

---

## Running the Simulation
1. On **Ubuntu**, start SITL with:
```bash
cd ~/ardupilot/ArduCopter
../Tools/autotest/sim_vehicle.py -v ArduCopter --console --map
```

2. In Mission Planner, connect via UDP 14550

![Running the Simulation step 1](images/Simulation_step_1.png)

3. Run your Python radio simulator: python simulate_radio.py

![Running the Simulation step 3](images/Simulation_step_3.png)

4. Observe:
  - Live graph updates
  - Health indicator changing colour
  - CSV file generating in real time

 ![Running the Simulation step 4.1](images/Simulation_step_4.1.png)

 ![Running the Simulation step 4.2](images/Simulation_step_4.2.png)

 ---

 ## Log File Location
 After running the plugin, you’ll find logs here: Documents\MissionPlanner\LinkHealthLog.csv

 ---

 ## Troubleshooting
| Issue                  | Possible Cause           | Fix                         |
| ---------------------- | ------------------------ | --------------------------- |
| CSV file not created   | No RADIO_STATUS messages | Check simulation connection |
| Plugin not loading     | Wrong build platform     | Rebuild in x86 mode         |
| Graph not updating     | MAVLink not connected    | Verify UDP 14550 connection |
| Time column shows #### | Excel column too narrow  | Expand column width         |

---

## Author
Jeremy Verville-Prince
MAD Mission Planner MAVlinkListener Plugin — Fall 2025
McGill University
Email: jeremy.verville-prince@mail.mcgill.ca









