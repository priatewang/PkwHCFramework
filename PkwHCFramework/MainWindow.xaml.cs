using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PkwHCFramework
{
    /// <summary>
    /// 主窗口 — 无边框窗口，支持标题栏拖动
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 无边框窗口拖动
        /// </summary>
        private void Grid_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        /// <summary>
        /// 关闭按钮 — 确认退出
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (
                HandyControl.Controls.MessageBox.Show(
                    "是否退出程序？",
                    "提示",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Asterisk
                ) == MessageBoxResult.Yes
            )
            {
                Close();
            }
        }
    }
}
