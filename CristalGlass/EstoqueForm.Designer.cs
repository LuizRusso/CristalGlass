namespace CristalGlass
{
    partial class EstoqueForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            nomeEstoqueLabel = new Label();
            quantidadeEstoquelabel = new Label();
            precoEstoqueLabel = new Label();
            nomeEstoqueTextBox = new TextBox();
            quantidadeEstoqueTextBox = new TextBox();
            precoEstoqueTextBox = new TextBox();
            salvarButton = new Button();
            editarButton = new Button();
            excluirButton = new Button();
            limparButton = new Button();
            produtosDataGridView = new DataGridView();
            pesquisaLabel = new Label();
            pesquisaTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)produtosDataGridView).BeginInit();
            SuspendLayout();
            // 
            // nomeEstoqueLabel
            // 
            nomeEstoqueLabel.AutoSize = true;
            nomeEstoqueLabel.Location = new Point(53, 60);
            nomeEstoqueLabel.Name = "nomeEstoqueLabel";
            nomeEstoqueLabel.Size = new Size(61, 25);
            nomeEstoqueLabel.TabIndex = 0;
            nomeEstoqueLabel.Text = "Nome";
            // 
            // quantidadeEstoquelabel
            // 
            quantidadeEstoquelabel.AutoSize = true;
            quantidadeEstoquelabel.Location = new Point(226, 60);
            quantidadeEstoquelabel.Name = "quantidadeEstoquelabel";
            quantidadeEstoquelabel.Size = new Size(105, 25);
            quantidadeEstoquelabel.TabIndex = 1;
            quantidadeEstoquelabel.Text = "Quantidade";
            quantidadeEstoquelabel.Click += label2_Click;
            // 
            // precoEstoqueLabel
            // 
            precoEstoqueLabel.AutoSize = true;
            precoEstoqueLabel.Location = new Point(396, 60);
            precoEstoqueLabel.Name = "precoEstoqueLabel";
            precoEstoqueLabel.Size = new Size(56, 25);
            precoEstoqueLabel.TabIndex = 2;
            precoEstoqueLabel.Text = "Preço";
            // 
            // nomeEstoqueTextBox
            // 
            nomeEstoqueTextBox.Location = new Point(53, 88);
            nomeEstoqueTextBox.Name = "nomeEstoqueTextBox";
            nomeEstoqueTextBox.Size = new Size(143, 31);
            nomeEstoqueTextBox.TabIndex = 3;
            // 
            // quantidadeEstoqueTextBox
            // 
            quantidadeEstoqueTextBox.Location = new Point(226, 88);
            quantidadeEstoqueTextBox.Name = "quantidadeEstoqueTextBox";
            quantidadeEstoqueTextBox.Size = new Size(143, 31);
            quantidadeEstoqueTextBox.TabIndex = 4;
            // 
            // precoEstoqueTextBox
            // 
            precoEstoqueTextBox.Location = new Point(396, 88);
            precoEstoqueTextBox.Name = "precoEstoqueTextBox";
            precoEstoqueTextBox.Size = new Size(143, 31);
            precoEstoqueTextBox.TabIndex = 5;
            // 
            // salvarButton
            // 
            salvarButton.Location = new Point(53, 159);
            salvarButton.Name = "salvarButton";
            salvarButton.Size = new Size(112, 34);
            salvarButton.TabIndex = 6;
            salvarButton.Text = "Salvar";
            salvarButton.UseVisualStyleBackColor = true;
            salvarButton.Click += salvarButton_Click;
            // 
            // editarButton
            // 
            editarButton.Location = new Point(171, 159);
            editarButton.Name = "editarButton";
            editarButton.Size = new Size(112, 34);
            editarButton.TabIndex = 7;
            editarButton.Text = "Editar";
            editarButton.UseVisualStyleBackColor = true;
            editarButton.Click += editarButton_Click;
            // 
            // excluirButton
            // 
            excluirButton.Location = new Point(289, 159);
            excluirButton.Name = "excluirButton";
            excluirButton.Size = new Size(112, 34);
            excluirButton.TabIndex = 8;
            excluirButton.Text = "Excluir";
            excluirButton.UseVisualStyleBackColor = true;
            excluirButton.Click += excluirButton_Click;
            // 
            // limparButton
            // 
            limparButton.Location = new Point(407, 159);
            limparButton.Name = "limparButton";
            limparButton.Size = new Size(112, 34);
            limparButton.TabIndex = 9;
            limparButton.Text = "limpar";
            limparButton.UseVisualStyleBackColor = true;
            limparButton.Click += limparButton_Click;
            // 
            // produtosDataGridView
            // 
            produtosDataGridView.AllowUserToAddRows = false;
            dataGridViewCellStyle1.SelectionBackColor = Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = Color.Gray;
            produtosDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            produtosDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            produtosDataGridView.BackgroundColor = Color.White;
            produtosDataGridView.BorderStyle = BorderStyle.Fixed3D;
            produtosDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            produtosDataGridView.Location = new Point(59, 211);
            produtosDataGridView.MultiSelect = false;
            produtosDataGridView.Name = "produtosDataGridView";
            produtosDataGridView.ReadOnly = true;
            produtosDataGridView.RowHeadersVisible = false;
            produtosDataGridView.RowHeadersWidth = 62;
            produtosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            produtosDataGridView.Size = new Size(477, 197);
            produtosDataGridView.TabIndex = 10;
            produtosDataGridView.CellClick += produtosDataGridView_CellClick;
            // 
            // pesquisaLabel
            // 
            pesquisaLabel.AutoSize = true;
            pesquisaLabel.Location = new Point(53, 26);
            pesquisaLabel.Name = "pesquisaLabel";
            pesquisaLabel.Size = new Size(90, 25);
            pesquisaLabel.TabIndex = 11;
            pesquisaLabel.Text = "Pesquisar:";
            // 
            // pesquisaTextBox
            // 
            pesquisaTextBox.Location = new Point(145, 26);
            pesquisaTextBox.Name = "pesquisaTextBox";
            pesquisaTextBox.Size = new Size(394, 31);
            pesquisaTextBox.TabIndex = 12;
            pesquisaTextBox.TextChanged += pesquisaTextBox_TextChanged;
            // 
            // EstoqueForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pesquisaTextBox);
            Controls.Add(pesquisaLabel);
            Controls.Add(produtosDataGridView);
            Controls.Add(limparButton);
            Controls.Add(excluirButton);
            Controls.Add(editarButton);
            Controls.Add(salvarButton);
            Controls.Add(precoEstoqueTextBox);
            Controls.Add(quantidadeEstoqueTextBox);
            Controls.Add(nomeEstoqueTextBox);
            Controls.Add(precoEstoqueLabel);
            Controls.Add(quantidadeEstoquelabel);
            Controls.Add(nomeEstoqueLabel);
            Name = "EstoqueForm";
            Text = "EstoqueForm";
            Load += EstoqueForm_Load;
            ((System.ComponentModel.ISupportInitialize)produtosDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nomeEstoqueLabel;
        private Label quantidadeEstoquelabel;
        private Label precoEstoqueLabel;
        private TextBox nomeEstoqueTextBox;
        private TextBox quantidadeEstoqueTextBox;
        private TextBox precoEstoqueTextBox;
        private Button salvarButton;
        private Button editarButton;
        private Button excluirButton;
        private Button limparButton;
        private DataGridView produtosDataGridView;
        private Label pesquisaLabel;
        private TextBox pesquisaTextBox;
    }
}