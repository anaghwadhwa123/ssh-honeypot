# C# Stealth SSH Honeypot & Tarpit

A high-performance asynchronous SSH honeypot built in **C# (.NET)** designed to detect, log, and frustrate automated brute-force scanners.

## 🚀 Features
- **TCP Socket Listener:** Low-level networking using `System.Net.Sockets`.
- **Tarpit Defense:** Implements a 3-second `Thread.Sleep` delay to consume attacker resources and mitigate rapid scanning.
- **Incident Logging:** Records IP addresses and attempted usernames to `honeypot_log.txt` for threat intelligence analysis.
- **Service Emulation:** Mimics an OpenSSH 8.2p1 Ubuntu server banner.

## 🛠️ Technical Skills Demonstrated
- **Language:** C# / .NET
- **Networking:** TCP/IP Handshaking, Socket Programming.
- **Cybersecurity:** Deception Technology, Reconnaissance Mitigation.

## 📈 How to Run
1. Ensure you have the [.NET SDK](https://dotnet.microsoft.com/download) installed.
2. Clone the repo: `git clone https://github.com/anaghwadhwa123/ssh-honeypot.git`
3. Run the application: `dotnet run`
4. Test the connection from a separate terminal: `ssh admin@127.0.0.1 -p 2222`