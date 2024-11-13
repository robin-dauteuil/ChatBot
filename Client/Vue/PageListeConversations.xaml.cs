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

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        private Frame parent;
        public PageListeConversations(Frame frame)
        {
            InitializeComponent();
            this.parent = frame;
        }
    }
}
