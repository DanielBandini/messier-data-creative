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
    public partial class FrmJogos : Form
    {
        public FrmJogos()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            pnSlidebar.Visible = !pnSlidebar.Visible;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            FrmLogin tela = new FrmLogin();
            tela.Show();

            this.Hide();
        }

        private void btnRelatório_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Tela de relatórios em desenvolvimento.",
                "RDJKG",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnUsuários_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Tela de usuários em desenvolvimento.",
                "RDJKG",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
        "Deseja realmente sair?",
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnJogar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnjogar8_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar7_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar6_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar5_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar2_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar3_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnJogar4_click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Jogos em Desenvolvimento",
        "Aviso",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void btnFundamental1_Click(object sender, EventArgs e)
        {
            panelMatematica.Visible = true;
            panelMundoLetras.Visible = true;

            panelQuizHistorico.Visible = false;
            panelLaboratorioQuimico.Visible = false;
            panelCodeCombat.Visible = false;
            panelMinecraft.Visible = false;
            panelFisicaInterativa.Visible = false;
            panelGeometria3D.Visible = false;
        }

        private void btnFundamental2_Click(object sender, EventArgs e)

        {
            panelMatematica.Visible = false;
            panelMundoLetras.Visible = false;

            panelQuizHistorico.Visible = true;
            panelMinecraft.Visible = true;
            panelGeometria3D.Visible = true;

            panelLaboratorioQuimico.Visible = false;
            panelCodeCombat.Visible = false;
            panelFisicaInterativa.Visible = false;
        }

        private void btnEnsinoMedio_Click(object sender, EventArgs e)
        {
            panelMatematica.Visible = false;
            panelMundoLetras.Visible = false;

            panelQuizHistorico.Visible = false;
            panelMinecraft.Visible = false;
            panelGeometria3D.Visible = false;

            panelLaboratorioQuimico.Visible = true;
            panelCodeCombat.Visible = true;
            panelFisicaInterativa.Visible = true;
        }
    }
}
