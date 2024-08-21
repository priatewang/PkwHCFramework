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
using System.Windows.Shapes;
using PkwHCFramework.Communications;

namespace PkwHCFramework.Dialogs
{
    /// <summary>
    /// SetIODialog.xaml 的交互逻辑
    /// </summary>
    public partial class SetValueDialog : Window
    {
        public RegisterPoint PointModel { get; set; }

        public SetValueDialog(RegisterPoint pointModel)
        {
            InitializeComponent();
            PointModel = pointModel;
            PointModel.WriteValue = PointModel.Value;
            this.DataContext = pointModel;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
