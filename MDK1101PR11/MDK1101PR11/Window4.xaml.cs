using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Shapes;
using FirebirdSql.Data.FirebirdClient;

namespace MDK1101PR11
{
    /// <summary>
    /// Логика взаимодействия для Window4.xaml
    /// </summary>
    public partial class Window4 : Window
    {
        FbConnection connection;
        public Window4()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            connection = new FbConnection("server=localhost;uid=SYSDBA;password=nastkud1108;database=E:\\mdk\\KUDRYASHOVA.FDB");
            connection.Open();
            FbCommand command = new FbCommand("SELECT * FROM TRENIROVKA", connection);
            FbDataReader dataReader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dataReader);
            dataGrid1.ItemsSource = dt.DefaultView;
        }
    }
}
