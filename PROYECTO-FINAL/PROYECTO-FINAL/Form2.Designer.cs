/*
 * Created by SharpDevelop.
 * User: CC1_PC29
 * Date: 10/12/2026
 * Time: 11:57 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace PROYECTO_FINAL
{
	partial class Form2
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbAgregar = new System.Windows.Forms.ToolStripButton();
			this.tsbEliminar = new System.Windows.Forms.ToolStripButton();
			this.tsbEditar = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.dgvRegistro = new System.Windows.Forms.DataGridView();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtAlumnos = new System.Windows.Forms.TextBox();
			this.txtSemestre = new System.Windows.Forms.TextBox();
			this.cmbGrupo = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.txtContraseña = new System.Windows.Forms.TextBox();
			this.toolStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).BeginInit();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.tsbAgregar,
			this.tsbEliminar,
			this.tsbEditar,
			this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(513, 27);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbAgregar
			// 
			this.tsbAgregar.Image = ((System.Drawing.Image)(resources.GetObject("tsbAgregar.Image")));
			this.tsbAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAgregar.Name = "tsbAgregar";
			this.tsbAgregar.Size = new System.Drawing.Size(87, 24);
			this.tsbAgregar.Text = "Agregar";
			this.tsbAgregar.Click += new System.EventHandler(this.TsbAgregarClick);
			// 
			// tsbEliminar
			// 
			this.tsbEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsbEliminar.Image")));
			this.tsbEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbEliminar.Name = "tsbEliminar";
			this.tsbEliminar.Size = new System.Drawing.Size(87, 24);
			this.tsbEliminar.Text = "Eliminar";
			this.tsbEliminar.Click += new System.EventHandler(this.TsbEliminarClick);
			// 
			// tsbEditar
			// 
			this.tsbEditar.Image = ((System.Drawing.Image)(resources.GetObject("tsbEditar.Image")));
			this.tsbEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbEditar.Name = "tsbEditar";
			this.tsbEditar.Size = new System.Drawing.Size(72, 24);
			this.tsbEditar.Text = "Editar";
			this.tsbEditar.Click += new System.EventHandler(this.TsbEditarClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(62, 24);
			this.tsbSalir.Text = "Salir";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// dgvRegistro
			// 
			this.dgvRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRegistro.Location = new System.Drawing.Point(16, 190);
			this.dgvRegistro.Margin = new System.Windows.Forms.Padding(4);
			this.dgvRegistro.Name = "dgvRegistro";
			this.dgvRegistro.Size = new System.Drawing.Size(481, 222);
			this.dgvRegistro.TabIndex = 1;
			this.dgvRegistro.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRegistroCellContentClick);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(32, 52);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(133, 28);
			this.label1.TabIndex = 2;
			this.label1.Text = "Alumno";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(32, 95);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(133, 28);
			this.label2.TabIndex = 3;
			this.label2.Text = "Grupo";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(32, 139);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(133, 28);
			this.label3.TabIndex = 4;
			this.label3.Text = "Semestre";
			// 
			// txtAlumnos
			// 
			this.txtAlumnos.Location = new System.Drawing.Point(117, 48);
			this.txtAlumnos.Margin = new System.Windows.Forms.Padding(4);
			this.txtAlumnos.Name = "txtAlumnos";
			this.txtAlumnos.Size = new System.Drawing.Size(132, 22);
			this.txtAlumnos.TabIndex = 5;
			// 
			// txtSemestre
			// 
			this.txtSemestre.Location = new System.Drawing.Point(117, 139);
			this.txtSemestre.Margin = new System.Windows.Forms.Padding(4);
			this.txtSemestre.Name = "txtSemestre";
			this.txtSemestre.Size = new System.Drawing.Size(132, 22);
			this.txtSemestre.TabIndex = 6;
			// 
			// cmbGrupo
			// 
			this.cmbGrupo.FormattingEnabled = true;
			this.cmbGrupo.Items.AddRange(new object[] {
			"Programacion",
			"Alimentos",
			"CiberSeguridad",
			"Administracion",
			"Contabilidad",
			"Soporte",
			"Robotica",
			"Mecanica"});
			this.cmbGrupo.Location = new System.Drawing.Point(117, 95);
			this.cmbGrupo.Margin = new System.Windows.Forms.Padding(4);
			this.cmbGrupo.Name = "cmbGrupo";
			this.cmbGrupo.Size = new System.Drawing.Size(132, 24);
			this.cmbGrupo.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(256, 95);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(100, 23);
			this.label4.TabIndex = 8;
			this.label4.Text = "Contraseña :";
			// 
			// txtContraseña
			// 
			this.txtContraseña.Location = new System.Drawing.Point(358, 92);
			this.txtContraseña.Name = "txtContraseña";
			this.txtContraseña.Size = new System.Drawing.Size(126, 22);
			this.txtContraseña.TabIndex = 9;
			this.txtContraseña.UseSystemPasswordChar = true;
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(513, 432);
			this.Controls.Add(this.txtContraseña);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.cmbGrupo);
			this.Controls.Add(this.txtSemestre);
			this.Controls.Add(this.txtAlumnos);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dgvRegistro);
			this.Controls.Add(this.toolStrip1);
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form2";
			this.Text = "Form2";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		private System.Windows.Forms.ComboBox cmbGrupo;
		private System.Windows.Forms.TextBox txtSemestre;
		private System.Windows.Forms.TextBox txtAlumnos;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dgvRegistro;
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbEditar;
		private System.Windows.Forms.ToolStripButton tsbEliminar;
		private System.Windows.Forms.ToolStripButton tsbAgregar;
		private System.Windows.Forms.ToolStrip toolStrip1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtContraseña;
	}
}
