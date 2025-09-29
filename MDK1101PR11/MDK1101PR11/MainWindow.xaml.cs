using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using FirebirdSql.Data.FirebirdClient;

namespace MDK1101PR11
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        FbConnection connection;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            connection = new FbConnection("server=localhost;uid=SYSDBA;password=nastkud1108;database=E:\\mdk\\KUDRYASHOVA.FDB");
            connection.Open();
            FbCommand command = new FbCommand("SELECT * FROM KLIENT", connection);
            FbDataReader dataReader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dataReader);
            dataGrid1.ItemsSource = dt.DefaultView;
        }
    }
}
