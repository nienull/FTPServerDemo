using FTPServerDemo;
using System.Net.Sockets;

FtpServer server = new();
string msg = server.Start();
Console.WriteLine(msg);


TcpListener pendingClient = server.Lytte();
while(true)
{
    TcpClient client = await pendingClient.AcceptTcpClientAsync();
    _ = server.RunTask(client);
}