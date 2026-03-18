namespace EjerciciosIntroduccionAC_
{
    partial class programa0103
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txta = new TextBox();
            txtb = new TextBox();
            lbla = new Label();
            lblb = new Label();
            lblresultado = new Label();
            btnsuma = new Button();
            btnresta = new Button();
            btndivision = new Button();
            btnmulti = new Button();
            SuspendLayout();
            // 
            // txta
            // 
            txta.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txta.Location = new Point(91, 48);
            txta.Name = "txta";
            txta.Size = new Size(184, 33);
            txta.TabIndex = 0;
            txta.TextAlign = HorizontalAlignment.Right;
            // 
            // txtb
            // 
            txtb.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtb.Location = new Point(91, 93);
            txtb.Name = "txtb";
            txtb.Size = new Size(184, 33);
            txtb.TabIndex = 1;
            txtb.TextAlign = HorizontalAlignment.Right;
            // 
            // lbla
            // 
            lbla.AutoSize = true;
            lbla.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbla.Location = new Point(57, 48);
            lbla.Name = "lbla";
            lbla.Size = new Size(30, 25);
            lbla.TabIndex = 2;
            lbla.Text = "A:";
            // 
            // lblb
            // 
            lblb.AutoSize = true;
            lblb.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblb.Location = new Point(57, 93);
            lblb.Name = "lblb";
            lblb.Size = new Size(29, 25);
            lblb.TabIndex = 3;
            lblb.Text = "B:";
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblresultado.Location = new Point(303, 72);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(65, 25);
            lblresultado.TabIndex = 4;
            lblresultado.Text = "label1";
            // 
            // btnsuma
            // 
            btnsuma.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnsuma.Location = new Point(91, 132);
            btnsuma.Name = "btnsuma";
            btnsuma.Size = new Size(33, 34);
            btnsuma.TabIndex = 5;
            btnsuma.Text = "+";
            btnsuma.UseVisualStyleBackColor = true;
            btnsuma.Click += btnsuma_Click;
            // 
            // btnresta
            // 
            btnresta.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnresta.Location = new Point(242, 132);
            btnresta.Name = "btnresta";
            btnresta.Size = new Size(33, 34);
            btnresta.TabIndex = 6;
            btnresta.Text = "-";
            btnresta.UseVisualStyleBackColor = true;
            btnresta.Click += btnresta_Click;
            // 
            // btndivision
            // 
            btndivision.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btndivision.Location = new Point(203, 132);
            btndivision.Name = "btndivision";
            btndivision.Size = new Size(33, 34);
            btndivision.TabIndex = 8;
            btndivision.Text = "/";
            btndivision.UseVisualStyleBackColor = true;
            btndivision.Click += btndivision_Click;
            // 
            // btnmulti
            // 
            btnmulti.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnmulti.Location = new Point(130, 132);
            btnmulti.Name = "btnmulti";
            btnmulti.Size = new Size(33, 34);
            btnmulti.TabIndex = 7;
            btnmulti.Text = "*";
            btnmulti.UseVisualStyleBackColor = true;
            btnmulti.Click += btnmulti_Click;
            // 
            // programa0103
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 187);
            Controls.Add(btndivision);
            Controls.Add(btnmulti);
            Controls.Add(btnresta);
            Controls.Add(btnsuma);
            Controls.Add(lblresultado);
            Controls.Add(lblb);
            Controls.Add(lbla);
            Controls.Add(txtb);
            Controls.Add(txta);
            Name = "programa0103";
            Text = "programa0103";
            Load += programa0103_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txta;
        private TextBox txtb;
        private Label lbla;
        private Label lblb;
        private Label lblresultado;
        private Button btnsuma;
        private Button btnresta;
        private Button btndivision;
        private Button btnmulti;
    }
}