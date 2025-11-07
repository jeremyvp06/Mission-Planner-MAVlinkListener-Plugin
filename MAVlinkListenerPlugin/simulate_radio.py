from pymavlink import mavutil
import time, random

# Connect to Mission Planner UDP port (usually 14550)
master = mavutil.mavlink_connection('udpout:127.0.0.1:14550')

print("Sending continuous RADIO_STATUS messages...")

rssi = 200
remrssi = 195
rxerrors = 0

while True:
    rssi = max(150, min(255, rssi + random.randint(-3, 3)))
    remrssi = max(150, min(255, remrssi + random.randint(-3, 3)))
    noise = random.randint(30, 60)
    remnoise = random.randint(30, 60)
    txbuf = random.randint(80, 100)

    # simulate small packet loss
    if random.random() < 0.05:
        rxerrors += 1

    master.mav.radio_status_send(
        rssi, remrssi, txbuf, noise, remnoise, rxerrors, 0
    )

    print(f"Sent RADIO_STATUS: RSSI={rssi}, REMRSSI={remrssi}, Noise={noise}, RxErr={rxerrors}")
    time.sleep(1)
