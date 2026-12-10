/*
 * Created by SharpDevelop.
 * User: CC1_PC29
 * Date: 08/12/2026
 * Time: 11:58 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO_FINAL
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class MenuPrincipal : Form
	{
		public MenuPrincipal()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			Form2 ventanaAgregar = new Form2();
			ventanaAgregar.ShowDialog();			
		}
		
		void BtnAcercaDeClick(object sender, EventArgs e)
		{
			 Form3 ventanaAcerca = new Form3();
    		ventanaAcerca.Show(); 
    		this.Hide();   			
		}
		
		void BtnRegresarClick(object sender, EventArgs e)
		{
			 MainForm login = new MainForm();
    		login.Show();                   
    		this.Close();
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Application.Exit();			
		}
	}
}
