namespace Procesamiento_de_archivos_XML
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
            splitContainer1 = new SplitContainer();
            treeViewXml = new TreeView();
            dataGridViewXml = new DataGridView();
            panelTop = new Panel();
            btnEliminarRegistro = new Button();
            btnGuardar = new Button();
            btnRenombrar = new Button();
            btnEliminarArchivo = new Button();
            btnEditar = new Button();
            btnNuevo = new Button();
            btnAbrir = new Button();
            lblRutaArchivo = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewXml).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 133);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeViewXml);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridViewXml);
            splitContainer1.Size = new Size(1143, 667);
            splitContainer1.SplitterDistance = 380;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // treeViewXml
            // 
            treeViewXml.Dock = DockStyle.Fill;
            treeViewXml.Location = new Point(0, 0);
            treeViewXml.Margin = new Padding(3, 4, 3, 4);
            treeViewXml.Name = "treeViewXml";
            treeViewXml.Size = new Size(380, 667);
            treeViewXml.TabIndex = 0;
            // 
            // dataGridViewXml
            // 
            dataGridViewXml.AllowUserToAddRows = false;
            dataGridViewXml.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewXml.Dock = DockStyle.Fill;
            dataGridViewXml.Location = new Point(0, 0);
            dataGridViewXml.Margin = new Padding(3, 4, 3, 4);
            dataGridViewXml.Name = "dataGridViewXml";
            dataGridViewXml.RowHeadersWidth = 51;
            dataGridViewXml.Size = new Size(758, 667);
            dataGridViewXml.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnEliminarRegistro);
            panelTop.Controls.Add(btnGuardar);
            panelTop.Controls.Add(btnRenombrar);
            panelTop.Controls.Add(btnEliminarArchivo);
            panelTop.Controls.Add(btnEditar);
            panelTop.Controls.Add(btnNuevo);
            panelTop.Controls.Add(btnAbrir);
            panelTop.Controls.Add(lblRutaArchivo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1143, 133);
            panelTop.TabIndex = 1;
            // 
            // btnEliminarRegistro
            // 
            btnEliminarRegistro.Enabled = false;
            btnEliminarRegistro.Location = new Point(734, 16);
            btnEliminarRegistro.Margin = new Padding(3, 4, 3, 4);
            btnEliminarRegistro.Name = "btnEliminarRegistro";
            btnEliminarRegistro.Size = new Size(200, 47);
            btnEliminarRegistro.TabIndex = 7;
            btnEliminarRegistro.Text = "Eliminar Registro";
            btnEliminarRegistro.UseVisualStyleBackColor = true;
            btnEliminarRegistro.Click += btnEliminarRegistro_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(613, 16);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(114, 47);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Enabled = false;
            btnRenombrar.Location = new Point(491, 16);
            btnRenombrar.Margin = new Padding(3, 4, 3, 4);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(114, 47);
            btnRenombrar.TabIndex = 4;
            btnRenombrar.Text = "Renombrar";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnEliminarArchivo
            // 
            btnEliminarArchivo.Cursor = Cursors.Hand;
            btnEliminarArchivo.Enabled = false;
            btnEliminarArchivo.ImageAlign = ContentAlignment.TopLeft;
            btnEliminarArchivo.Location = new Point(370, 16);
            btnEliminarArchivo.Margin = new Padding(3, 4, 3, 4);
            btnEliminarArchivo.Name = "btnEliminarArchivo";
            btnEliminarArchivo.Size = new Size(114, 47);
            btnEliminarArchivo.TabIndex = 3;
            btnEliminarArchivo.Text = "Eliminar Archivo";
            btnEliminarArchivo.UseVisualStyleBackColor = true;
            btnEliminarArchivo.Click += btnEliminarArchivo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Enabled = false;
            btnEditar.Location = new Point(249, 16);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(114, 47);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(128, 16);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(114, 47);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(7, 16);
            btnAbrir.Margin = new Padding(3, 4, 3, 4);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(114, 47);
            btnAbrir.TabIndex = 0;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // lblRutaArchivo
            // 
            lblRutaArchivo.AutoSize = true;
            lblRutaArchivo.Location = new Point(14, 80);
            lblRutaArchivo.Name = "lblRutaArchivo";
            lblRutaArchivo.Size = new Size(200, 20);
            lblRutaArchivo.TabIndex = 6;
            lblRutaArchivo.Text = "Ningún archivo seleccionado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 800);
            Controls.Add(splitContainer1);
            Controls.Add(panelTop);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Procesamiento de Archivos XML";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewXml).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView treeViewXml;
        private DataGridView dataGridViewXml;
        private Panel panelTop;
        private Button btnEliminarRegistro;
        private Button btnGuardar;
        private Button btnRenombrar;
        private Button btnEliminarArchivo;
        private Button btnEditar;
        private Button btnNuevo;
        private Button btnAbrir;
        private Label lblRutaArchivo;
    }
}
