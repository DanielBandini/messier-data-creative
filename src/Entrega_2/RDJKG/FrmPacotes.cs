using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RDJKG
{
    public partial class FrmPacotes : Form
    {
        public FrmPacotes()
        {
            InitializeComponent();
        }

        private void btnStanSel_Click(object sender, EventArgs e)
        {
            FrmJogos jogos = new FrmJogos();
            jogos.Show();

            this.Hide();
        }

        private void btnPremiumSel_Click(object sender, EventArgs e)
        {
            FrmJogos jogos = new FrmJogos();
            jogos.Show();

            this.Hide();
        }

        private void btnPremiumPSel_Click(object sender, EventArgs e)
        {
            FrmJogos jogos = new FrmJogos();
            jogos.Show();

            this.Hide();
        }

        private void btnUltimateSel_Click(object sender, EventArgs e)
        {
            FrmJogos jogos = new FrmJogos();
            jogos.Show();

            this.Hide();
        }

        private void FrmPacotes_Load(object sender, EventArgs e)
        {

        }     

        private void btnFechar_Click(object sender, EventArgs e)
        {
            // Fecha o formulário atual
            this.Close();
        }
    }
}
