using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace virutolbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void archer_Click(object sender, EventArgs e)
        {
            arrower mycharachter = new arrower();
            mycharachter.attack();
        }

        private void npc_Click(object sender, EventArgs e)
        {
            npc mycharachter = new npc();
            mycharachter.attack();
        }
    }
}
