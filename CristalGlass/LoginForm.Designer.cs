namespace CristalGlass
{
    partial class LoginForm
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
            LoginButton = new Button();
            nomeLabel = new Label();
            senhaLabel = new Label();
            nomeTextBox = new TextBox();
            senhaTextBox = new TextBox();
            label = new Label();
            testLabel = new Label();
            SuspendLayout();
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(334, 317);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(112, 34);
            LoginButton.TabIndex = 0;
            LoginButton.Text = "Entrar";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // nomeLabel
            // 
            nomeLabel.AutoSize = true;
            nomeLabel.Location = new Point(358, 164);
            nomeLabel.Name = "nomeLabel";
            nomeLabel.Size = new Size(65, 25);
            nomeLabel.TabIndex = 1;
            nomeLabel.Text = "Nome:";
            // 
            // senhaLabel
            // 
            senhaLabel.AutoSize = true;
            senhaLabel.Location = new Point(358, 252);
            senhaLabel.Name = "senhaLabel";
            senhaLabel.Size = new Size(60, 25);
            senhaLabel.TabIndex = 2;
            senhaLabel.Text = "Senha";
            // 
            // nomeTextBox
            // 
            nomeTextBox.Location = new Point(307, 192);
            nomeTextBox.Name = "nomeTextBox";
            nomeTextBox.Size = new Size(180, 31);
            nomeTextBox.TabIndex = 3;
            // 
            // senhaTextBox
            // 
            senhaTextBox.Location = new Point(324, 280);
            senhaTextBox.Name = "senhaTextBox";
            senhaTextBox.Size = new Size(135, 31);
            senhaTextBox.TabIndex = 4;
            senhaTextBox.UseSystemPasswordChar = true;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label.ForeColor = SystemColors.MenuHighlight;
            label.Location = new Point(256, 25);
            label.Name = "label";
            label.Size = new Size(307, 60);
            label.TabIndex = 5;
            label.Text = "CRISTALGLASS";
            // 
            // testLabel
            // 
            testLabel.AutoSize = true;
            testLabel.ForeColor = SystemColors.Highlight;
            testLabel.Location = new Point(295, 99);
            testLabel.Name = "testLabel";
            testLabel.Size = new Size(204, 25);
            testLabel.TabIndex = 6;
            testLabel.Text = "Sistema para Vidraçarias";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(testLabel);
            Controls.Add(label);
            Controls.Add(senhaTextBox);
            Controls.Add(nomeTextBox);
            Controls.Add(senhaLabel);
            Controls.Add(nomeLabel);
            Controls.Add(LoginButton);
            Name = "LoginForm";
            Load += LoginForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoginButton;
        private Label nomeLabel;
        private Label senhaLabel;
        private TextBox nomeTextBox;
        private TextBox senhaTextBox;
        private Label label;
        private Label testLabel;
    }
}