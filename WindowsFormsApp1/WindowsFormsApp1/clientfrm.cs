using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class clientfrm : Form
    { Myeventclass ob = new Myeventclass();
        public clientfrm()
        {
            ob.myevt += Ob_myevt;
            InitializeComponent();
        }

        private void Ob_myevt(string msg)
        {
            notifyIcon1.Icon = SystemIcons.Application;
            
            notifyIcon1.BalloonTipText = msg;
            notifyIcon1.ShowBalloonTip(2000);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //notifyIcon1.Icon = SystemIcons.Application;
            //notifyIcon1.Visible = true;
            //notifyIcon1.ShowBalloonTip(3000);
            ob.subscribe();
            
        }
    }
}
