using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EjerciciosIntroduccionAC_
{
    public partial class programa0103 : Form
    {
        public programa0103()
        {
            InitializeComponent();
        }

        private void programa0103_Load(object sender, EventArgs e)
        {
            lblresultado.Text = "";
            txta.Text = "0";
            txtb.Text = "0";
        }

        private void btnsuma_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(txta.Text);
            double b = Convert.ToDouble(txtb.Text);

            double r = a + b;
            lblresultado.Text = r.ToString();
        }

        private void btnresta_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(txta.Text);
            double b = Convert.ToDouble(txtb.Text);

            double r = a - b;
            lblresultado.Text = r.ToString();
        }

        private void btnmulti_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(txta.Text);
            double b = Convert.ToDouble(txtb.Text);

            double r = a * b;
            lblresultado.Text = r.ToString();
        }

        private void btndivision_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(txta.Text);
            double b = Convert.ToDouble(txtb.Text);

            double r = a / b;
            lblresultado.Text = r.ToString();
        }
    }
}
