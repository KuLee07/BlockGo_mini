namespace BlockGo_ControlPanel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            GameModeSelect = new ComboBox();
            btnOK = new Button();
            txtMsg = new RichTextBox();
            btnConfirm = new Button();
            btnCancel = new Button();
            PlayerShapeBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtMCTStime = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // GameModeSelect
            // 
            GameModeSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            GameModeSelect.Font = new Font("Microsoft JhengHei UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 136);
            GameModeSelect.FormattingEnabled = true;
            GameModeSelect.Items.AddRange(new object[] { "MCTS VS MCTS", "玩家 VS MCTS" });
            GameModeSelect.Location = new Point(582, 144);
            GameModeSelect.Name = "GameModeSelect";
            GameModeSelect.Size = new Size(283, 50);
            GameModeSelect.TabIndex = 0;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(802, 90);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(63, 50);
            btnOK.TabIndex = 1;
            btnOK.Text = "GO";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // txtMsg
            // 
            txtMsg.Location = new Point(582, 12);
            txtMsg.Name = "txtMsg";
            txtMsg.ReadOnly = true;
            txtMsg.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtMsg.Size = new Size(214, 128);
            txtMsg.TabIndex = 2;
            txtMsg.Text = "*系統訊息*";
            // 
            // btnConfirm
            // 
            btnConfirm.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btnConfirm.Location = new Point(443, 88);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(133, 50);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "確定落子";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btnCancel.Location = new Point(443, 144);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 50);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "清除落子";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // PlayerShapeBox
            // 
            PlayerShapeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PlayerShapeBox.FormattingEnabled = true;
            PlayerShapeBox.Location = new Point(517, 55);
            PlayerShapeBox.Name = "PlayerShapeBox";
            PlayerShapeBox.Size = new Size(59, 27);
            PlayerShapeBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(443, 58);
            label1.Name = "label1";
            label1.Size = new Size(69, 19);
            label1.TabIndex = 6;
            label1.Text = "棋型代號";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(443, 12);
            label2.Name = "label2";
            label2.Size = new Size(50, 38);
            label2.TabIndex = 8;
            label2.Text = "MCTS\r\n次數";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMCTStime
            // 
            txtMCTStime.Font = new Font("Microsoft JhengHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 136);
            txtMCTStime.Location = new Point(499, 12);
            txtMCTStime.MaxLength = 10000;
            txtMCTStime.Name = "txtMCTStime";
            txtMCTStime.Size = new Size(77, 37);
            txtMCTStime.TabIndex = 9;
            txtMCTStime.Text = "500";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(443, 200);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(367, 233);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(879, 445);
            Controls.Add(pictureBox1);
            Controls.Add(txtMCTStime);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(PlayerShapeBox);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(txtMsg);
            Controls.Add(btnOK);
            Controls.Add(GameModeSelect);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox GameModeSelect;
        private Button btnOK;
        private RichTextBox txtMsg;
        private Button btnConfirm;
        private Button btnCancel;
        private ComboBox PlayerShapeBox;
        private Label label1;
        private Label label2;
        private TextBox txtMCTStime;
        private PictureBox pictureBox1;
    }
}
