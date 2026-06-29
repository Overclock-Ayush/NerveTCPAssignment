using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Common;

namespace Server
{
    class Program
    {
        private static readonly Dictionary<string, Dictionary<string, int>> ServerCollection =
            new Dictionary<string, Dictionary<string, int>>
            {
                { "SetA", new Dictionary<string, int> { { "One", 1 }, { "Two", 2 } } },
                { "SetB", new Dictionary<string, int> { { "Three", 3 }, { "Four", 4 } } },
                { "SetC", new Dictionary<string, int> { { "Five", 5 }, { "Six", 6 } } },
                { "SetD", new Dictionary<string, int> { { "Seven", 7 }, { "Eight", 8 } } },
                { "SetE", new Dictionary<string, int> { { "Nine", 9 }, { "Ten", 10 } } }
            };

        static void Main(string[] args)
        {
            Console.Write("Enter server IP (default 127.0.0.1): ");
            string ipInput = Console.ReadLine();
            string ip = string.IsNullOrWhiteSpace(ipInput) ? "127.0.0.1" : ipInput;

            Console.Write("Enter port (default 9000): ");
            string portInput = Console.ReadLine();
            int port = string.IsNullOrWhiteSpace(portInput) ? 9000 : int.Parse(portInput);

            TcpListener listener = new TcpListener(IPAddress.Parse(ip), port);
            listener.Start();
            Console.WriteLine($"Server listening on {ip}:{port}");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("Client connected.");
                Thread t = new Thread(() => HandleClient(client));
                t.IsBackground = true;
                t.Start();
            }
        }

        static void HandleClient(TcpClient tcpClient)
        {
            try
            {
                NetworkStream stream = tcpClient.GetStream();
                byte[] buffer = new byte[4096];

                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string encryptedRequest = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                string request = CryptoHelper.Decrypt(encryptedRequest);

                Console.WriteLine($"Received (decrypted): {request}");

                string[] parts = request.Split('-');

                if (parts.Length != 2 ||
                    !ServerCollection.ContainsKey(parts[0]) ||
                    !ServerCollection[parts[0]].ContainsKey(parts[1]))
                {
                    string emptyEncrypted = CryptoHelper.Encrypt("EMPTY");
                    byte[] emptyBytes = Encoding.UTF8.GetBytes(emptyEncrypted);
                    stream.Write(emptyBytes, 0, emptyBytes.Length);
                    Console.WriteLine("Sent: EMPTY");
                    tcpClient.Close();
                    return;
                }

                int n = ServerCollection[parts[0]][parts[1]];
                Console.WriteLine($"Sending current time {n} time(s) at 1-second intervals.");

                for (int i = 0; i < n; i++)
                {
                    string timeStr = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    string encrypted = CryptoHelper.Encrypt(timeStr);
                    byte[] data = Encoding.UTF8.GetBytes(encrypted + "\n");
                    stream.Write(data, 0, data.Length);
                    Console.WriteLine($"Sent: {timeStr}");
                    if (i < n - 1) Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                tcpClient.Close();
            }
        }
    }
}
