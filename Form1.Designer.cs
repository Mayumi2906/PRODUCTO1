namespace PRODUCTO1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnRegistrar_Click = new System.Windows.Forms.Button();
            this.btnBuscar_Click = new System.Windows.Forms.Button();
            this.btnEliminar_Click = new System.Windows.Forms.Button();
            this.btnPromedio_Click = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtCalificacion = new System.Windows.Forms.TextBox();
            this.lstEstudiantes = new System.Windows.Forms.ListBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.txtIndiceElimar = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnRegistrar_Click
            // 
            this.btnRegistrar_Click.Location = new System.Drawing.Point(249, 44);
            this.btnRegistrar_Click.Name = "btnRegistrar_Click";
            this.btnRegistrar_Click.Size = new System.Drawing.Size(94, 48);
            this.btnRegistrar_Click.TabIndex = 0;
            this.btnRegistrar_Click.Text = "REGISTRAR";
            this.btnRegistrar_Click.UseVisualStyleBackColor = true;
            this.btnRegistrar_Click.Click += new System.EventHandler(this.btnRegistrar_Click_Click);
            // 
            // btnBuscar_Click
            // 
            this.btnBuscar_Click.Location = new System.Drawing.Point(361, 22);
            this.btnBuscar_Click.Name = "btnBuscar_Click";
            this.btnBuscar_Click.Size = new System.Drawing.Size(84, 23);
            this.btnBuscar_Click.TabIndex = 1;
            this.btnBuscar_Click.Text = "BUSCAR";
            this.btnBuscar_Click.UseVisualStyleBackColor = true;
            this.btnBuscar_Click.Click += new System.EventHandler(this.btnBuscar_Click_Click);
            // 
            // btnEliminar_Click
            // 
            this.btnEliminar_Click.Location = new System.Drawing.Point(361, 150);
            this.btnEliminar_Click.Name = "btnEliminar_Click";
            this.btnEliminar_Click.Size = new System.Drawing.Size(84, 23);
            this.btnEliminar_Click.TabIndex = 2;
            this.btnEliminar_Click.Text = "ELIMINAR";
            this.btnEliminar_Click.UseVisualStyleBackColor = true;
            this.btnEliminar_Click.Click += new System.EventHandler(this.btnEliminar_Click_Click);
            // 
            // btnPromedio_Click
            // 
            this.btnPromedio_Click.Location = new System.Drawing.Point(361, 57);
            this.btnPromedio_Click.Name = "btnPromedio_Click";
            this.btnPromedio_Click.Size = new System.Drawing.Size(84, 23);
            this.btnPromedio_Click.TabIndex = 3;
            this.btnPromedio_Click.Text = "PROMEDIO";
            this.btnPromedio_Click.UseVisualStyleBackColor = true;
            this.btnPromedio_Click.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "id:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "nombre:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "edad:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 102);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "calificacion:";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(111, 12);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 8;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(111, 41);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 9;
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(111, 69);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(100, 20);
            this.txtEdad.TabIndex = 10;
            // 
            // txtCalificacion
            // 
            this.txtCalificacion.Location = new System.Drawing.Point(111, 95);
            this.txtCalificacion.Name = "txtCalificacion";
            this.txtCalificacion.Size = new System.Drawing.Size(100, 20);
            this.txtCalificacion.TabIndex = 11;
            // 
            // lstEstudiantes
            // 
            this.lstEstudiantes.FormattingEnabled = true;
            this.lstEstudiantes.Location = new System.Drawing.Point(474, 12);
            this.lstEstudiantes.Name = "lstEstudiantes";
            this.lstEstudiantes.Size = new System.Drawing.Size(290, 95);
            this.lstEstudiantes.TabIndex = 12;
            // 
            // lblMensaje
            // 
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.Location = new System.Drawing.Point(471, 131);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(49, 13);
            this.lblMensaje.TabIndex = 13;
            this.lblMensaje.Text = "mensaje:";
            // 
            // txtIndiceElimar
            // 
            this.txtIndiceElimar.Location = new System.Drawing.Point(361, 124);
            this.txtIndiceElimar.Name = "txtIndiceElimar";
            this.txtIndiceElimar.Size = new System.Drawing.Size(84, 20);
            this.txtIndiceElimar.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(206, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "indice a eliminar ó id a buscar:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtIndiceElimar);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lstEstudiantes);
            this.Controls.Add(this.txtCalificacion);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPromedio_Click);
            this.Controls.Add(this.btnEliminar_Click);
            this.Controls.Add(this.btnBuscar_Click);
            this.Controls.Add(this.btnRegistrar_Click);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRegistrar_Click;
        private System.Windows.Forms.Button btnBuscar_Click;
        private System.Windows.Forms.Button btnEliminar_Click;
        private System.Windows.Forms.Button btnPromedio_Click;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtCalificacion;
        private System.Windows.Forms.ListBox lstEstudiantes;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.TextBox txtIndiceElimar;
        private System.Windows.Forms.Label label5;
    }
}

