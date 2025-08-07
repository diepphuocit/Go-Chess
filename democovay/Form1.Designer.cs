namespace democovay
{
    partial class Form1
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
            this.btnan = new System.Windows.Forms.Button();
            this.btnanden = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn2nguoi = new System.Windows.Forms.Button();
            this.btn1nguoi = new System.Windows.Forms.Button();
            this.btnDauHang = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.diemden = new System.Windows.Forms.TextBox();
            this.diemtrang = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnan
            // 
            this.btnan.BackColor = System.Drawing.Color.Transparent;
            this.btnan.BackgroundImage = global::democovay.Properties.Resources.quancotrangic;
            this.btnan.Location = new System.Drawing.Point(398, 347);
            this.btnan.Name = "btnan";
            this.btnan.Size = new System.Drawing.Size(80, 80);
            this.btnan.TabIndex = 0;
            this.btnan.UseVisualStyleBackColor = false;
            this.btnan.Click += new System.EventHandler(this.btnan_Click);
            // 
            // btnanden
            // 
            this.btnanden.BackColor = System.Drawing.Color.Transparent;
            this.btnanden.BackgroundImage = global::democovay.Properties.Resources.quancdenic;
            this.btnanden.Location = new System.Drawing.Point(72, 347);
            this.btnanden.Name = "btnanden";
            this.btnanden.Size = new System.Drawing.Size(80, 80);
            this.btnanden.TabIndex = 1;
            this.btnanden.Text = "an quan den";
            this.btnanden.UseVisualStyleBackColor = false;
            this.btnanden.Click += new System.EventHandler(this.btnanden_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(785, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(598, 705);
            this.panel1.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::democovay.Properties.Resources.khungquanco1;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.btn2nguoi);
            this.groupBox1.Controls.Add(this.btn1nguoi);
            this.groupBox1.Controls.Add(this.btnDauHang);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.pctLogo);
            this.groupBox1.Controls.Add(this.diemden);
            this.groupBox1.Controls.Add(this.diemtrang);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnan);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnanden);
            this.groupBox1.Location = new System.Drawing.Point(19, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(556, 610);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(222, 147);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(275, 34);
            this.label8.TabIndex = 15;
            this.label8.Text = "SỐ NGƯỜI CHƠI";
            // 
            // btn2nguoi
            // 
            this.btn2nguoi.BackColor = System.Drawing.Color.Aquamarine;
            this.btn2nguoi.Location = new System.Drawing.Point(367, 202);
            this.btn2nguoi.Name = "btn2nguoi";
            this.btn2nguoi.Size = new System.Drawing.Size(130, 25);
            this.btn2nguoi.TabIndex = 14;
            this.btn2nguoi.Text = "2 Người Chơi";
            this.btn2nguoi.UseVisualStyleBackColor = false;
            this.btn2nguoi.Click += new System.EventHandler(this.btn2nguoi_Click);
            // 
            // btn1nguoi
            // 
            this.btn1nguoi.BackColor = System.Drawing.Color.Aquamarine;
            this.btn1nguoi.Location = new System.Drawing.Point(215, 202);
            this.btn1nguoi.Name = "btn1nguoi";
            this.btn1nguoi.Size = new System.Drawing.Size(130, 25);
            this.btn1nguoi.TabIndex = 13;
            this.btn1nguoi.Text = "1 Người Chơi";
            this.btn1nguoi.UseVisualStyleBackColor = false;
            this.btn1nguoi.Click += new System.EventHandler(this.btn1nguoi_Click);
            // 
            // btnDauHang
            // 
            this.btnDauHang.BackgroundImage = global::democovay.Properties.Resources.DauHang;
            this.btnDauHang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDauHang.Location = new System.Drawing.Point(238, 347);
            this.btnDauHang.Name = "btnDauHang";
            this.btnDauHang.Size = new System.Drawing.Size(80, 80);
            this.btnDauHang.TabIndex = 12;
            this.btnDauHang.UseVisualStyleBackColor = true;
            this.btnDauHang.Click += new System.EventHandler(this.btnDauHang_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Verdana", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(359, 264);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(147, 34);
            this.label7.TabIndex = 11;
            this.label7.Text = "Bên Đen";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(42, 264);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(177, 34);
            this.label6.TabIndex = 10;
            this.label6.Text = "Bên Trắng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(164, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(223, 34);
            this.label5.TabIndex = 9;
            this.label5.Text = "Game Cờ Vây";
            // 
            // pctLogo
            // 
            this.pctLogo.BackgroundImage = global::democovay.Properties.Resources.GoGame;
            this.pctLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pctLogo.Location = new System.Drawing.Point(48, 89);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(133, 137);
            this.pctLogo.TabIndex = 5;
            this.pctLogo.TabStop = false;
            // 
            // diemden
            // 
            this.diemden.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.diemden.Location = new System.Drawing.Point(397, 508);
            this.diemden.Name = "diemden";
            this.diemden.Size = new System.Drawing.Size(100, 22);
            this.diemden.TabIndex = 7;
            this.diemden.TextChanged += new System.EventHandler(this.diemden_TextChanged);
            // 
            // diemtrang
            // 
            this.diemtrang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.diemtrang.Location = new System.Drawing.Point(61, 508);
            this.diemtrang.Name = "diemtrang";
            this.diemtrang.Size = new System.Drawing.Size(100, 22);
            this.diemtrang.TabIndex = 6;
            this.diemtrang.TextChanged += new System.EventHandler(this.diemtrang_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(339, 455);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(181, 27);
            this.label4.TabIndex = 5;
            this.label4.Text = "Số quân bị ăn: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 455);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "Số quân bị ăn:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Yellow;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(393, 310);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ăn quân";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Yellow;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 310);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ăn quân";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.BackgroundImage = global::democovay.Properties.Resources.bancovay6;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1648, 745);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Game Cờ Vây";
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnan;
        private System.Windows.Forms.Button btnanden;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox diemden;
        private System.Windows.Forms.TextBox diemtrang;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnDauHang;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn2nguoi;
        private System.Windows.Forms.Button btn1nguoi;
    }
}

