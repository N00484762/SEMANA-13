namespace Ejercicio1_PlanillaTurnos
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTurnoMayor = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txbM1 = new System.Windows.Forms.TextBox();
            this.txbM2 = new System.Windows.Forms.TextBox();
            this.txbM3 = new System.Windows.Forms.TextBox();
            this.txbT1 = new System.Windows.Forms.TextBox();
            this.txbT2 = new System.Windows.Forms.TextBox();
            this.txbN1 = new System.Windows.Forms.TextBox();
            this.txbN2 = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnDatosPrueba = new System.Windows.Forms.Button();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ejercicio1_PlanillaTurnos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "El Ejercicio debe hallar....";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txbM3);
            this.groupBox1.Controls.Add(this.txbM2);
            this.groupBox1.Controls.Add(this.txbM1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 76);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(255, 195);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Turno Mañana";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txbT2);
            this.groupBox2.Controls.Add(this.txbT1);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(273, 76);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(247, 195);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Turno Tarde";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txbN2);
            this.groupBox3.Controls.Add(this.txbN1);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(526, 76);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(250, 195);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Turno Noche";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Sueldo 1: S/.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Sueldo 2: S/.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Sueldo 3: S/.";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "Sueldo 1: S/.";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Sueldo 2: S/.";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "Sueldo 1: S/.";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 86);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 16);
            this.label9.TabIndex = 1;
            this.label9.Text = "Sueldo 2: S/.";
            // 
            // lblTurnoMayor
            // 
            this.lblTurnoMayor.AutoSize = true;
            this.lblTurnoMayor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurnoMayor.Location = new System.Drawing.Point(533, 286);
            this.lblTurnoMayor.Name = "lblTurnoMayor";
            this.lblTurnoMayor.Size = new System.Drawing.Size(195, 18);
            this.lblTurnoMayor.TabIndex = 2;
            this.lblTurnoMayor.Text = "Turno con mayor gasto:-";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(12, 334);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(86, 16);
            this.label10.TabIndex = 4;
            this.label10.Text = "Resultados";
            // 
            // txbM1
            // 
            this.txbM1.Location = new System.Drawing.Point(119, 43);
            this.txbM1.Name = "txbM1";
            this.txbM1.Size = new System.Drawing.Size(130, 22);
            this.txbM1.TabIndex = 3;
            // 
            // txbM2
            // 
            this.txbM2.Location = new System.Drawing.Point(119, 86);
            this.txbM2.Name = "txbM2";
            this.txbM2.Size = new System.Drawing.Size(130, 22);
            this.txbM2.TabIndex = 4;
            // 
            // txbM3
            // 
            this.txbM3.Location = new System.Drawing.Point(119, 132);
            this.txbM3.Name = "txbM3";
            this.txbM3.Size = new System.Drawing.Size(130, 22);
            this.txbM3.TabIndex = 5;
            // 
            // txbT1
            // 
            this.txbT1.Location = new System.Drawing.Point(122, 41);
            this.txbT1.Name = "txbT1";
            this.txbT1.Size = new System.Drawing.Size(119, 22);
            this.txbT1.TabIndex = 6;
            // 
            // txbT2
            // 
            this.txbT2.Location = new System.Drawing.Point(122, 83);
            this.txbT2.Name = "txbT2";
            this.txbT2.Size = new System.Drawing.Size(119, 22);
            this.txbT2.TabIndex = 7;
            // 
            // txbN1
            // 
            this.txbN1.Location = new System.Drawing.Point(117, 41);
            this.txbN1.Name = "txbN1";
            this.txbN1.Size = new System.Drawing.Size(112, 22);
            this.txbN1.TabIndex = 8;
            // 
            // txbN2
            // 
            this.txbN2.Location = new System.Drawing.Point(117, 83);
            this.txbN2.Name = "txbN2";
            this.txbN2.Size = new System.Drawing.Size(112, 22);
            this.txbN2.TabIndex = 9;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.SandyBrown;
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(26, 286);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(152, 34);
            this.btnCalcular.TabIndex = 5;
            this.btnCalcular.Text = "Calcular y Ordenar";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.SandyBrown;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(201, 286);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(120, 34);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnDatosPrueba
            // 
            this.btnDatosPrueba.BackColor = System.Drawing.Color.SandyBrown;
            this.btnDatosPrueba.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatosPrueba.Location = new System.Drawing.Point(357, 286);
            this.btnDatosPrueba.Name = "btnDatosPrueba";
            this.btnDatosPrueba.Size = new System.Drawing.Size(132, 34);
            this.btnDatosPrueba.TabIndex = 7;
            this.btnDatosPrueba.Text = "Datos de prueba";
            this.btnDatosPrueba.UseVisualStyleBackColor = false;
            this.btnDatosPrueba.Click += new System.EventHandler(this.btnDatosPrueba_Click);
            // 
            // lstResultados
            // 
            this.lstResultados.FormattingEnabled = true;
            this.lstResultados.Location = new System.Drawing.Point(13, 354);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(700, 134);
            this.lstResultados.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.lstResultados);
            this.Controls.Add(this.btnDatosPrueba);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblTurnoMayor);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Ejercicio1_PlanillaTurnos";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTurnoMayor;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txbM3;
        private System.Windows.Forms.TextBox txbM2;
        private System.Windows.Forms.TextBox txbM1;
        private System.Windows.Forms.TextBox txbT2;
        private System.Windows.Forms.TextBox txbT1;
        private System.Windows.Forms.TextBox txbN2;
        private System.Windows.Forms.TextBox txbN1;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnDatosPrueba;
        private System.Windows.Forms.ListBox lstResultados;
    }
}

