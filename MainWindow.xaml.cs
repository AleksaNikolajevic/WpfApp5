using System.IO;
using System.IO.Pipes;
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

namespace WpfApp5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Navigate to Page1 at startup
            MainFrame.Navigate(new Page1());

            // Start listening for pipe commands
            StartPipeServer();
        }

        private void StartPipeServer()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    using (NamedPipeServerStream pipeServer =
                        new NamedPipeServerStream("MyWpfAppPipe", PipeDirection.In))
                    {
                        pipeServer.WaitForConnection();

                        using (StreamReader reader = new StreamReader(pipeServer))
                        {
                            string command = reader.ReadLine();

                            if (command == "OpenPage2")
                            {
                                Dispatcher.Invoke(() =>
                                {
                                    MainFrame.Navigate(new Page2());
                                });
                            }
                            else if (command == "OpenPage1")
                            {
                                Dispatcher.Invoke(() =>
                                {
                                    MainFrame.Navigate(new Page1());
                                });
                            }
                        }
                    }
                }
            });
        }
    }
}