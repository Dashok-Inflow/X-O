namespace X_OWindowsFormsApp
{
    partial class WelcomeForm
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
            this.nextButton = new System.Windows.Forms.Button();
            this.userNumberLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.oRadioButton = new System.Windows.Forms.RadioButton();
            this.xRadioButton = new System.Windows.Forms.RadioButton();
            this.userNameTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nextButton
            // 
            this.nextButton.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextButton.Location = new System.Drawing.Point(421, 386);
            this.nextButton.Margin = new System.Windows.Forms.Padding(4);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(236, 82);
            this.nextButton.TabIndex = 13;
            this.nextButton.Text = "Далее";
            this.nextButton.UseVisualStyleBackColor = true;
            this.nextButton.Click += new System.EventHandler(this.nextButton_Click);
            // 
            // userNumberLabel
            // 
            this.userNumberLabel.AutoSize = true;
            this.userNumberLabel.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userNumberLabel.Location = new System.Drawing.Point(574, 104);
            this.userNumberLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.userNumberLabel.Name = "userNumberLabel";
            this.userNumberLabel.Size = new System.Drawing.Size(30, 34);
            this.userNumberLabel.TabIndex = 12;
            this.userNumberLabel.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(434, 104);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 34);
            this.label2.TabIndex = 11;
            this.label2.Text = "Игрок №";
            // 
            // oRadioButton
            // 
            this.oRadioButton.AutoSize = true;
            this.oRadioButton.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oRadioButton.Location = new System.Drawing.Point(592, 309);
            this.oRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.oRadioButton.Name = "oRadioButton";
            this.oRadioButton.Size = new System.Drawing.Size(180, 38);
            this.oRadioButton.TabIndex = 10;
            this.oRadioButton.TabStop = true;
            this.oRadioButton.Text = "Нолики \"О\"";
            this.oRadioButton.UseVisualStyleBackColor = true;
            // 
            // xRadioButton
            // 
            this.xRadioButton.AutoSize = true;
            this.xRadioButton.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xRadioButton.Location = new System.Drawing.Point(268, 309);
            this.xRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.xRadioButton.Name = "xRadioButton";
            this.xRadioButton.Size = new System.Drawing.Size(201, 38);
            this.xRadioButton.TabIndex = 9;
            this.xRadioButton.TabStop = true;
            this.xRadioButton.Text = "Крестики \"Х\"";
            this.xRadioButton.UseVisualStyleBackColor = true;
            // 
            // userNameTextBox
            // 
            this.userNameTextBox.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userNameTextBox.Location = new System.Drawing.Point(337, 230);
            this.userNameTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.userNameTextBox.Name = "userNameTextBox";
            this.userNameTextBox.Size = new System.Drawing.Size(387, 41);
            this.userNameTextBox.TabIndex = 8;
            this.userNameTextBox.TextChanged += new System.EventHandler(this.userNameTextBox_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(413, 158);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 44);
            this.label1.TabIndex = 7;
            this.label1.Text = "Введите имя";
            // 
            // WelcomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 503);
            this.Controls.Add(this.nextButton);
            this.Controls.Add(this.userNumberLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.oRadioButton);
            this.Controls.Add(this.xRadioButton);
            this.Controls.Add(this.userNameTextBox);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "WelcomeForm";
            this.Text = "X-0";
            this.Load += new System.EventHandler(this.WelcomeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.Label userNumberLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton oRadioButton;
        private System.Windows.Forms.RadioButton xRadioButton;
        private System.Windows.Forms.TextBox userNameTextBox;
        private System.Windows.Forms.Label label1;
    }
}