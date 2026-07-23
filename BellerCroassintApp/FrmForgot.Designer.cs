namespace BellerCroassintApp
{
    partial class FrmForgot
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
            panel1 = new Panel();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtCorreo = new TextBox();
            btnRecuperar = new Button();
            txtRespuesta = new TextBox();
            label3 = new Label();
            txtContraseña = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtConfirmar = new TextBox();
            label7 = new Label();
            linkLabel1 = new LinkLabel();
            btnListo = new Button();
            btnList = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(58, 31, 15);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(186, 447);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(34, 163);
            label2.Name = "label2";
            label2.Size = new Size(120, 21);
            label2.TabIndex = 5;
            label2.Text = "Belle Croisennt";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(13, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(160, 138);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(264, 69);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 1;
            label1.Text = "Correo electronico";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(265, 88);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(269, 23);
            txtCorreo.TabIndex = 2;
            txtCorreo.TextChanged += txtCorreo_TextChanged;
            // 
            // btnRecuperar
            // 
            btnRecuperar.Location = new Point(315, 373);
            btnRecuperar.Name = "btnRecuperar";
            btnRecuperar.Size = new Size(139, 37);
            btnRecuperar.TabIndex = 3;
            btnRecuperar.Text = "Recuperar";
            btnRecuperar.UseVisualStyleBackColor = true;
            btnRecuperar.Visible = false;
            btnRecuperar.Click += btnRecuperar_Click;
            // 
            // txtRespuesta
            // 
            txtRespuesta.Location = new Point(265, 206);
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.Size = new Size(269, 23);
            txtRespuesta.TabIndex = 5;
            txtRespuesta.Visible = false;
            txtRespuesta.TextChanged += txtRespuesta_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(265, 188);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 6;
            label3.Text = "Respuesta";
            label3.Visible = false;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(265, 279);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(269, 23);
            txtContraseña.TabIndex = 7;
            txtContraseña.Visible = false;
            txtContraseña.TextChanged += txtContraseña_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(265, 261);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 8;
            label4.Text = "Contraseña";
            label4.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(265, 152);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 6;
            label5.Text = "texto generico";
            label5.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(265, 317);
            label6.Name = "label6";
            label6.Size = new Size(122, 15);
            label6.TabIndex = 10;
            label6.Text = "Confirmar contraseña";
            label6.Visible = false;
            // 
            // txtConfirmar
            // 
            txtConfirmar.Location = new Point(265, 335);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(269, 23);
            txtConfirmar.TabIndex = 9;
            txtConfirmar.Visible = false;
            txtConfirmar.TextChanged += txtConfirmar_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(296, 21);
            label7.Name = "label7";
            label7.Size = new Size(224, 30);
            label7.TabIndex = 11;
            label7.Text = "Recuperar contraseña";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(345, 421);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(81, 15);
            linkLabel1.TabIndex = 12;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Volver al login";
            // 
            // btnListo
            // 
            btnListo.Location = new Point(353, 117);
            btnListo.Name = "btnListo";
            btnListo.Size = new Size(73, 33);
            btnListo.TabIndex = 13;
            btnListo.Text = "Listo";
            btnListo.UseVisualStyleBackColor = true;
            btnListo.Visible = false;
            btnListo.Click += btnListo_Click;
            // 
            // btnList
            // 
            btnList.Location = new Point(353, 235);
            btnList.Name = "btnList";
            btnList.Size = new Size(73, 33);
            btnList.TabIndex = 14;
            btnList.Text = "Listo";
            btnList.UseVisualStyleBackColor = true;
            btnList.Visible = false;
            btnList.Click += btnList_Click;
            // 
            // FrmForgot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 450);
            Controls.Add(btnList);
            Controls.Add(btnListo);
            Controls.Add(linkLabel1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtConfirmar);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtContraseña);
            Controls.Add(label3);
            Controls.Add(txtRespuesta);
            Controls.Add(btnRecuperar);
            Controls.Add(txtCorreo);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "FrmForgot";
            Text = "FrmHome";
            Load += FrmForgot_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtCorreo;
        private Button btnRecuperar;
        private TextBox txtRespuesta;
        private Label label3;
        private TextBox txtContraseña;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtConfirmar;
        private Label label7;
        private LinkLabel linkLabel1;
        private Button btnListo;
        private Button btnList;
    }
}