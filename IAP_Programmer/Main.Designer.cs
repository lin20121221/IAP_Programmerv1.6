namespace IAP_Demo
{
    partial class IAP_Programmer
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.comboBoxPortName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonDownload = new System.Windows.Forms.Button();
            this.buttonOpenfile = new System.Windows.Forms.Button();
            this.textBoxFilePath = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.textBox_StartAddress = new System.Windows.Forms.TextBox();
            this.comboBoxBaudRate = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_DataLength = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_Crc = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // comboBoxPortName
            // 
            this.comboBoxPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPortName.Font = new System.Drawing.Font("Verdana", 10F);
            this.comboBoxPortName.FormattingEnabled = true;
            this.comboBoxPortName.Location = new System.Drawing.Point(163, 86);
            this.comboBoxPortName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxPortName.Name = "comboBoxPortName";
            this.comboBoxPortName.Size = new System.Drawing.Size(425, 33);
            this.comboBoxPortName.TabIndex = 0;
            this.comboBoxPortName.SelectedIndexChanged += new System.EventHandler(this.comboBoxPortName_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 10F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(33, 90);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 25);
            this.label2.TabIndex = 8;
            this.label2.Text = "UART Port";
            // 
            // buttonDownload
            // 
            this.buttonDownload.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.buttonDownload.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDownload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.buttonDownload.Location = new System.Drawing.Point(796, 188);
            this.buttonDownload.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonDownload.Name = "buttonDownload";
            this.buttonDownload.Size = new System.Drawing.Size(238, 112);
            this.buttonDownload.TabIndex = 7;
            this.buttonDownload.Text = "Download";
            this.buttonDownload.UseVisualStyleBackColor = false;
            this.buttonDownload.Click += new System.EventHandler(this.buttonDownload_Click);
            // 
            // buttonOpenfile
            // 
            this.buttonOpenfile.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonOpenfile.Location = new System.Drawing.Point(980, 355);
            this.buttonOpenfile.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonOpenfile.Name = "buttonOpenfile";
            this.buttonOpenfile.Size = new System.Drawing.Size(55, 40);
            this.buttonOpenfile.TabIndex = 6;
            this.buttonOpenfile.Text = ".....";
            this.buttonOpenfile.UseVisualStyleBackColor = true;
            this.buttonOpenfile.Click += new System.EventHandler(this.buttonOpenfile_Click);
            // 
            // textBoxFilePath
            // 
            this.textBoxFilePath.AllowDrop = true;
            this.textBoxFilePath.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBoxFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxFilePath.Font = new System.Drawing.Font("Verdana", 10F);
            this.textBoxFilePath.Location = new System.Drawing.Point(37, 360);
            this.textBoxFilePath.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.textBoxFilePath.Name = "textBoxFilePath";
            this.textBoxFilePath.ReadOnly = true;
            this.textBoxFilePath.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxFilePath.Size = new System.Drawing.Size(934, 32);
            this.textBoxFilePath.TabIndex = 5;
            this.textBoxFilePath.TabStop = false;
            this.textBoxFilePath.TextChanged += new System.EventHandler(this.textBoxFile1Path_TextChanged);
            this.textBoxFilePath.DragDrop += new System.Windows.Forms.DragEventHandler(this.textBoxFile1Path_DragDrop);
            this.textBoxFilePath.DragEnter += new System.Windows.Forms.DragEventHandler(this.textBoxFile1Path_DragEnter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 10F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(33, 188);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 25);
            this.label1.TabIndex = 98;
            this.label1.Text = "Data Start Address (HEX)";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 2000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // textBox_StartAddress
            // 
            this.textBox_StartAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_StartAddress.Font = new System.Drawing.Font("Verdana", 10F);
            this.textBox_StartAddress.Location = new System.Drawing.Point(321, 188);
            this.textBox_StartAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_StartAddress.MaxLength = 8;
            this.textBox_StartAddress.Name = "textBox_StartAddress";
            this.textBox_StartAddress.Size = new System.Drawing.Size(412, 25);
            this.textBox_StartAddress.TabIndex = 2;
            this.textBox_StartAddress.Text = "08010000";
            this.textBox_StartAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_StartAddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_hexdata_KeyPress);
            // 
            // comboBoxBaudRate
            // 
            this.comboBoxBaudRate.Font = new System.Drawing.Font("Verdana", 10F);
            this.comboBoxBaudRate.FormattingEnabled = true;
            this.comboBoxBaudRate.Items.AddRange(new object[] {
            "110",
            "300",
            "600",
            "1200",
            "2400",
            "4800",
            "9600",
            "14400",
            "19200",
            "38400",
            "57600",
            "115200",
            "128000",
            "230400",
            "256000",
            "460800",
            "921600",
            "1228800",
            "1382400"});
            this.comboBoxBaudRate.Location = new System.Drawing.Point(742, 86);
            this.comboBoxBaudRate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxBaudRate.MaxLength = 10;
            this.comboBoxBaudRate.Name = "comboBoxBaudRate";
            this.comboBoxBaudRate.Size = new System.Drawing.Size(292, 33);
            this.comboBoxBaudRate.TabIndex = 1;
            this.comboBoxBaudRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBoxBaudRate_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 10F);
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(622, 90);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 25);
            this.label6.TabIndex = 111;
            this.label6.Text = "Baud Rate";
            // 
            // textBox_DataLength
            // 
            this.textBox_DataLength.Font = new System.Drawing.Font("Verdana", 10F);
            this.textBox_DataLength.Location = new System.Drawing.Point(174, 265);
            this.textBox_DataLength.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_DataLength.MaxLength = 12;
            this.textBox_DataLength.Name = "textBox_DataLength";
            this.textBox_DataLength.ReadOnly = true;
            this.textBox_DataLength.Size = new System.Drawing.Size(241, 32);
            this.textBox_DataLength.TabIndex = 3;
            this.textBox_DataLength.TabStop = false;
            this.textBox_DataLength.Text = "0";
            this.textBox_DataLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 10F);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(33, 269);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 25);
            this.label4.TabIndex = 111;
            this.label4.Text = "Data Length";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 10F);
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(433, 269);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 25);
            this.label5.TabIndex = 111;
            this.label5.Text = "Data CRC";
            // 
            // textBox_Crc
            // 
            this.textBox_Crc.Font = new System.Drawing.Font("Verdana", 10F);
            this.textBox_Crc.Location = new System.Drawing.Point(562, 265);
            this.textBox_Crc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_Crc.MaxLength = 12;
            this.textBox_Crc.Name = "textBox_Crc";
            this.textBox_Crc.ReadOnly = true;
            this.textBox_Crc.Size = new System.Drawing.Size(169, 32);
            this.textBox_Crc.TabIndex = 4;
            this.textBox_Crc.TabStop = false;
            this.textBox_Crc.Text = "0";
            this.textBox_Crc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // IAP_Programmer
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(1083, 456);
            this.Controls.Add(this.comboBoxBaudRate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_Crc);
            this.Controls.Add(this.textBox_DataLength);
            this.Controls.Add(this.textBox_StartAddress);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonDownload);
            this.Controls.Add(this.buttonOpenfile);
            this.Controls.Add(this.textBoxFilePath);
            this.Controls.Add(this.comboBoxPortName);
            this.Controls.Add(this.label2);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "IAP_Programmer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IAP_Programmer_V1.7";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IAPDemo_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxPortName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonDownload;
        private System.Windows.Forms.Button buttonOpenfile;
        private System.Windows.Forms.TextBox textBoxFilePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox textBox_StartAddress;
        private System.Windows.Forms.ComboBox comboBoxBaudRate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_DataLength;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_Crc;
    }
}

