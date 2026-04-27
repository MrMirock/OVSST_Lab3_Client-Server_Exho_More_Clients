using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace OBSST_Lab4_Server
{
    internal class Program
    {
        static int port = 8005;
        static void Main(string[] args)
        {
            IPEndPoint ipPoint = new IPEndPoint(IPAddress.Loopback, port);
            Socket listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                listenSocket.Bind(ipPoint);
                listenSocket.Listen(10);
                Console.WriteLine("Сервер запущен. Ожидание подключений...");

                while(true)
                {
                    Socket clientSocket = listenSocket.Accept();
                    Console.WriteLine("=== Клиент подключился ===\nСоздаём поток для обработки...");
                    //Создаём новый поток, который будет выполнять метод HandleClient
                    //Передаём в поток объект clientSocket (упаковываем в object)
                    Thread clientThread = new Thread(HandleClient);
                    clientThread.Start(clientSocket);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.ToString());
            }
        }

        static void HandleClient(object obj)
        {
            Socket clientSocket = (Socket)obj;

            try
            {
                byte[] welcomeData = Encoding.Unicode.GetBytes("Добро пожаловать! Можете отправлять сообщения.\n Для выхода введите 'exit'.");
                clientSocket.Send(welcomeData);

                bool clientActive = true;
                while (clientActive)
                {
                    byte[] data = new byte[1024];
                    int bytesRead = 0;

                    try
                    {
                        bytesRead = clientSocket.Receive(data);
                    }
                    catch(SocketException)
                    {
                        break;
                    }

                    if(bytesRead == 0)
                    {
                        break;
                    }

                    string message = Encoding.Unicode.GetString(data, 0, bytesRead);
                    Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: получено {message}");

                    if(message == "exit")
                    {
                        byte[] goodbyeData = Encoding.Unicode.GetBytes("До свидания!");
                        clientSocket.Send(goodbyeData);
                        break;
                    }

                    byte[] responceData = Encoding.Unicode.GetBytes("Эхо: " + message);
                    clientSocket.Send(responceData);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.ToString());
            }
            finally
            {
                clientSocket.Shutdown(SocketShutdown.Both);
                clientSocket.Close();
                Console.WriteLine($"Клиент в потоке {Thread.CurrentThread.ManagedThreadId} отключён.");
            }
        }
    }
}
