using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;
using System.Threading; // Added for the Delay

namespace SshHoneypot
{
    class Program 
    {
        static void Main(string[] args)
        {
            int port = 2222;
            TcpListener server = new TcpListener(IPAddress.Any, port);
            
            try 
            {
                server.Start();
                Console.WriteLine($"[*] C# Stealth Honeypot active on port {port}...");

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                    
                    // 1. Log the initial connection
                    string logEntry = $"{DateTime.Now}: [CONN] {clientIp}{Environment.NewLine}";
                    File.AppendAllText("honeypot_log.txt", logEntry);
                    Console.WriteLine($"[!] Connection Attempt from: {clientIp}");

                    NetworkStream stream = client.GetStream();

                    // 2. The "Tarpit" Delay - Slow down the attacker
                    Thread.Sleep(3000); // 3-second pause

                    // 3. Send Fake SSH Banner
                    byte[] banner = Encoding.ASCII.GetBytes("SSH-2.0-OpenSSH_8.2p1 Ubuntu-4ubuntu0.1\r\n");
                    stream.Write(banner, 0, banner.Length);

                    // 4. Fake Login Prompt (to capture more data)
                    byte[] loginPrompt = Encoding.ASCII.GetBytes("login as: ");
                    stream.Write(loginPrompt, 0, loginPrompt.Length);

                    // Optional: Read the username they type
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string username = Encoding.ASCII.GetString(buffer, 0, bytesRead).Trim();

                    if (!string.IsNullOrEmpty(username)) {
                        File.AppendAllText("honeypot_log.txt", $"{DateTime.Now}: [USER] {clientIp} tried username: {username}{Environment.NewLine}");
                        Console.WriteLine($"    [ALERT] Captured Username: {username}");
                    }

                    client.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
            finally
            {
                server.Stop();
            }
        }
    }
}