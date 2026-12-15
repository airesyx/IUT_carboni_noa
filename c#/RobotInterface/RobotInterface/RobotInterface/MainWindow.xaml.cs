using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

using ExtendedSerialPort_NS;
using System.IO.Ports;
using System.Security.RightsManagement;
using static System.Net.Mime.MediaTypeNames;


namespace RobotInterface
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        ExtendedSerialPort serialPort1;
        DispatcherTimer timerAffichage;

        Robot robot = new Robot();
        public MainWindow()
        {
            InitializeComponent();
            serialPort1 = new ExtendedSerialPort("COM7", 115200, Parity.None, 8, StopBits.One);
            serialPort1.DataReceived += SerialPort1_DataReceived;
            serialPort1.Open();

            timerAffichage = new DispatcherTimer();
            timerAffichage.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timerAffichage.Tick += TimerAffichage_Tick;
            timerAffichage.Start();
        }

        private void TimerAffichage_Tick(object? sender, EventArgs e)
        {
            for (int i = 0; i < robot.byteListReceived.Count; i++)
            {
                textBoxReception.Text += robot.byteListReceived.Dequeue().ToString("X2") + " ";
            }
            
        }
        
        private void SerialPort1_DataReceived(object? sender, DataReceivedArgs e)
        {
            for(int i = 0; i < e.Data.Length; i++)
            {
                robot.byteListReceived.Enqueue(e.Data[i]);
            }
        }

        private void buttonSend_Click(object sender, RoutedEventArgs e)
        {
            SendMessage(textBoxEmission.Text.Trim());
        }
        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            textBoxReception.Clear();
        }

        private void textBoxEmission_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage(textBoxEmission.Text.Trim());
            }
        }

        private void buttonTest_Click(object sender, RoutedEventArgs e)
        {
            byte[] byteList = new byte[20];
            for (int i = 0; i < 20; i++)
            {
                byteList[i] = (byte)(i*2);
            }
            serialPort1.Write(byteList, 0, 20);
        }


        private void SendMessage(string message)
        {
            
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Port COM7 pas co ");
            }
            if (message != "" && message != "\n")
            {
                serialPort1.Write(message);

                /*
                if (textBoxReception.Text != "")
                {
                    text = "\nRecu : " + text;
                }
                else
                {
                    text = "Recu : " + text;
                }
                textBoxReception.AppendText(text);
                */
            }
            textBoxEmission.Clear();
        }
    }
}