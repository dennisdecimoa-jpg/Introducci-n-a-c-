namespace EjerciciosIntroduccionAC_
{
    partial class programa0102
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
            lblnombre = new Label();
            txtnombre = new TextBox();
            lblmensaje = new Label();
            btnsaludo = new Button();
            SuspendLayout();
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblnombre.Location = new Point(21, 42);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(91, 25);
            lblnombre.TabIndex = 0;
            lblnombre.Text = "Nombre:";
            // 
            // txtnombre
            // 
            txtnombre.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtnombre.Location = new Point(130, 39);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(162, 33);
            txtnombre.TabIndex = 1;
            // 
            // lblmensaje
            // 
            lblmensaje.AutoSize = true;
            lblmensaje.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblmensaje.Location = new Point(27, 85);
            lblmensaje.Name = "lblmensaje";
            lblmensaje.Size = new Size(51, 13);
            lblmensaje.TabIndex = 2;
            lblmensaje.Text = "Mensaje";
            // 
            // btnsaludo
            // 
            btnsaludo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnsaludo.Location = new Point(152, 83);
            btnsaludo.Name = "btnsaludo";
            btnsaludo.Size = new Size(122, 29);
            btnsaludo.TabIndex = 3;
            btnsaludo.Text = "Saludo";
            btnsaludo.UseVisualStyleBackColor = true;
            btnsaludo.Click += btnsaludo_Click;
            // 
            // programa0102
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 158);
            Controls.Add(btnsaludo);
            Controls.Add(lblmensaje);
            Controls.Add(txtnombre);
            Controls.Add(lblnombre);
            Name = "programa0102";
            Text = "programa0102";
            Load += programa0102_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnombre;
        private TextBox txtnombre;
        private Label lblmensaje;
        private Button btnsaludo;
    }
}