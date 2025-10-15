namespace Karatsuba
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_NhapA = new System.Windows.Forms.TextBox();
            this.txt_NhapB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_TinhChuoiDau = new System.Windows.Forms.Button();
            this.btn_TinhChuoiGiua = new System.Windows.Forms.Button();
            this.btn_TinhChuoiCuoi = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_XL_ChuoiCuoi3 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiGiua3 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiDau3 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiCuoi2 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiGiua2 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiDau2 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiCuoi1 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiGiua1 = new System.Windows.Forms.TextBox();
            this.txt_XL_ChuoiDau1 = new System.Windows.Forms.TextBox();
            this.txt_ChuoiDau = new System.Windows.Forms.TextBox();
            this.txt_ChuoiGiua = new System.Windows.Forms.TextBox();
            this.txt_ChuoiCuoi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_CatChuoi = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_KetQua = new System.Windows.Forms.TextBox();
            this.btn_KetQua = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.btn_LoadTreeView = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(318, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "KARATSUBA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(49, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "NHẬP 2 SỐ NGUYÊN (";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txt_NhapA
            // 
            this.txt_NhapA.Location = new System.Drawing.Point(219, 87);
            this.txt_NhapA.Name = "txt_NhapA";
            this.txt_NhapA.Size = new System.Drawing.Size(220, 20);
            this.txt_NhapA.TabIndex = 2;
            // 
            // txt_NhapB
            // 
            this.txt_NhapB.Location = new System.Drawing.Point(462, 88);
            this.txt_NhapB.Name = "txt_NhapB";
            this.txt_NhapB.Size = new System.Drawing.Size(220, 20);
            this.txt_NhapB.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(445, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = ":";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(688, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(12, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = ")";
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.btn_TinhChuoiDau);
            this.groupBox1.Controls.Add(this.btn_TinhChuoiGiua);
            this.groupBox1.Controls.Add(this.btn_TinhChuoiCuoi);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiCuoi3);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiGiua3);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiDau3);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiCuoi2);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiGiua2);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiDau2);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiCuoi1);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiGiua1);
            this.groupBox1.Controls.Add(this.txt_XL_ChuoiDau1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(52, 212);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(788, 199);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Các bước xử lý";
            // 
            // btn_TinhChuoiDau
            // 
            this.btn_TinhChuoiDau.Location = new System.Drawing.Point(639, 39);
            this.btn_TinhChuoiDau.Name = "btn_TinhChuoiDau";
            this.btn_TinhChuoiDau.Size = new System.Drawing.Size(127, 23);
            this.btn_TinhChuoiDau.TabIndex = 10;
            this.btn_TinhChuoiDau.Text = "Tính chuỗi đầu";
            this.btn_TinhChuoiDau.UseVisualStyleBackColor = true;
            // 
            // btn_TinhChuoiGiua
            // 
            this.btn_TinhChuoiGiua.Location = new System.Drawing.Point(639, 94);
            this.btn_TinhChuoiGiua.Name = "btn_TinhChuoiGiua";
            this.btn_TinhChuoiGiua.Size = new System.Drawing.Size(127, 23);
            this.btn_TinhChuoiGiua.TabIndex = 11;
            this.btn_TinhChuoiGiua.Text = "Tính chuỗi giữa";
            this.btn_TinhChuoiGiua.UseVisualStyleBackColor = true;
            // 
            // btn_TinhChuoiCuoi
            // 
            this.btn_TinhChuoiCuoi.Location = new System.Drawing.Point(639, 145);
            this.btn_TinhChuoiCuoi.Name = "btn_TinhChuoiCuoi";
            this.btn_TinhChuoiCuoi.Size = new System.Drawing.Size(127, 23);
            this.btn_TinhChuoiCuoi.TabIndex = 12;
            this.btn_TinhChuoiCuoi.Text = "Tính chuỗi cuối";
            this.btn_TinhChuoiCuoi.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label11.Location = new System.Drawing.Point(27, 152);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 16);
            this.label11.TabIndex = 11;
            this.label11.Text = "Chuỗi cuối";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label10.Location = new System.Drawing.Point(27, 101);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 16);
            this.label10.TabIndex = 10;
            this.label10.Text = "Chuỗi giữa";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label9.Location = new System.Drawing.Point(27, 46);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 16);
            this.label9.TabIndex = 9;
            this.label9.Text = "Chuổi đầu";
            // 
            // txt_XL_ChuoiCuoi3
            // 
            this.txt_XL_ChuoiCuoi3.Location = new System.Drawing.Point(481, 146);
            this.txt_XL_ChuoiCuoi3.Name = "txt_XL_ChuoiCuoi3";
            this.txt_XL_ChuoiCuoi3.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiCuoi3.TabIndex = 8;
            // 
            // txt_XL_ChuoiGiua3
            // 
            this.txt_XL_ChuoiGiua3.Location = new System.Drawing.Point(296, 146);
            this.txt_XL_ChuoiGiua3.Name = "txt_XL_ChuoiGiua3";
            this.txt_XL_ChuoiGiua3.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiGiua3.TabIndex = 7;
            // 
            // txt_XL_ChuoiDau3
            // 
            this.txt_XL_ChuoiDau3.Location = new System.Drawing.Point(119, 146);
            this.txt_XL_ChuoiDau3.Name = "txt_XL_ChuoiDau3";
            this.txt_XL_ChuoiDau3.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiDau3.TabIndex = 6;
            // 
            // txt_XL_ChuoiCuoi2
            // 
            this.txt_XL_ChuoiCuoi2.Location = new System.Drawing.Point(481, 95);
            this.txt_XL_ChuoiCuoi2.Name = "txt_XL_ChuoiCuoi2";
            this.txt_XL_ChuoiCuoi2.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiCuoi2.TabIndex = 5;
            // 
            // txt_XL_ChuoiGiua2
            // 
            this.txt_XL_ChuoiGiua2.Location = new System.Drawing.Point(296, 95);
            this.txt_XL_ChuoiGiua2.Name = "txt_XL_ChuoiGiua2";
            this.txt_XL_ChuoiGiua2.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiGiua2.TabIndex = 4;
            // 
            // txt_XL_ChuoiDau2
            // 
            this.txt_XL_ChuoiDau2.Location = new System.Drawing.Point(119, 95);
            this.txt_XL_ChuoiDau2.Name = "txt_XL_ChuoiDau2";
            this.txt_XL_ChuoiDau2.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiDau2.TabIndex = 3;
            // 
            // txt_XL_ChuoiCuoi1
            // 
            this.txt_XL_ChuoiCuoi1.Location = new System.Drawing.Point(481, 40);
            this.txt_XL_ChuoiCuoi1.Name = "txt_XL_ChuoiCuoi1";
            this.txt_XL_ChuoiCuoi1.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiCuoi1.TabIndex = 2;
            // 
            // txt_XL_ChuoiGiua1
            // 
            this.txt_XL_ChuoiGiua1.Location = new System.Drawing.Point(296, 40);
            this.txt_XL_ChuoiGiua1.Name = "txt_XL_ChuoiGiua1";
            this.txt_XL_ChuoiGiua1.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiGiua1.TabIndex = 1;
            // 
            // txt_XL_ChuoiDau1
            // 
            this.txt_XL_ChuoiDau1.Location = new System.Drawing.Point(119, 40);
            this.txt_XL_ChuoiDau1.Name = "txt_XL_ChuoiDau1";
            this.txt_XL_ChuoiDau1.Size = new System.Drawing.Size(134, 22);
            this.txt_XL_ChuoiDau1.TabIndex = 0;
            // 
            // txt_ChuoiDau
            // 
            this.txt_ChuoiDau.Location = new System.Drawing.Point(171, 158);
            this.txt_ChuoiDau.Name = "txt_ChuoiDau";
            this.txt_ChuoiDau.Size = new System.Drawing.Size(149, 20);
            this.txt_ChuoiDau.TabIndex = 7;
            // 
            // txt_ChuoiGiua
            // 
            this.txt_ChuoiGiua.Location = new System.Drawing.Point(348, 158);
            this.txt_ChuoiGiua.Name = "txt_ChuoiGiua";
            this.txt_ChuoiGiua.Size = new System.Drawing.Size(149, 20);
            this.txt_ChuoiGiua.TabIndex = 8;
            // 
            // txt_ChuoiCuoi
            // 
            this.txt_ChuoiCuoi.Location = new System.Drawing.Point(533, 158);
            this.txt_ChuoiCuoi.Name = "txt_ChuoiCuoi";
            this.txt_ChuoiCuoi.Size = new System.Drawing.Size(149, 20);
            this.txt_ChuoiCuoi.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(43, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Bước cắt chuỗi:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(206, 139);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Chuổi đầu";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(388, 139);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 16);
            this.label7.TabIndex = 3;
            this.label7.Text = "Chuỗi giữa";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(570, 139);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Chuỗi cuối";
            // 
            // btn_CatChuoi
            // 
            this.btn_CatChuoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_CatChuoi.Location = new System.Drawing.Point(702, 156);
            this.btn_CatChuoi.Name = "btn_CatChuoi";
            this.btn_CatChuoi.Size = new System.Drawing.Size(116, 23);
            this.btn_CatChuoi.TabIndex = 9;
            this.btn_CatChuoi.Text = "Bước cắt chuỗi";
            this.btn_CatChuoi.UseVisualStyleBackColor = true;
            this.btn_CatChuoi.Click += new System.EventHandler(this.btn_CatChuoi_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label12.Location = new System.Drawing.Point(49, 443);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 16);
            this.label12.TabIndex = 12;
            this.label12.Text = "Kết quả: ";
            // 
            // txt_KetQua
            // 
            this.txt_KetQua.Location = new System.Drawing.Point(135, 439);
            this.txt_KetQua.Name = "txt_KetQua";
            this.txt_KetQua.Size = new System.Drawing.Size(532, 20);
            this.txt_KetQua.TabIndex = 13;
            // 
            // btn_KetQua
            // 
            this.btn_KetQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_KetQua.Location = new System.Drawing.Point(702, 436);
            this.btn_KetQua.Name = "btn_KetQua";
            this.btn_KetQua.Size = new System.Drawing.Size(127, 23);
            this.btn_KetQua.TabIndex = 14;
            this.btn_KetQua.Text = "Kết quả";
            this.btn_KetQua.UseVisualStyleBackColor = true;
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Thoat.Location = new System.Drawing.Point(348, 482);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(134, 23);
            this.btn_Thoat.TabIndex = 15;
            this.btn_Thoat.Text = "Thoát";
            this.btn_Thoat.UseVisualStyleBackColor = true;
            // 
            // btn_LoadTreeView
            // 
            this.btn_LoadTreeView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_LoadTreeView.Location = new System.Drawing.Point(592, 482);
            this.btn_LoadTreeView.Name = "btn_LoadTreeView";
            this.btn_LoadTreeView.Size = new System.Drawing.Size(122, 23);
            this.btn_LoadTreeView.TabIndex = 16;
            this.btn_LoadTreeView.Text = "Load_TreeView";
            this.btn_LoadTreeView.UseVisualStyleBackColor = true;
            this.btn_LoadTreeView.Click += new System.EventHandler(this.btn_LoadTreeView_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1075, 517);
            this.Controls.Add(this.btn_LoadTreeView);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_KetQua);
            this.Controls.Add(this.txt_KetQua);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btn_CatChuoi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_ChuoiCuoi);
            this.Controls.Add(this.txt_ChuoiGiua);
            this.Controls.Add(this.txt_ChuoiDau);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_NhapB);
            this.Controls.Add(this.txt_NhapA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_NhapA;
        private System.Windows.Forms.TextBox txt_NhapB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_ChuoiDau;
        private System.Windows.Forms.TextBox txt_ChuoiGiua;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_XL_ChuoiCuoi3;
        private System.Windows.Forms.TextBox txt_XL_ChuoiGiua3;
        private System.Windows.Forms.TextBox txt_XL_ChuoiDau3;
        private System.Windows.Forms.TextBox txt_XL_ChuoiCuoi2;
        private System.Windows.Forms.TextBox txt_XL_ChuoiGiua2;
        private System.Windows.Forms.TextBox txt_XL_ChuoiDau2;
        private System.Windows.Forms.TextBox txt_XL_ChuoiCuoi1;
        private System.Windows.Forms.TextBox txt_XL_ChuoiGiua1;
        private System.Windows.Forms.TextBox txt_XL_ChuoiDau1;
        private System.Windows.Forms.TextBox txt_ChuoiCuoi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_TinhChuoiDau;
        private System.Windows.Forms.Button btn_TinhChuoiGiua;
        private System.Windows.Forms.Button btn_TinhChuoiCuoi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_CatChuoi;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_KetQua;
        private System.Windows.Forms.Button btn_KetQua;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.Button btn_LoadTreeView;
    }
}

