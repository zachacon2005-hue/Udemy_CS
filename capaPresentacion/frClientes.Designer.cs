namespace capaPresentacion
{
    partial class frClientes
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtId = new NumericUpDown();
            lnkFoto = new LinkLabel();
            picFoto = new PictureBox();
            ofdFoto = new OpenFileDialog();
            dtnNuevo = new Button();
            dtnEliminar = new Button();
            dtnGuardar = new Button();
            gridDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)txtId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.AutoSize = true;
            label1.Location = new Point(70, 57);
            label1.Name = "label1";
            label1.Size = new Size(17, 16);
            label1.TabIndex = 0;
            label1.Text = "Id";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 85);
            label2.Name = "label2";
            label2.Size = new Size(52, 16);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 124);
            label3.Name = "label3";
            label3.Size = new Size(52, 16);
            label3.TabIndex = 2;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 173);
            label4.Name = "label4";
            label4.Size = new Size(31, 16);
            label4.TabIndex = 3;
            label4.Text = "Foto";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(128, 85);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(128, 124);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(230, 23);
            txtApellido.TabIndex = 5;
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(128, 52);
            txtId.Name = "txtId";
            txtId.Size = new Size(230, 23);
            txtId.TabIndex = 6;
            // 
            // lnkFoto
            // 
            lnkFoto.AutoSize = true;
            lnkFoto.Location = new Point(70, 218);
            lnkFoto.Name = "lnkFoto";
            lnkFoto.Size = new Size(70, 16);
            lnkFoto.TabIndex = 7;
            lnkFoto.TabStop = true;
            lnkFoto.Text = "Seleccionar";
            lnkFoto.LinkClicked += lnkFoto_LinkClicked;
            // 
            // picFoto
            // 
            picFoto.BackColor = SystemColors.ControlDark;
            picFoto.Location = new Point(159, 173);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(199, 128);
            picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            picFoto.TabIndex = 8;
            picFoto.TabStop = false;
            // 
            // ofdFoto
            // 
            ofdFoto.FileName = "ofdFoto";
            // 
            // dtnNuevo
            // 
            dtnNuevo.Location = new Point(70, 338);
            dtnNuevo.Name = "dtnNuevo";
            dtnNuevo.Size = new Size(75, 34);
            dtnNuevo.TabIndex = 9;
            dtnNuevo.Text = "Nuevo";
            dtnNuevo.UseVisualStyleBackColor = true;
            dtnNuevo.Click += dtnNuevo_Click;
            // 
            // dtnEliminar
            // 
            dtnEliminar.Location = new Point(169, 338);
            dtnEliminar.Name = "dtnEliminar";
            dtnEliminar.Size = new Size(75, 34);
            dtnEliminar.TabIndex = 10;
            dtnEliminar.Text = "Eliminar";
            dtnEliminar.UseVisualStyleBackColor = true;
            dtnEliminar.Click += dtnEliminar_Click;
            // 
            // dtnGuardar
            // 
            dtnGuardar.Location = new Point(273, 338);
            dtnGuardar.Name = "dtnGuardar";
            dtnGuardar.Size = new Size(85, 34);
            dtnGuardar.TabIndex = 11;
            dtnGuardar.Text = "Guardar";
            dtnGuardar.UseVisualStyleBackColor = true;
            dtnGuardar.Click += dtnGuardar_Click;
            // 
            // gridDatos
            // 
            gridDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDatos.Location = new Point(413, 39);
            gridDatos.Name = "gridDatos";
            gridDatos.Size = new Size(567, 307);
            gridDatos.TabIndex = 12;
            gridDatos.CellContentClick += gridDatos_CellContentClick;
            gridDatos.CellContentDoubleClick += gridDatos_CellContentDoubleClick;
            // 
            // frClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 411);
            Controls.Add(gridDatos);
            Controls.Add(dtnGuardar);
            Controls.Add(dtnEliminar);
            Controls.Add(dtnNuevo);
            Controls.Add(picFoto);
            Controls.Add(lnkFoto);
            Controls.Add(txtId);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frClientes";
            Text = "sSSs";
            Load += frClientes_Load;
            ((System.ComponentModel.ISupportInitialize)txtId).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private NumericUpDown txtId;
        private LinkLabel lnkFoto;
        private PictureBox picFoto;
        private OpenFileDialog ofdFoto;
        private Button dtnNuevo;
        private Button dtnEliminar;
        private Button dtnGuardar;
        private DataGridView gridDatos;
    }
}
