/*
 * Created by SharpDevelop.
 * User: CC1_PC29
 * Date: 08/12/2026
 * Time: 11:58 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace PROYECTO_FINAL
{
	partial class MenuPrincipal
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnAcercaDe = new System.Windows.Forms.Button();
			this.btnRegresar = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnAgregar
			// 
			this.btnAgregar.Location = new System.Drawing.Point(73, 100);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(179, 28);
			this.btnAgregar.TabIndex = 0;
			this.btnAgregar.Text = "Agregar Estudiantes";
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnAcercaDe
			// 
			this.btnAcercaDe.Location = new System.Drawing.Point(229, 171);
			this.btnAcercaDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnAcercaDe.Name = "btnAcercaDe";
			this.btnAcercaDe.Size = new System.Drawing.Size(100, 28);
			this.btnAcercaDe.TabIndex = 1;
			this.btnAcercaDe.Text = "AcercaDe";
			this.btnAcercaDe.UseVisualStyleBackColor = true;
			this.btnAcercaDe.Click += new System.EventHandler(this.BtnAcercaDeClick);
			// 
			// btnRegresar
			// 
			this.btnRegresar.Location = new System.Drawing.Point(13, 171);
			this.btnRegresar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnRegresar.Name = "btnRegresar";
			this.btnRegresar.Size = new System.Drawing.Size(100, 28);
			this.btnRegresar.TabIndex = 2;
			this.btnRegresar.Text = "Regresar";
			this.btnRegresar.UseVisualStyleBackColor = true;
			this.btnRegresar.Click += new System.EventHandler(this.BtnRegresarClick);
			// 
			// btnSalir
			// 
			this.btnSalir.Location = new System.Drawing.Point(121, 171);
			this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(100, 28);
			this.btnSalir.TabIndex = 3;
			this.btnSalir.Text = "Salir";
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.BtnSalirClick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Ravie", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(85, 9);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(180, 66);
			this.label1.TabIndex = 4;
			this.label1.Text = "Menu";
			// 
			// MenuPrincipal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(332, 240);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.btnRegresar);
			this.Controls.Add(this.btnAcercaDe);
			this.Controls.Add(this.btnAgregar);
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.Name = "MenuPrincipal";
			this.Text = "Form1";
			this.ResumeLayout(false);

		}
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnSalir;
		private System.Windows.Forms.Button btnRegresar;
		private System.Windows.Forms.Button btnAcercaDe;
		private System.Windows.Forms.Button btnAgregar;
	}
}
