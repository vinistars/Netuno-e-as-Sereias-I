/*
 * Criado por SharpDevelop.
 * Usuário: aluno
 * Data: 03/06/2025
 * Hora: 18:47
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace netunoeSereias
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{	
			//Coleta de dadods
			double altura = double.Parse(textBox1.Text);
			double largura = double.Parse(textBox2.Text);
			double comprimento = double.Parse(textBox3.Text);
			
			//Cálculo
			double orcamento = ((altura * largura * comprimento) * 49.99) + 450;
			
			//Mostrar resultado ou saída de dados
			textBox4.Text = orcamento.ToString("C");
			
			
		}
	}
}
