namespace CristalGlass
{
    partial class ServicosForm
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
            clienteLabel = new Label();
            telefoneLabel = new Label();
            ClienteTextBox = new TextBox();
            telefoneTextBox = new TextBox();
            materialLabel = new Label();
            materialComboBox = new ComboBox();
            larguraLabel = new Label();
            alturaLabel = new Label();
            larguraTextBox = new TextBox();
            alturaTextBox = new TextBox();
            ruaLabel = new Label();
            numeroLabel = new Label();
            bairroLabel = new Label();
            cidadeLabel = new Label();
            estadoLabel = new Label();
            ruaTextBox = new TextBox();
            numeroTextBox = new TextBox();
            bairroTextBox = new TextBox();
            cidadeTextBox = new TextBox();
            dataPedidoLabel = new Label();
            dataEntregaLabel = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            statusComboBox = new ComboBox();
            statusLabel = new Label();
            valorLabel = new Label();
            valorTextBox = new RichTextBox();
            salvarServicoButton = new Button();
            editarServicoButton = new Button();
            excluirServicoButton = new Button();
            limparServicoButton = new Button();
            servicosDataGridView = new DataGridView();
            estadoComboBox = new ComboBox();
            tipoMaterialLabel = new Label();
            tipoServicoComboBox = new ComboBox();
            tipoVidroComboBox = new ComboBox();
            tipoVidroLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)servicosDataGridView).BeginInit();
            SuspendLayout();
            // 
            // clienteLabel
            // 
            clienteLabel.AutoSize = true;
            clienteLabel.Location = new Point(42, 28);
            clienteLabel.Name = "clienteLabel";
            clienteLabel.Size = new Size(69, 25);
            clienteLabel.TabIndex = 0;
            clienteLabel.Text = "Cliente:";
            // 
            // telefoneLabel
            // 
            telefoneLabel.AutoSize = true;
            telefoneLabel.Location = new Point(39, 65);
            telefoneLabel.Name = "telefoneLabel";
            telefoneLabel.Size = new Size(81, 25);
            telefoneLabel.TabIndex = 1;
            telefoneLabel.Text = "Telefone:";
            // 
            // ClienteTextBox
            // 
            ClienteTextBox.Location = new Point(129, 26);
            ClienteTextBox.Name = "ClienteTextBox";
            ClienteTextBox.Size = new Size(196, 31);
            ClienteTextBox.TabIndex = 2;
            // 
            // telefoneTextBox
            // 
            telefoneTextBox.Location = new Point(126, 65);
            telefoneTextBox.Name = "telefoneTextBox";
            telefoneTextBox.Size = new Size(202, 31);
            telefoneTextBox.TabIndex = 3;
            // 
            // materialLabel
            // 
            materialLabel.AutoSize = true;
            materialLabel.Location = new Point(42, 102);
            materialLabel.Name = "materialLabel";
            materialLabel.Size = new Size(77, 25);
            materialLabel.TabIndex = 4;
            materialLabel.Text = "Produto";
            // 
            // materialComboBox
            // 
            materialComboBox.FormattingEnabled = true;
            materialComboBox.Items.AddRange(new object[] { "Vidro Temperado", "Vidro Laminado", "Vidro Comum", "Espelho", "Box", "Janela", "Porta", "Esquadria", "Alumínio", "PVC", "Guarda-Corpo", "Cobertura" });
            materialComboBox.Location = new Point(126, 102);
            materialComboBox.Name = "materialComboBox";
            materialComboBox.Size = new Size(191, 33);
            materialComboBox.TabIndex = 5;
            materialComboBox.SelectedIndexChanged += materialComboBox_SelectedIndexChanged;
            // 
            // larguraLabel
            // 
            larguraLabel.AutoSize = true;
            larguraLabel.Location = new Point(48, 227);
            larguraLabel.Name = "larguraLabel";
            larguraLabel.Size = new Size(71, 25);
            larguraLabel.TabIndex = 6;
            larguraLabel.Text = "Largura";
            // 
            // alturaLabel
            // 
            alturaLabel.AutoSize = true;
            alturaLabel.Location = new Point(205, 224);
            alturaLabel.Name = "alturaLabel";
            alturaLabel.Size = new Size(59, 25);
            alturaLabel.TabIndex = 7;
            alturaLabel.Text = "Altura";
            // 
            // larguraTextBox
            // 
            larguraTextBox.Location = new Point(122, 224);
            larguraTextBox.Name = "larguraTextBox";
            larguraTextBox.Size = new Size(77, 31);
            larguraTextBox.TabIndex = 8;
            larguraTextBox.TextChanged += larguraTextBox_TextChanged;
            // 
            // alturaTextBox
            // 
            alturaTextBox.Location = new Point(270, 224);
            alturaTextBox.Name = "alturaTextBox";
            alturaTextBox.Size = new Size(77, 31);
            alturaTextBox.TabIndex = 9;
            alturaTextBox.TextChanged += alturaTextBox_TextChanged;
            // 
            // ruaLabel
            // 
            ruaLabel.AutoSize = true;
            ruaLabel.Location = new Point(447, 29);
            ruaLabel.Name = "ruaLabel";
            ruaLabel.Size = new Size(42, 25);
            ruaLabel.TabIndex = 10;
            ruaLabel.Text = "Rua";
            // 
            // numeroLabel
            // 
            numeroLabel.AutoSize = true;
            numeroLabel.Location = new Point(447, 75);
            numeroLabel.Name = "numeroLabel";
            numeroLabel.Size = new Size(77, 25);
            numeroLabel.TabIndex = 11;
            numeroLabel.Text = "Numero";
            // 
            // bairroLabel
            // 
            bairroLabel.AutoSize = true;
            bairroLabel.Location = new Point(446, 123);
            bairroLabel.Name = "bairroLabel";
            bairroLabel.Size = new Size(58, 25);
            bairroLabel.TabIndex = 12;
            bairroLabel.Text = "Bairro";
            // 
            // cidadeLabel
            // 
            cidadeLabel.AutoSize = true;
            cidadeLabel.Location = new Point(445, 168);
            cidadeLabel.Name = "cidadeLabel";
            cidadeLabel.Size = new Size(67, 25);
            cidadeLabel.TabIndex = 13;
            cidadeLabel.Text = "Cidade";
            // 
            // estadoLabel
            // 
            estadoLabel.AutoSize = true;
            estadoLabel.Location = new Point(443, 205);
            estadoLabel.Name = "estadoLabel";
            estadoLabel.Size = new Size(66, 25);
            estadoLabel.TabIndex = 14;
            estadoLabel.Text = "Estado";
            // 
            // ruaTextBox
            // 
            ruaTextBox.Location = new Point(495, 29);
            ruaTextBox.Name = "ruaTextBox";
            ruaTextBox.Size = new Size(348, 31);
            ruaTextBox.TabIndex = 15;
            // 
            // numeroTextBox
            // 
            numeroTextBox.Location = new Point(530, 75);
            numeroTextBox.Name = "numeroTextBox";
            numeroTextBox.Size = new Size(85, 31);
            numeroTextBox.TabIndex = 16;
            // 
            // bairroTextBox
            // 
            bairroTextBox.Location = new Point(522, 127);
            bairroTextBox.Name = "bairroTextBox";
            bairroTextBox.Size = new Size(182, 31);
            bairroTextBox.TabIndex = 17;
            // 
            // cidadeTextBox
            // 
            cidadeTextBox.Location = new Point(520, 170);
            cidadeTextBox.Name = "cidadeTextBox";
            cidadeTextBox.Size = new Size(150, 31);
            cidadeTextBox.TabIndex = 18;
            // 
            // dataPedidoLabel
            // 
            dataPedidoLabel.AutoSize = true;
            dataPedidoLabel.Location = new Point(869, 26);
            dataPedidoLabel.Name = "dataPedidoLabel";
            dataPedidoLabel.Size = new Size(140, 25);
            dataPedidoLabel.TabIndex = 20;
            dataPedidoLabel.Text = "Data do Pedido:";
            // 
            // dataEntregaLabel
            // 
            dataEntregaLabel.AutoSize = true;
            dataEntregaLabel.Location = new Point(869, 123);
            dataEntregaLabel.Name = "dataEntregaLabel";
            dataEntregaLabel.Size = new Size(143, 25);
            dataEntregaLabel.TabIndex = 21;
            dataEntregaLabel.Text = "Data de Entrega:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(869, 70);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(400, 31);
            dateTimePicker1.TabIndex = 22;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(869, 162);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(400, 31);
            dateTimePicker2.TabIndex = 23;
            // 
            // statusComboBox
            // 
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Items.AddRange(new object[] { "Em Produção", "Aguardando Instalação", "Instalando", "Finalizado", "Entregue" });
            statusComboBox.Location = new Point(874, 241);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(322, 33);
            statusComboBox.TabIndex = 24;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(874, 213);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(60, 25);
            statusLabel.TabIndex = 25;
            statusLabel.Text = "Status";
            // 
            // valorLabel
            // 
            valorLabel.AutoSize = true;
            valorLabel.Location = new Point(52, 264);
            valorLabel.Name = "valorLabel";
            valorLabel.Size = new Size(56, 25);
            valorLabel.TabIndex = 26;
            valorLabel.Text = "Valor:";
            // 
            // valorTextBox
            // 
            valorTextBox.Location = new Point(122, 261);
            valorTextBox.Name = "valorTextBox";
            valorTextBox.Size = new Size(157, 45);
            valorTextBox.TabIndex = 27;
            valorTextBox.Text = "";
            // 
            // salvarServicoButton
            // 
            salvarServicoButton.Location = new Point(54, 317);
            salvarServicoButton.Name = "salvarServicoButton";
            salvarServicoButton.Size = new Size(112, 34);
            salvarServicoButton.TabIndex = 28;
            salvarServicoButton.Text = "Salvar";
            salvarServicoButton.UseVisualStyleBackColor = true;
            salvarServicoButton.Click += salvarServicoButton_Click;
            // 
            // editarServicoButton
            // 
            editarServicoButton.Location = new Point(172, 317);
            editarServicoButton.Name = "editarServicoButton";
            editarServicoButton.Size = new Size(112, 34);
            editarServicoButton.TabIndex = 29;
            editarServicoButton.Text = "Editar";
            editarServicoButton.UseVisualStyleBackColor = true;
            editarServicoButton.Click += editarServicoButton_Click;
            // 
            // excluirServicoButton
            // 
            excluirServicoButton.Location = new Point(290, 317);
            excluirServicoButton.Name = "excluirServicoButton";
            excluirServicoButton.Size = new Size(112, 34);
            excluirServicoButton.TabIndex = 30;
            excluirServicoButton.Text = "Excluir";
            excluirServicoButton.UseVisualStyleBackColor = true;
            excluirServicoButton.Click += excluirServicoButton_Click;
            // 
            // limparServicoButton
            // 
            limparServicoButton.Location = new Point(408, 317);
            limparServicoButton.Name = "limparServicoButton";
            limparServicoButton.Size = new Size(112, 34);
            limparServicoButton.TabIndex = 31;
            limparServicoButton.Text = "Limpar";
            limparServicoButton.UseVisualStyleBackColor = true;
            limparServicoButton.Click += limparServicoButton_Click;
            // 
            // servicosDataGridView
            // 
            servicosDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            servicosDataGridView.Location = new Point(39, 371);
            servicosDataGridView.Name = "servicosDataGridView";
            servicosDataGridView.RowHeadersWidth = 62;
            servicosDataGridView.Size = new Size(1278, 442);
            servicosDataGridView.TabIndex = 32;
            servicosDataGridView.CellClick += servicosDataGridView_CellClick;
            // 
            // estadoComboBox
            // 
            estadoComboBox.FormattingEnabled = true;
            estadoComboBox.Items.AddRange(new object[] { "MG", "RJ", "SP", "AC", "AM", "AP", "PA", "RO", "RR", "TO", "AL", "BA", "CE", "MA", "PB", "PE", "PI", "RN", "SE", "DF", "GO", "MT", "MS", "ES", "PR", "RS", "SC" });
            estadoComboBox.Location = new Point(519, 214);
            estadoComboBox.Name = "estadoComboBox";
            estadoComboBox.Size = new Size(65, 33);
            estadoComboBox.TabIndex = 33;
            // 
            // tipoMaterialLabel
            // 
            tipoMaterialLabel.AutoSize = true;
            tipoMaterialLabel.Location = new Point(45, 149);
            tipoMaterialLabel.Name = "tipoMaterialLabel";
            tipoMaterialLabel.Size = new Size(75, 25);
            tipoMaterialLabel.TabIndex = 34;
            tipoMaterialLabel.Text = "Material";
            // 
            // tipoServicoComboBox
            // 
            tipoServicoComboBox.AutoCompleteCustomSource.AddRange(new string[] { "Alumínio", "", "Madeira", "", "PVC", "F", "Ferro" });
            tipoServicoComboBox.FormattingEnabled = true;
            tipoServicoComboBox.Location = new Point(126, 141);
            tipoServicoComboBox.Name = "tipoServicoComboBox";
            tipoServicoComboBox.Size = new Size(184, 33);
            tipoServicoComboBox.TabIndex = 35;
            // 
            // tipoVidroComboBox
            // 
            tipoVidroComboBox.FormattingEnabled = true;
            tipoVidroComboBox.Location = new Point(126, 185);
            tipoVidroComboBox.Name = "tipoVidroComboBox";
            tipoVidroComboBox.Size = new Size(180, 33);
            tipoVidroComboBox.TabIndex = 36;
            // 
            // tipoVidroLabel
            // 
            tipoVidroLabel.AutoSize = true;
            tipoVidroLabel.Location = new Point(52, 193);
            tipoVidroLabel.Name = "tipoVidroLabel";
            tipoVidroLabel.Size = new Size(59, 25);
            tipoVidroLabel.TabIndex = 37;
            tipoVidroLabel.Text = "Vidro:";
            // 
            // ServicosForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1352, 844);
            Controls.Add(tipoVidroLabel);
            Controls.Add(tipoVidroComboBox);
            Controls.Add(tipoServicoComboBox);
            Controls.Add(tipoMaterialLabel);
            Controls.Add(estadoComboBox);
            Controls.Add(servicosDataGridView);
            Controls.Add(limparServicoButton);
            Controls.Add(excluirServicoButton);
            Controls.Add(editarServicoButton);
            Controls.Add(salvarServicoButton);
            Controls.Add(valorTextBox);
            Controls.Add(valorLabel);
            Controls.Add(statusLabel);
            Controls.Add(statusComboBox);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataEntregaLabel);
            Controls.Add(dataPedidoLabel);
            Controls.Add(cidadeTextBox);
            Controls.Add(bairroTextBox);
            Controls.Add(numeroTextBox);
            Controls.Add(ruaTextBox);
            Controls.Add(estadoLabel);
            Controls.Add(cidadeLabel);
            Controls.Add(bairroLabel);
            Controls.Add(numeroLabel);
            Controls.Add(ruaLabel);
            Controls.Add(alturaTextBox);
            Controls.Add(larguraTextBox);
            Controls.Add(alturaLabel);
            Controls.Add(larguraLabel);
            Controls.Add(materialComboBox);
            Controls.Add(materialLabel);
            Controls.Add(telefoneTextBox);
            Controls.Add(ClienteTextBox);
            Controls.Add(telefoneLabel);
            Controls.Add(clienteLabel);
            Name = "ServicosForm";
            Text = "Servicos";
            Load += ServicosForm_Load;
            ((System.ComponentModel.ISupportInitialize)servicosDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label clienteLabel;
        private Label telefoneLabel;
        private TextBox ClienteTextBox;
        private TextBox telefoneTextBox;
        private Label materialLabel;
        private ComboBox materialComboBox;
        private Label larguraLabel;
        private Label alturaLabel;
        private TextBox larguraTextBox;
        private TextBox alturaTextBox;
        private Label ruaLabel;
        private Label numeroLabel;
        private Label bairroLabel;
        private Label cidadeLabel;
        private Label estadoLabel;
        private TextBox ruaTextBox;
        private TextBox numeroTextBox;
        private TextBox bairroTextBox;
        private TextBox cidadeTextBox;
        private TextBox estadoTextBox;
        private Label dataPedidoLabel;
        private Label dataEntregaLabel;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private ComboBox statusComboBox;
        private Label statusLabel;
        private Label valorLabel;
        private RichTextBox valorTextBox;
        private Button salvarServicoButton;
        private Button editarServicoButton;
        private Button excluirServicoButton;
        private Button limparServicoButton;
        private DataGridView servicosDataGridView;
        private ComboBox estadoComboBox;
        private Label tipoMaterialLabel;
        private ComboBox tipoServicoComboBox;
        private ComboBox tipoVidroComboBox;
        private Label tipoVidroLabel;
    }
}