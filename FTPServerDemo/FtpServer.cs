using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace FTPServerDemo;

internal class FtpServer
{
    private int _clientCounter;
    private string _rootDirectory;

    public string Start()
    {
        _rootDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "FTP");
        Directory.CreateDirectory(_rootDirectory);
        return "FTP server startet...";
    }

    public TcpListener Lytte()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 2121);
        listener.Start();
        return listener;
    }

    public async Task RunTask(TcpClient client)
    {
        int clientId = Interlocked.Increment(ref _clientCounter);
        using (client)
        {
            NetworkStream stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream)
            {
                AutoFlush = true,
                NewLine = "\r\n"
            };

            Console.WriteLine($"Client #{clientId} etableret forbindelse.");
            await writer.WriteLineAsync("Forbindelse til FTP server etableret.");

            string? command;
            while ((command = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine($"Client #{clientId} sender kommando: {command}");

                string response;
                if (command.Equals("QUIT", StringComparison.OrdinalIgnoreCase))
                {
                    response = "System stopper!";
                    await writer.WriteLineAsync(response);
                    break;
                }
                else if (command.Equals("HELP", StringComparison.OrdinalIgnoreCase))
                {
                    response = "Server behandler lige nu kun følgende kommandoer: USER, PWD, QUIT, HELP";
                }
                else if (command.Equals("PWD", StringComparison.OrdinalIgnoreCase))
                {
                    response = $"FTP folder er: \"{_rootDirectory}\"";
                }
                else if (command.StartsWith("USER", StringComparison.OrdinalIgnoreCase))
                {
                    string username = command.Substring(5);
                    response = $"Username '{username}' modtaget.";
                }
                else
                {
                    response = "Command not implemented.";
                }

                await writer.WriteLineAsync(response);
            }
        }
    }
}
