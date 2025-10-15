using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Karatsuba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_LoadTreeView_Click(object sender, EventArgs e)
        {
            TreeView tv=new TreeView();
            tv.Show();
            this.Hide();
            
        }

        private void btn_CatChuoi_Click(object sender, EventArgs e)
        {

        }
    }
}
