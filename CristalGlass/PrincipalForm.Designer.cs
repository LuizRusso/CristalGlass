namespace CristalGlass
{
    partial class PrincipalForm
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
            statusStrip1 = new StatusStrip();
            usuarioToolStripStatusLabel = new ToolStripStatusLabel();
            satusToolStripStatusLabel = new ToolStripStatusLabel();
            dataToolStripStatusLabel = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            menuEstoqueToolStripMenuItem = new ToolStripMenuItem();
            menuServiçosToolStripMenuItem = new ToolStripMenuItem();
            menuComprasToolStripMenuItem = new ToolStripMenuItem();
            movimentaçãoToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            principalPanel = new Panel();
            gerenciaToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { usuarioToolStripStatusLabel, satusToolStripStatusLabel, dataToolStripStatusLabel });
            statusStrip1.Location = new Point(0, 790);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1562, 32);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // usuarioToolStripStatusLabel
            // 
            usuarioToolStripStatusLabel.Name = "usuarioToolStripStatusLabel";
            usuarioToolStripStatusLabel.Size = new Size(72, 25);
            usuarioToolStripStatusLabel.Text = "Usuario";
            // 
            // satusToolStripStatusLabel
            // 
            satusToolStripStatusLabel.Name = "satusToolStripStatusLabel";
            satusToolStripStatusLabel.Size = new Size(60, 25);
            satusToolStripStatusLabel.Text = "Status";
            // 
            // dataToolStripStatusLabel
            // 
            dataToolStripStatusLabel.Name = "dataToolStripStatusLabel";
            dataToolStripStatusLabel.Size = new Size(49, 25);
            dataToolStripStatusLabel.Text = "Data";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem, cadastroToolStripMenuItem, movimentaçãoToolStripMenuItem, ajudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1562, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sairToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(90, 29);
            sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(143, 34);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuEstoqueToolStripMenuItem, menuServiçosToolStripMenuItem, menuComprasToolStripMenuItem });
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(99, 29);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // menuEstoqueToolStripMenuItem
            // 
            menuEstoqueToolStripMenuItem.Name = "menuEstoqueToolStripMenuItem";
            menuEstoqueToolStripMenuItem.Size = new Size(270, 34);
            menuEstoqueToolStripMenuItem.Text = "Estoque";
            menuEstoqueToolStripMenuItem.Click += menuEstoqueToolStripMenuItem_Click;
            // 
            // menuServiçosToolStripMenuItem
            // 
            menuServiçosToolStripMenuItem.Name = "menuServiçosToolStripMenuItem";
            menuServiçosToolStripMenuItem.Size = new Size(270, 34);
            menuServiçosToolStripMenuItem.Text = "Serviços";
            menuServiçosToolStripMenuItem.Click += menuServiçosToolStripMenuItem_Click;
            // 
            // menuComprasToolStripMenuItem
            // 
            menuComprasToolStripMenuItem.Name = "menuComprasToolStripMenuItem";
            menuComprasToolStripMenuItem.Size = new Size(270, 34);
            menuComprasToolStripMenuItem.Text = "Compras";
            menuComprasToolStripMenuItem.Click += menuComprasToolStripMenuItem_Click;
            // 
            // movimentaçãoToolStripMenuItem
            // 
            movimentaçãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gerenciaToolStripMenuItem });
            movimentaçãoToolStripMenuItem.Name = "movimentaçãoToolStripMenuItem";
            movimentaçãoToolStripMenuItem.Size = new Size(146, 29);
            movimentaçãoToolStripMenuItem.Text = "Movimentação";
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(74, 29);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // principalPanel
            // 
            principalPanel.Dock = DockStyle.Fill;
            principalPanel.Location = new Point(0, 33);
            principalPanel.Name = "principalPanel";
            principalPanel.Size = new Size(1562, 757);
            principalPanel.TabIndex = 2;
            // 
            // gerenciaToolStripMenuItem
            // 
            gerenciaToolStripMenuItem.Name = "gerenciaToolStripMenuItem";
            gerenciaToolStripMenuItem.Size = new Size(270, 34);
            gerenciaToolStripMenuItem.Text = "Gerencia";
            gerenciaToolStripMenuItem.Click += gerenciaToolStripMenuItem_Click;
            // 
            // PrincipalForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1562, 822);
            Controls.Add(principalPanel);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "PrincipalForm";
            Text = "Sistema de Vidraçarias";
            Load += PrincipalForm_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem menuEstoqueToolStripMenuItem;
        private ToolStripMenuItem menuServiçosToolStripMenuItem;
        private ToolStripMenuItem menuComprasToolStripMenuItem;
        private ToolStripMenuItem movimentaçãoToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private Panel principalPanel;
        private ToolStripStatusLabel usuarioToolStripStatusLabel;
        private ToolStripStatusLabel satusToolStripStatusLabel;
        private ToolStripStatusLabel dataToolStripStatusLabel;
        private ToolStripMenuItem gerenciaToolStripMenuItem;
    }
}
