namespace CristalGlass
{
    partial class ComprasForm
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
            ruaFornecedorLabel = new Label();
            cnpjFornecedorLabel = new Label();
            telefoneFornecedorLabel = new Label();
            emailFornecedorLabel = new Label();
            cnpjFornecedorTextBox = new TextBox();
            telefoneFornecedorTextBox = new TextBox();
            emailFronecedorTextBox = new TextBox();
            tipoMaterialComboBox = new Label();
            dataGridView1 = new DataGridView();
            salvarFornecedorButton = new Button();
            editarFornecedorButton = new Button();
            excluirFornecedorButton = new Button();
            limparFornecedorButton = new Button();
            fornecedorComboBox = new ComboBox();
            compraComboBox = new ComboBox();
            precoTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // ruaFornecedorLabel
            // 
            ruaFornecedorLabel.AutoSize = true;
            ruaFornecedorLabel.Location = new Point(52, 38);
            ruaFornecedorLabel.Name = "ruaFornecedorLabel";
            ruaFornecedorLabel.Size = new Size(159, 25);
            ruaFornecedorLabel.TabIndex = 0;
            ruaFornecedorLabel.Text = "Nome da Empresa";
            // 
            // cnpjFornecedorLabel
            // 
            cnpjFornecedorLabel.AutoSize = true;
            cnpjFornecedorLabel.Location = new Point(50, 103);
            cnpjFornecedorLabel.Name = "cnpjFornecedorLabel";
            cnpjFornecedorLabel.Size = new Size(51, 25);
            cnpjFornecedorLabel.TabIndex = 1;
            cnpjFornecedorLabel.Text = "CNPJ";
            // 
            // telefoneFornecedorLabel
            // 
            telefoneFornecedorLabel.AutoSize = true;
            telefoneFornecedorLabel.Location = new Point(47, 172);
            telefoneFornecedorLabel.Name = "telefoneFornecedorLabel";
            telefoneFornecedorLabel.Size = new Size(77, 25);
            telefoneFornecedorLabel.TabIndex = 2;
            telefoneFornecedorLabel.Text = "Telefone";
            // 
            // emailFornecedorLabel
            // 
            emailFornecedorLabel.AutoSize = true;
            emailFornecedorLabel.Location = new Point(44, 240);
            emailFornecedorLabel.Name = "emailFornecedorLabel";
            emailFornecedorLabel.Size = new Size(54, 25);
            emailFornecedorLabel.TabIndex = 3;
            emailFornecedorLabel.Text = "Email";
            // 
            // cnpjFornecedorTextBox
            // 
            cnpjFornecedorTextBox.Location = new Point(52, 138);
            cnpjFornecedorTextBox.Name = "cnpjFornecedorTextBox";
            cnpjFornecedorTextBox.Size = new Size(175, 31);
            cnpjFornecedorTextBox.TabIndex = 5;
            // 
            // telefoneFornecedorTextBox
            // 
            telefoneFornecedorTextBox.Location = new Point(52, 204);
            telefoneFornecedorTextBox.Name = "telefoneFornecedorTextBox";
            telefoneFornecedorTextBox.Size = new Size(150, 31);
            telefoneFornecedorTextBox.TabIndex = 6;
            // 
            // emailFronecedorTextBox
            // 
            emailFronecedorTextBox.Location = new Point(52, 268);
            emailFronecedorTextBox.Name = "emailFronecedorTextBox";
            emailFronecedorTextBox.Size = new Size(239, 31);
            emailFronecedorTextBox.TabIndex = 7;
            // 
            // tipoMaterialComboBox
            // 
            tipoMaterialComboBox.AutoSize = true;
            tipoMaterialComboBox.Location = new Point(44, 321);
            tipoMaterialComboBox.Name = "tipoMaterialComboBox";
            tipoMaterialComboBox.Size = new Size(80, 25);
            tipoMaterialComboBox.TabIndex = 9;
            tipoMaterialComboBox.Text = "Compra:";
            // 
            // dataGridView1
            // 
            dataGridView1.CausesValidation = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(297, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1161, 391);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // salvarFornecedorButton
            // 
            salvarFornecedorButton.Location = new Point(524, 408);
            salvarFornecedorButton.Name = "salvarFornecedorButton";
            salvarFornecedorButton.Size = new Size(111, 30);
            salvarFornecedorButton.TabIndex = 12;
            salvarFornecedorButton.Text = "Salvar";
            salvarFornecedorButton.UseVisualStyleBackColor = true;
            salvarFornecedorButton.Click += salvarFornecedorButton_Click;
            // 
            // editarFornecedorButton
            // 
            editarFornecedorButton.Location = new Point(692, 408);
            editarFornecedorButton.Name = "editarFornecedorButton";
            editarFornecedorButton.Size = new Size(111, 30);
            editarFornecedorButton.TabIndex = 13;
            editarFornecedorButton.Text = "Editar";
            editarFornecedorButton.UseVisualStyleBackColor = true;
            editarFornecedorButton.Click += editarFornecedorButton_Click;
            // 
            // excluirFornecedorButton
            // 
            excluirFornecedorButton.Location = new Point(866, 408);
            excluirFornecedorButton.Name = "excluirFornecedorButton";
            excluirFornecedorButton.Size = new Size(111, 30);
            excluirFornecedorButton.TabIndex = 14;
            excluirFornecedorButton.Text = "Excluir";
            excluirFornecedorButton.UseVisualStyleBackColor = true;
            excluirFornecedorButton.Click += excluirFornecedorButton_Click;
            // 
            // limparFornecedorButton
            // 
            limparFornecedorButton.Location = new Point(1028, 408);
            limparFornecedorButton.Name = "limparFornecedorButton";
            limparFornecedorButton.Size = new Size(111, 30);
            limparFornecedorButton.TabIndex = 15;
            limparFornecedorButton.Text = "Limpar";
            limparFornecedorButton.UseVisualStyleBackColor = true;
            limparFornecedorButton.Click += limparFornecedorButton_Click;
            // 
            // fornecedorComboBox
            // 
            fornecedorComboBox.FormattingEnabled = true;
            fornecedorComboBox.Location = new Point(52, 66);
            fornecedorComboBox.Name = "fornecedorComboBox";
            fornecedorComboBox.Size = new Size(182, 33);
            fornecedorComboBox.TabIndex = 17;
            fornecedorComboBox.SelectedIndexChanged += fornecedorComboBox_SelectedIndexChanged;
            // 
            // compraComboBox
            // 
            compraComboBox.FormattingEnabled = true;
            compraComboBox.Location = new Point(50, 351);
            compraComboBox.Name = "compraComboBox";
            compraComboBox.Size = new Size(152, 33);
            compraComboBox.TabIndex = 18;
            compraComboBox.SelectedIndexChanged += compraComboBox_SelectedIndexChanged;
            // 
            // precoTextBox
            // 
            precoTextBox.Location = new Point(52, 408);
            precoTextBox.Name = "precoTextBox";
            precoTextBox.Size = new Size(153, 31);
            precoTextBox.TabIndex = 19;
            // 
            // ComprasForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1508, 804);
            Controls.Add(precoTextBox);
            Controls.Add(compraComboBox);
            Controls.Add(fornecedorComboBox);
            Controls.Add(limparFornecedorButton);
            Controls.Add(excluirFornecedorButton);
            Controls.Add(editarFornecedorButton);
            Controls.Add(salvarFornecedorButton);
            Controls.Add(dataGridView1);
            Controls.Add(tipoMaterialComboBox);
            Controls.Add(emailFronecedorTextBox);
            Controls.Add(telefoneFornecedorTextBox);
            Controls.Add(cnpjFornecedorTextBox);
            Controls.Add(emailFornecedorLabel);
            Controls.Add(telefoneFornecedorLabel);
            Controls.Add(cnpjFornecedorLabel);
            Controls.Add(ruaFornecedorLabel);
            Name = "ComprasForm";
            Text = "Compras";
            Load += ComprasForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ruaFornecedorLabel;
        private Label cnpjFornecedorLabel;
        private Label telefoneFornecedorLabel;
        private Label emailFornecedorLabel;
        private TextBox cnpjFornecedorTextBox;
        private TextBox telefoneFornecedorTextBox;
        private TextBox emailFronecedorTextBox;
        private Label tipoMaterialComboBox;
        private DataGridView dataGridView1;
        private Button salvarFornecedorButton;
        private Button editarFornecedorButton;
        private Button excluirFornecedorButton;
        private Button limparFornecedorButton;
        private ComboBox fornecedorComboBox;
        private ComboBox compraComboBox;
        private TextBox precoTextBox;
    }
}