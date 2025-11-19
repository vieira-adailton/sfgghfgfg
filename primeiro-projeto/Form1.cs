using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace primeiro_projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSenha_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtLogin.Text = "";
            txtSenha.Text = "";
            txtLogin.Focus(); //envia o cursor para o campo inicial
        }

        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            novoForm fn = new novoForm(); 
            fn.ShowDialog(); //limita o usuário a abrir janelas apenas quando fechar uma
        }
    }
}
