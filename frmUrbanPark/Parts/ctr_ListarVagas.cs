using backUrbanPark.Model;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UrbanParkGerenciamento;
using UrbanParkGerenciamento.Parts;

namespace frmUrbanPark.Parts
{
    public partial class ctr_ListarVagas : ctr_Base
    {
        public override string Titulo => "Mapa de Vagas";
        public override string Subtitulo => "Visão geral de ocupação do pátio.";

        public ctr_ListarVagas()
        {
            InitializeComponent();
        }

        private void ctr_ListarVagas_Load(object sender, EventArgs e)
        {
            CarregarDadosEMontarVisualizacao();
        }

        private void CarregarDadosEMontarVisualizacao()
        {
            List<Vaga> listaVagas = VagaRepository.ListarTodasVagas();

            flw_CardVagas.Controls.Clear();

            foreach (var vaga in listaVagas)
            {
                int idVaga = vaga.Id;
                string strNumeroVaga = vaga.NumeroVaga.ToString();
                EStatusVagas statusVaga = Enum.Parse<EStatusVagas>(vaga.StatusVaga.ToString());
                ETipoVaga tipoVaga = Enum.Parse<ETipoVaga>(vaga.TipoVaga.ToString());

                ctr_StatusVagas cardVaga = new ctr_StatusVagas();

                cardVaga.IdVaga = idVaga;
                cardVaga.StatusVaga = statusVaga;
                cardVaga.NumeroVaga = strNumeroVaga;
                cardVaga.TipoVaga = tipoVaga;

                cardVaga.CardClicado += cardVaga_Click;


                flw_CardVagas.Controls.Add(cardVaga);

            }
        }

        public void cardVaga_Click(object sender, EventArgs e)
        {
            ctr_StatusVagas cardSelecionado = (ctr_StatusVagas)sender;
            this.Hide();

            if (cardSelecionado.StatusVaga == EStatusVagas.Livre)
            {
               /* ctr_RegistrarEntrada frmRegistrarEntrada = new ctr_RegistrarEntrada(cardSelecionado.NumeroVaga, cardSelecionado.IdVaga);

                var formEntrada = frmRegistrarEntrada.ShowDialog();

                // Só recarrega os cards se a entrada foi realmente registrada
                if (formEntrada == DialogResult.OK)
                {
                    CarregarDadosEMontarVisualizacao();
                    this.Show();

                }
                else if (formEntrada == DialogResult.Cancel)
                {
                    this.Show();
                }*/
            }
            else
            {
               /* ctr_RegistrarSaida frmRegistrarSaida = new ctr_RegistrarSaida(cardSelecionado.NumeroVaga, cardSelecionado.IdVaga);

                var formEntrada = frmRegistrarSaida.ShowDialog();
                // Já deixa preparado para fazer o mesmo na tela de saída;
                if (formEntrada == DialogResult.OK)
                {
                    CarregarDadosEMontarVisualizacao();
                    this.Show();
                }
                else if (formEntrada == DialogResult.Cancel)
                {
                    this.Show();
                }*/
            }
        }
    }
}
