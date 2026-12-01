using backUrbanPark.Model.DTO;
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

namespace frmUrbanPark
{
    public partial class frm_RegistrarSaida : Form
    {
        private string _numVaga;
        private int _idvaga;
        private DadosSaidaVeiculo? dadosVeiculo = null;

        public frm_RegistrarSaida()
        {
            InitializeComponent();
        }

        public frm_RegistrarSaida(string numVaga, int idvaga) : this()
        {
            this._numVaga = numVaga;
            this._idvaga = idvaga;
        }

        private void frm_RegistrarSaida_Load(object sender, EventArgs e)
        {
            dadosVeiculo = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idvaga);

            if (dadosVeiculo == null)
            {
                MessageBox.Show($"Não foi possível localizar a movimentação aberta para a vaga número{_numVaga}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                
                return;
            }

            txt_NumeroVaga.Text = _numVaga;
            txt_NomeCliente.Text = dadosVeiculo.NomeCliente;
            txt_CorModelo.Text = $"{dadosVeiculo.Cor} / {dadosVeiculo.Modelo}";
            msk_Placaveiculo.Text = dadosVeiculo.Placa;
            txt_DtHoraEntrada.Text = dadosVeiculo.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");

            dtp_InfoDtSaida.Value = DateTime.Now.Date;
            dtp_InfoHrSaida.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);

        }

        private void btn_RegistrarSaida_Click(object sender, EventArgs e)
        {

        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
