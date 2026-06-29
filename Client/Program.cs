using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using Common;

namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter server IP (default 127.0.0.1): ");
            string ipInput = Console.ReadLine();
            string ip = string.IsNullOrWhiteSpace(ipInput) ? "127.0.0.1" : ipInput;

            Console.Write("Enter port (default 9000): ");
            string portInput = Console.ReadLine();
            int port = string.IsNullOrWhiteSpace(portInput) ? 9000 : int.Parse(portInput);

            Console.Write("Enter request string (e.g. SetA-Two): ");
            string request = Console.ReadLine();

            try
            {
                using TcpClient client = new TcpClient(ip, port);
                NetworkStream stream = client.GetStream();

                string encrypted = CryptoHelper.Encrypt(request);
                byte[] data = Encoding.UTF8.GetBytes(encrypted);
                stream.Write(data, 0, data.Length);
                Console.WriteLine($"Sent (encrypted): {encrypted}");

                StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                string line;
                Console.WriteLine("\nResponse from server:");
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    try
                    {
                        string decrypted = CryptoHelper.Decrypt(line.Trim());
                        Console.WriteLine(decrypted);
                    }
                    catch
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
