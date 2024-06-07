using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PkwDevFramework.WpfMvvm;

namespace PkwHCFramework.ViewModels.Pages
{
    public class HomeViewModel : PageViewModel
    {
        public HomeViewModel() { }

        public override void PageActiving(object sender, EventArgs e)
        {
            base.PageActiving(sender, e);
        }

        public override void PageInactived(object sender, EventArgs e)
        {
            base.PageInactived(sender, e);
        }
    }
}
