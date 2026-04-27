using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace OBSST_Lab3_Client
{
    public partial class Form1 : Form
    {
        private Socket socket;
        private Thread recieveTread;
        private bool isConnected = false;
        private readonly object Lock = new object();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            buttonSend.Enabled = false;
            labelStatus.Text = "Подключение к серверу...";
            Thread connectedThread = new Thread(ConnectToServer);
            connectedThread.Start();
        }

        private void ConnectToServer()
        {
            try
            {
                int port = 8005;
                IPEndPoint ipPoint = new IPEndPoint(IPAddress.Loopback, port);
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Connect(ipPoint);
                lock (Lock)
                {
                    isConnected = true;
                }
                Invoke(new Action(() => labelStatus.Text = "Подключено. Ожидание приветствия..."));

                recieveTread = new Thread(RecieveMassages);
                recieveTread.Start();
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    labelStatus.Text = "Ошибка подключения: " + ex.Message;
                    buttonSend.Enabled = false;
                }));
            }
        }
        private void RecieveMassages()
        {
            byte[] data = new byte[1024];
            while (true)
            {
                int bytesRead = 0;
                try
                {
                    bytesRead = socket.Receive(data);
                }
                catch (SocketException ex)
                {
                    Invoke(new Action(() => labelStatus.Text = "Соединение разорвано: " + ex.Message));
                    break;
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() => labelStatus.Text = "Ошибка приёма: " + ex.Message));
                    break;
                }

                if (bytesRead == 0)
                {
                    Invoke(new Action(() =>
                    {
                        labelStatus.Text = "Сервер закрыл соединение.";
                        buttonSend.Enabled = false;
                    }));
                    break;
                }

                string message = Encoding.Unicode.GetString(data, 0, bytesRead);

                Invoke(new Action(() =>
                {
                    listBoxLog.Items.Add("Сервер: " + message);

                    if (message.Contains("Добро пожаловать"))
                    {
                        buttonSend.Enabled = true;
                        labelStatus.Text = "Готов к общению";
                    }
                    if (message.Contains("До свидания"))
                    {
                        buttonSend.Enabled = false;
                        labelStatus.Text = "Отключён сервером.";
                        lock (Lock) isConnected = false;
                    }
                }));
            }

            lock (Lock)
            {
                isConnected = false;
            }

            try
            {
                socket.Close();
            }
            catch { }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string message = textBoxMassage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            try
            {
                byte[] data = Encoding.Unicode.GetBytes(message);
                socket.Send(data);
                listBoxLog.Items.Add("Вы: " + message);

                if (message == "exit")
                {
                    buttonSend.Enabled = false;
                    labelStatus.Text = "Отправлен запрос на отключение...";
                }
            }
            catch (Exception ex)
            {
                listBoxLog.Items.Add("Ошибка отправки: " + ex.Message);
            }

            textBoxMassage.Clear();
            textBoxMassage.Focus();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(socket != null && socket.Connected)
            {
                try
                {
                    socket.Shutdown(SocketShutdown.Both);
                    socket.Close();
                }
                catch {}
            }
            if(recieveTread != null && recieveTread.IsAlive)
            {
                recieveTread.Join(500);
            }
        }
    }
}
