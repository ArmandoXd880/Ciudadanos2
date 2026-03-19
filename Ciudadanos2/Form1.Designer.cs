namespace Ciudadanos2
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
            txtEdad = new TextBox();
            txtId = new TextBox();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBuscarId = new TextBox();
            btnBuscarSecuencial = new Button();
            btnBuscarIndexado = new Button();
            lblResultado = new Label();
            label7 = new Label();
            btnMigrar = new Button();
            btnCargarSQL = new Button();
            label6 = new Label();
            dgvDatosSQL = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDatosSQL).BeginInit();
            SuspendLayout();
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(130, 205);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(100, 23);
            txtEdad.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(130, 88);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(130, 147);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(109, 256);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(121, 23);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar Ciudadano";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label1.Location = new Point(52, 91);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 4;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label2.Location = new Point(52, 150);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 5;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label3.Location = new Point(52, 213);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 6;
            label3.Text = "Edad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(52, 19);
            label4.Name = "label4";
            label4.Size = new Size(207, 40);
            label4.TabIndex = 7;
            label4.Text = "Guardar Datos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(411, 19);
            label5.Name = "label5";
            label5.Size = new Size(265, 40);
            label5.TabIndex = 8;
            label5.Text = "Buscar y Comparar";
            // 
            // txtBuscarId
            // 
            txtBuscarId.Location = new Point(496, 104);
            txtBuscarId.Name = "txtBuscarId";
            txtBuscarId.Size = new Size(100, 23);
            txtBuscarId.TabIndex = 9;
            // 
            // btnBuscarSecuencial
            // 
            btnBuscarSecuencial.Location = new Point(398, 163);
            btnBuscarSecuencial.Name = "btnBuscarSecuencial";
            btnBuscarSecuencial.Size = new Size(133, 23);
            btnBuscarSecuencial.TabIndex = 10;
            btnBuscarSecuencial.Text = "Búsqueda Secuencial";
            btnBuscarSecuencial.UseVisualStyleBackColor = true;
            btnBuscarSecuencial.Click += btnBuscarSecuencial_Click;
            // 
            // btnBuscarIndexado
            // 
            btnBuscarIndexado.Location = new Point(558, 163);
            btnBuscarIndexado.Name = "btnBuscarIndexado";
            btnBuscarIndexado.Size = new Size(133, 23);
            btnBuscarIndexado.TabIndex = 11;
            btnBuscarIndexado.Text = "Búsqueda Indexada";
            btnBuscarIndexado.UseVisualStyleBackColor = true;
            btnBuscarIndexado.Click += btnBuscarIndexado_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(518, 217);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(38, 15);
            lblResultado.TabIndex = 12;
            lblResultado.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label7.Location = new Point(417, 104);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 13;
            label7.Text = "Buscar ID";
            // 
            // btnMigrar
            // 
            btnMigrar.Location = new Point(85, 402);
            btnMigrar.Name = "btnMigrar";
            btnMigrar.Size = new Size(129, 23);
            btnMigrar.TabIndex = 14;
            btnMigrar.Text = "Migrar a SQL Server";
            btnMigrar.UseVisualStyleBackColor = true;
            btnMigrar.Click += btnMigrar_Click;
            // 
            // btnCargarSQL
            // 
            btnCargarSQL.Location = new Point(85, 465);
            btnCargarSQL.Name = "btnCargarSQL";
            btnCargarSQL.Size = new Size(131, 23);
            btnCargarSQL.TabIndex = 15;
            btnCargarSQL.Text = "Ver Datos desde SQL";
            btnCargarSQL.UseVisualStyleBackColor = true;
            btnCargarSQL.Click += btnCargarSQL_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(85, 338);
            label6.Name = "label6";
            label6.Size = new Size(145, 40);
            label6.TabIndex = 16;
            label6.Text = "Ver Datos";
            // 
            // dgvDatosSQL
            // 
            dgvDatosSQL.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatosSQL.Location = new Point(289, 338);
            dgvDatosSQL.Name = "dgvDatosSQL";
            dgvDatosSQL.Size = new Size(808, 457);
            dgvDatosSQL.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1187, 807);
            Controls.Add(dgvDatosSQL);
            Controls.Add(label6);
            Controls.Add(btnCargarSQL);
            Controls.Add(btnMigrar);
            Controls.Add(label7);
            Controls.Add(lblResultado);
            Controls.Add(btnBuscarIndexado);
            Controls.Add(btnBuscarSecuencial);
            Controls.Add(txtBuscarId);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(txtId);
            Controls.Add(txtEdad);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatosSQL).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEdad;
        private TextBox txtId;
        private TextBox txtNombre;
        private Button btnGuardar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBuscarId;
        private Button btnBuscarSecuencial;
        private Button btnBuscarIndexado;
        private Label lblResultado;
        private Label label7;
        private Button btnMigrar;
        private Button btnCargarSQL;
        private Label label6;
        private DataGridView dgvDatosSQL;
    }
}
