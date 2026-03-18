using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EjerciciosIntroduccionAC_
{
    public partial class programa0102 : Form
    {
        public programa0102()
        {
            InitializeComponent();
        }

        private void programa0102_Load(object sender, EventArgs e)
        {
            lblmensaje.Text = "";
        }

        private void btnsaludo_Click(object sender, EventArgs e)
        {
            lblmensaje.Text = txtnombre.Text + " Es el nombre, ola";
        }
    }
}
