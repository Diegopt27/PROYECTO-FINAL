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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnAcercaDe = new System.Windows.Forms.Button();
			this.btnRegresar = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnAgregar
			// 
			this.btnAgregar.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregar.Image")));
			this.btnAgregar.Location = new System.Drawing.Point(55, 64);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(134, 39);
			this.btnAgregar.TabIndex = 0;
			this.btnAgregar.Text = "Agregar Estudiantes";
			this.btnAgregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnAcercaDe
			// 
			this.btnAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("btnAcercaDe.Image")));
			this.btnAcercaDe.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnAcercaDe.Location = new System.Drawing.Point(172, 123);
			this.btnAcercaDe.Name = "btnAcercaDe";
			this.btnAcercaDe.Size = new System.Drawing.Size(65, 54);
			this.btnAcercaDe.TabIndex = 1;
			this.btnAcercaDe.Text = "AcercaDe";
			this.btnAcercaDe.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
			this.btnAcercaDe.UseVisualStyleBackColor = true;
			this.btnAcercaDe.Click += new System.EventHandler(this.BtnAcercaDeClick);
			// 
			// btnRegresar
			// 
			this.btnRegresar.Image = ((System.Drawing.Image)(resources.GetObject("btnRegresar.Image")));
			this.btnRegresar.Location = new System.Drawing.Point(10, 123);
			this.btnRegresar.Name = "btnRegresar";
			this.btnRegresar.Size = new System.Drawing.Size(75, 54);
			this.btnRegresar.TabIndex = 2;
			this.btnRegresar.Text = "Regresar";
			this.btnRegresar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
			this.btnRegresar.UseVisualStyleBackColor = true;
			this.btnRegresar.Click += new System.EventHandler(this.BtnRegresarClick);
			// 
			// btnSalir
			// 
			this.btnSalir.Image = ((System.Drawing.Image)(resources.GetObject("btnSalir.Image")));
			this.btnSalir.Location = new System.Drawing.Point(91, 123);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(75, 54);
			this.btnSalir.TabIndex = 3;
			this.btnSalir.Text = "Salir";
			this.btnSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.BtnSalirClick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Ravie", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(64, 7);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(135, 54);
			this.label1.TabIndex = 4;
			this.label1.Text = "Menu";
			// 
			// MenuPrincipal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.ClientSize = new System.Drawing.Size(249, 195);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.btnRegresar);
			this.Controls.Add(this.btnAcercaDe);
			this.Controls.Add(this.btnAgregar);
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
