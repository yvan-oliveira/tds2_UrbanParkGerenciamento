using frmUrbanPark.Parts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    public partial class frm_Principal : Form
    {
        public frm_Principal()
        {
            InitializeComponent();
        }

        private void frm_Principal_Load(object sender, EventArgs e)
        {
            btn_Vagas_Click(sender, e);
        }

        private void CarregarTela(ctr_Base tela)
        {
            pnl_Conteudo.SuspendLayout();

            foreach (Control c in pnl_Conteudo.Controls) c.Dispose();
            pnl_Conteudo.Controls.Clear();

            lbl_Titulo.Text = tela.Titulo;
            lbl_Subtitulo.Text = tela.Subtitulo;

            tela.Dock = DockStyle.Fill;
            pnl_Conteudo.Controls.Add(tela);

            pnl_Conteudo.ResumeLayout();
        }

        private void btnMenuVagas_Click(object sender, EventArgs e)
            => CarregarTela(new ctr_ListarVagas());

        private void btn_Vagas_Click(object sender, EventArgs e) => CarregarTela(new ctr_ListarVagas());
        private void btn_Veiculos_Click(object sender, EventArgs e) => CarregarTela(new ctr_Veiculos());

    }
}
