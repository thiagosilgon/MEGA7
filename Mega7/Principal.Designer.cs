namespace Mega7
{
    partial class Principal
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
            btnCriar_Click = new Button();
            btnInserir_Click = new Button();
            btnListar_Click = new Button();
            dataGridView1 = new DataGridView();
            cbxGrupo = new ComboBox();
            btnBuscarGrupo = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnCriar_Click
            // 
            btnCriar_Click.Location = new Point(847, 37);
            btnCriar_Click.Name = "btnCriar_Click";
            btnCriar_Click.Size = new Size(162, 34);
            btnCriar_Click.TabIndex = 0;
            btnCriar_Click.Text = "btnCriar_Click";
            btnCriar_Click.UseVisualStyleBackColor = true;
            btnCriar_Click.Click += btnCriar_Click_Click;
            // 
            // btnInserir_Click
            // 
            btnInserir_Click.Location = new Point(1055, 37);
            btnInserir_Click.Name = "btnInserir_Click";
            btnInserir_Click.Size = new Size(162, 34);
            btnInserir_Click.TabIndex = 1;
            btnInserir_Click.Text = "btnInserir_Click";
            btnInserir_Click.UseVisualStyleBackColor = true;
            btnInserir_Click.Click += btnInserir_Click_Click;
            // 
            // btnListar_Click
            // 
            btnListar_Click.Location = new Point(1277, 37);
            btnListar_Click.Name = "btnListar_Click";
            btnListar_Click.Size = new Size(162, 34);
            btnListar_Click.TabIndex = 2;
            btnListar_Click.Text = "btnListar_Click";
            btnListar_Click.UseVisualStyleBackColor = true;
            btnListar_Click.Click += btnListar_Click_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(158, 133);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1401, 570);
            dataGridView1.TabIndex = 3;
            // 
            // cbxGrupo
            // 
            cbxGrupo.FormattingEnabled = true;
            cbxGrupo.Location = new Point(12, 39);
            cbxGrupo.Name = "cbxGrupo";
            cbxGrupo.Size = new Size(266, 33);
            cbxGrupo.TabIndex = 4;
            // 
            // btnBuscarGrupo
            // 
            btnBuscarGrupo.Location = new Point(284, 39);
            btnBuscarGrupo.Name = "btnBuscarGrupo";
            btnBuscarGrupo.Size = new Size(112, 34);
            btnBuscarGrupo.TabIndex = 5;
            btnBuscarGrupo.Text = "Buscar";
            btnBuscarGrupo.UseVisualStyleBackColor = true;
            btnBuscarGrupo.Click += btnBuscarGrupo_Click;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1571, 715);
            Controls.Add(btnBuscarGrupo);
            Controls.Add(cbxGrupo);
            Controls.Add(dataGridView1);
            Controls.Add(btnListar_Click);
            Controls.Add(btnInserir_Click);
            Controls.Add(btnCriar_Click);
            Name = "Principal";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCriar_Click;
        private Button btnInserir_Click;
        private Button btnListar_Click;
        private DataGridView dataGridView1;
        private ComboBox cbxGrupo;
        private Button btnBuscarGrupo;
    }
}
