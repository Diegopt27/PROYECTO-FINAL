/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC40
 * Fecha: 08/12/2026
 * Hora: 07:53 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO_FINAL
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Database PROYECTO FINAL.mdb;";
		
		public MainForm()
		{
			InitializeComponent();
		}
		
		void BtnEntrarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
			{
				MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (OleDbConnection con = new OleDbConnection(cadenaConexion))
				{
					con.Open();
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = ? AND [Contraseña] = ?";

					using (OleDbCommand cmd = new OleDbCommand(query, con))
					{
						cmd.Parameters.AddWithValue("@user", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@pass", txtClave.Text.Trim());

						int count = Convert.ToInt32(cmd.ExecuteScalar());

						if (count > 0)
						{
							MessageBox.Show("¡Acceso correcto! Bienvenido " + txtUsuario.Text.Trim(), "Inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Information);
							
							this.Hide();
							MenuPrincipal menu = new MenuPrincipal();
							menu.Show();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
							txtClave.Clear();
							txtUsuario.Focus();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error de conexión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}			
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Application.Exit();			
		}
	}
}
