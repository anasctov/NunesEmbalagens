namespace FormPrincipal
{
    partial class UserControl1
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            labelNome = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNome = new TextBox();
            txtEndereco = new TextBox();
            txtContato = new TextBox();
            cmbProduto = new ComboBox();
            cmbStatus = new ComboBox();
            dateTime = new DateTimePicker();
            nudQtde = new NumericUpDown();
            btnAdicionar = new Button();
            btnExcluir = new Button();
            btnAtualizar = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudQtde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelNome
            // 
            labelNome.AutoSize = true;
            labelNome.Location = new Point(147, 52);
            labelNome.Name = "labelNome";
            labelNome.Size = new Size(43, 15);
            labelNome.TabIndex = 0;
            labelNome.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(147, 84);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 1;
            label2.Text = "Endereço:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(497, 52);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Contato:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(147, 183);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 4;
            label4.Text = "Quantidade:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(147, 151);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 3;
            label5.Text = "Produto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(497, 183);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 6;
            label6.Text = "Status:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(497, 151);
            label7.Name = "label7";
            label7.Size = new Size(93, 15);
            label7.TabIndex = 5;
            label7.Text = "Data de Entrega:";
            // 
            // txtNome
            // 
            txtNome.BackColor = SystemColors.Window;
            txtNome.Location = new Point(196, 49);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(266, 23);
            txtNome.TabIndex = 7;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // txtEndereco
            // 
            txtEndereco.Location = new Point(212, 78);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(250, 23);
            txtEndereco.TabIndex = 8;
            // 
            // txtContato
            // 
            txtContato.BackColor = SystemColors.Window;
            txtContato.Location = new Point(556, 49);
            txtContato.Name = "txtContato";
            txtContato.Size = new Size(234, 23);
            txtContato.TabIndex = 9;
            // 
            // cmbProduto
            // 
            cmbProduto.FormattingEnabled = true;
            cmbProduto.Location = new Point(206, 143);
            cmbProduto.Name = "cmbProduto";
            cmbProduto.Size = new Size(256, 23);
            cmbProduto.TabIndex = 10;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(545, 180);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(245, 23);
            cmbStatus.TabIndex = 11;
            // 
            // dateTime
            // 
            dateTime.CustomFormat = "dd/MM/yyyy";
            dateTime.Format = DateTimePickerFormat.Custom;
            dateTime.Location = new Point(596, 148);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(98, 23);
            dateTime.TabIndex = 12;
            // 
            // nudQtde
            // 
            nudQtde.Location = new Point(225, 177);
            nudQtde.Name = "nudQtde";
            nudQtde.Size = new Size(57, 23);
            nudQtde.TabIndex = 13;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(303, 237);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(159, 23);
            btnAdicionar.TabIndex = 14;
            btnAdicionar.Text = "Adicionar Pedido";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(497, 237);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(159, 23);
            btnExcluir.TabIndex = 15;
            btnExcluir.Text = "Excluir Pedido";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(413, 490);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(159, 23);
            btnAtualizar.TabIndex = 16;
            btnAtualizar.Text = "Atualizar Pedido";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 266);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(874, 218);
            dataGridView1.TabIndex = 17;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuBar;
            Controls.Add(dataGridView1);
            Controls.Add(btnAtualizar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAdicionar);
            Controls.Add(nudQtde);
            Controls.Add(dateTime);
            Controls.Add(cmbStatus);
            Controls.Add(cmbProduto);
            Controls.Add(txtContato);
            Controls.Add(txtEndereco);
            Controls.Add(txtNome);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(labelNome);
            Name = "UserControl1";
            Size = new Size(968, 551);
            Load += UserControl1_Load;
            ((System.ComponentModel.ISupportInitialize)nudQtde).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNome;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNome;
        private TextBox txtEndereco;
        private TextBox txtContato;
        private ComboBox cmbProduto;
        private ComboBox cmbStatus;
        private DateTimePicker dateTime;
        private NumericUpDown nudQtde;
        private Button btnAdicionar;
        private Button btnExcluir;
        private Button btnAtualizar;
        private DataGridView dataGridView1;
    }
}
