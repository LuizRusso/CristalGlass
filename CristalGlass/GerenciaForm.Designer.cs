namespace CristalGlass
{
    partial class GerenciaForm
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
            totalProdutosLabel = new Label();
            totalEstoqueLabel = new Label();
            totalServicosLabel = new Label();
            valorServicosLabel = new Label();
            totalComprasLabel = new Label();
            valorComprasLabel = new Label();
            relatorioRichTextBox = new RichTextBox();
            gerarRelatorioButton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // totalProdutosLabel
            // 
            totalProdutosLabel.AutoSize = true;
            totalProdutosLabel.Location = new Point(26, 44);
            totalProdutosLabel.Name = "totalProdutosLabel";
            totalProdutosLabel.Size = new Size(152, 25);
            totalProdutosLabel.TabIndex = 0;
            totalProdutosLabel.Text = "Total de Produtos";
            // 
            // totalEstoqueLabel
            // 
            totalEstoqueLabel.AutoSize = true;
            totalEstoqueLabel.Location = new Point(27, 98);
            totalEstoqueLabel.Name = "totalEstoqueLabel";
            totalEstoqueLabel.Size = new Size(152, 25);
            totalEstoqueLabel.TabIndex = 1;
            totalEstoqueLabel.Text = "Total em Estoque:";
            // 
            // totalServicosLabel
            // 
            totalServicosLabel.AutoSize = true;
            totalServicosLabel.Location = new Point(27, 146);
            totalServicosLabel.Name = "totalServicosLabel";
            totalServicosLabel.Size = new Size(144, 25);
            totalServicosLabel.TabIndex = 2;
            totalServicosLabel.Text = "Total de Servicos";
            // 
            // valorServicosLabel
            // 
            valorServicosLabel.AutoSize = true;
            valorServicosLabel.Location = new Point(27, 197);
            valorServicosLabel.Name = "valorServicosLabel";
            valorServicosLabel.Size = new Size(157, 25);
            valorServicosLabel.TabIndex = 3;
            valorServicosLabel.Text = "Valor dos Serviços";
            // 
            // totalComprasLabel
            // 
            totalComprasLabel.AutoSize = true;
            totalComprasLabel.Location = new Point(27, 247);
            totalComprasLabel.Name = "totalComprasLabel";
            totalComprasLabel.Size = new Size(151, 25);
            totalComprasLabel.TabIndex = 4;
            totalComprasLabel.Text = "Compras no total";
            // 
            // valorComprasLabel
            // 
            valorComprasLabel.AutoSize = true;
            valorComprasLabel.Location = new Point(27, 298);
            valorComprasLabel.Name = "valorComprasLabel";
            valorComprasLabel.Size = new Size(161, 25);
            valorComprasLabel.TabIndex = 5;
            valorComprasLabel.Text = "valor das Compras";
            // 
            // relatorioRichTextBox
            // 
            relatorioRichTextBox.Location = new Point(215, 19);
            relatorioRichTextBox.Name = "relatorioRichTextBox";
            relatorioRichTextBox.Size = new Size(542, 408);
            relatorioRichTextBox.TabIndex = 6;
            relatorioRichTextBox.Text = "";
            // 
            // gerarRelatorioButton
            // 
            gerarRelatorioButton.Location = new Point(40, 326);
            gerarRelatorioButton.Name = "gerarRelatorioButton";
            gerarRelatorioButton.Size = new Size(120, 32);
            gerarRelatorioButton.TabIndex = 7;
            gerarRelatorioButton.Text = "Confirmar";
            gerarRelatorioButton.UseVisualStyleBackColor = true;
            gerarRelatorioButton.Click += gerarRelatorioButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 9);
            label1.Name = "label1";
            label1.Size = new Size(166, 25);
            label1.TabIndex = 8;
            label1.Text = "Total dos Produtos:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 73);
            label2.Name = "label2";
            label2.Size = new Size(152, 25);
            label2.TabIndex = 9;
            label2.Text = "Valor do Estoque:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 123);
            label3.Name = "label3";
            label3.Size = new Size(148, 25);
            label3.TabIndex = 10;
            label3.Text = "Total de Serviços:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 171);
            label4.Name = "label4";
            label4.Size = new Size(116, 25);
            label4.TabIndex = 11;
            label4.Text = "Faturamento:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 222);
            label5.Name = "label5";
            label5.Size = new Size(155, 25);
            label5.TabIndex = 12;
            label5.Text = "Total de Compras:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 273);
            label6.Name = "label6";
            label6.Size = new Size(62, 25);
            label6.TabIndex = 13;
            label6.Text = "Custo:";
            // 
            // GerenciaForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(gerarRelatorioButton);
            Controls.Add(relatorioRichTextBox);
            Controls.Add(valorComprasLabel);
            Controls.Add(totalComprasLabel);
            Controls.Add(valorServicosLabel);
            Controls.Add(totalServicosLabel);
            Controls.Add(totalEstoqueLabel);
            Controls.Add(totalProdutosLabel);
            Name = "GerenciaForm";
            Text = "GerenciaForm";
            Load += GerenciaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label totalProdutosLabel;
        private Label totalEstoqueLabel;
        private Label totalServicosLabel;
        private Label valorServicosLabel;
        private Label totalComprasLabel;
        private Label valorComprasLabel;
        private RichTextBox relatorioRichTextBox;
        private Button gerarRelatorioButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}