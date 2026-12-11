using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.VazhnikLN.Sprint6.Task0.V6
{
    public partial class ForrmAbout : Form
    {
        public ForrmAbout()
        {
            InitializeComponent();
        }
        private void BackButton_Click(object  sender, EventArgs e)
        {
            this.Close();
        }
    }
}
