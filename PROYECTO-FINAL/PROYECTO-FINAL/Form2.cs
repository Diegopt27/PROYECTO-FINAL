/*
 * Created by SharpDevelop.
 * User: CC1_PC29
 * Date: 10/12/2026
 * Time: 11:57 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO_FINAL
{
    public partial class Form2 : Form
    {
        private string cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Database PROYECTO FINAL.mdb";

        public Form2()
        {
            InitializeComponent();

            tsbAgregar.Click += TsbAgregarClick;
            tsbSalir.Click += TsbSalirClick;
            MostrarAlumnos();
        }

        void MostrarAlumnos()
        {
            try
            {
                using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
                {
                    conexion.Open();
                    string consulta = "SELECT * FROM Usuarios";
                    OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    dgvRegistro.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void TsbAgregarClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAlumnos.Text) || string.IsNullOrWhiteSpace(cmbGrupo.Text) || string.IsNullOrWhiteSpace(txtSemestre.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
                {
                    conexion.Open();

                    string consulta = "INSERT INTO Usuarios (Usuario, Grupo, Semestre, Contraseña) VALUES (?, ?, ?, ?)";

                    using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("?", txtAlumnos.Text);
                        comando.Parameters.AddWithValue("?", cmbGrupo.Text);
                        comando.Parameters.AddWithValue("?", txtSemestre.Text);
                        comando.Parameters.AddWithValue("?", txtContraseña.Text);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Alumno agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtAlumnos.Clear();
                cmbGrupo.SelectedIndex = -1;
                cmbGrupo.Text = "";
                txtSemestre.Clear();
                txtContraseña.Clear();
                txtAlumnos.Focus();

                MostrarAlumnos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void TsbSalirClick(object sender, EventArgs e)
        {
            this.Close();
        }
		
		void DgvRegistroCellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			 if (e.RowIndex >= 0) 
    	{
        DataGridViewRow fila = dgvRegistro.Rows[e.RowIndex];
        txtAlumnos.Text = fila.Cells[1].Value.ToString();
		txtContraseña.Text = fila.Cells[2].Value.ToString();
		cmbGrupo.Text = fila.Cells[3].Value.ToString();
		txtSemestre.Text = fila.Cells[4].Value.ToString();		
		}
		}
		void TsbEliminarClick(object sender, EventArgs e)
		{
    		if (dgvRegistro.CurrentRow == null)
    		{
        		MessageBox.Show("Selecciona un usuario de la tabla");
        		return;
    		}

    		if (MessageBox.Show("¿Seguro que quieres eliminarlo?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.No)
    		{
        		return;
    		}

    		int id = Convert.ToInt32(dgvRegistro.CurrentRow.Cells[0].Value);

    		try
    		{
        		using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
        		{
            		conexion.Open();
            		string consulta = "DELETE FROM Usuarios WHERE Id = ?";
            		using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
            		{
                		comando.Parameters.AddWithValue("?", id);
                		comando.ExecuteNonQuery();
            		}
        		}
        		MessageBox.Show("Usuario eliminado");
        		MostrarAlumnos();
    		}
    		catch (Exception ex)
    		{
        		MessageBox.Show("Error al eliminar: " + ex.Message);
    		}
		}
		void TsbEditarClick(object sender, EventArgs e)
		{
    		if (dgvRegistro.CurrentRow == null)
    		{
        		MessageBox.Show("Selecciona un usuario de la tabla");
        		return;
    		}

    		int id = Convert.ToInt32(dgvRegistro.CurrentRow.Cells[0].Value);

    		try
    		{
        		using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
        		{
            		conexion.Open();
            		string consulta = "UPDATE Usuarios SET Usuario = ?, Contraseña = ?, Grupo = ?, Semestre = ? WHERE Id = ?";
            		using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
            		{
                		comando.Parameters.AddWithValue("?", txtAlumnos.Text);
                		comando.Parameters.AddWithValue("?", txtContraseña.Text);
                		comando.Parameters.AddWithValue("?", cmbGrupo.Text);
                		comando.Parameters.AddWithValue("?", txtSemestre.Text);
                		comando.Parameters.AddWithValue("?", id);
                		comando.ExecuteNonQuery();
            		}
        		}
        		MessageBox.Show("Usuario editado");
        		MostrarAlumnos();
    		}
    		catch (Exception ex)
    		{
        		MessageBox.Show("Error al editar: " + ex.Message);
    		}
		}
    }
}