/*
 * Created by SharpDevelop.
 * User: CC1_PC29
 * Date: 10/12/2026
 * Time: 01:26 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO_FINAL
{
	/// <summary>
	/// Description of Form3.
	/// </summary>
	public partial class Form3 : Form
	{
		public Form3()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Label7Click(object sender, EventArgs e)
		{
	
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Close();
		}
		
		void BtnRegresarClick(object sender, EventArgs e)
		{
			MenuPrincipal ventanaPrincipal = new MenuPrincipal();
    		ventanaPrincipal.Show();
    		this.Close();			
		}
	}
}
