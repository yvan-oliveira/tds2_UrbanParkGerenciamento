using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using backUrbanPark.Services;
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
        private DadosSaidaVeiculo? dadosSaida = null;
        private decimal valorPagamento = 0;
        DateTime dataHoraSaida;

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
            dadosSaida = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idvaga);

            if (dadosSaida == null)
            {
                MessageBox.Show($"Não foi possível localizar a movimentação aberta para a vaga número{_numVaga}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.DialogResult = DialogResult.Cancel;
                this.Close();

                return;
            }

            txt_NumeroVaga.Text = _numVaga;
            txt_NomeCliente.Text = dadosSaida.NomeCliente;
            txt_CorModelo.Text = $"{dadosSaida.Cor} / {dadosSaida.Modelo}";
            msk_Placaveiculo.Text = dadosSaida.Placa;
            txt_DtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");

            AtualizarHoraSaida();


            dataHoraSaida = dtp_InfoDtSaida.Value
                .AddHours(dtp_InfoHrSaida.Value.Hour)
                .AddMinutes(dtp_InfoHrSaida.Value.Minute)
                .AddSeconds(dtp_InfoDtSaida.Value.Second);

            CalularDiferencaEmHoras(dadosSaida.DataHoraEntrada, dataHoraSaida);
        }

        private void btn_AtualizarDtHora_Click(object sender, EventArgs e)
        {
            AtualizarHoraSaida();
        }


        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AtualizarHoraSaida()
        {
            dtp_InfoDtSaida.Value = DateTime.Now.Date;
            dtp_InfoHrSaida.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);
        }

        private void CalularDiferencaEmHoras(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;
            
            int qtdHoras = diferenca.Hours;
            int qtdMinutos = diferenca.Minutes;
            int qtdDias = diferenca.Days;

            if (qtdHoras < 0 || qtdMinutos < 0)
            {
                MessageBox.Show("A data e hora de saída não podem ser anteriores à data e hora de entrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            valorPagamento = TarifaService.CalcularPagameto(qtdDias, qtdHoras, qtdMinutos);

            if (qtdDias >= 1)
            {
                string mensagemDia = qtdDias == 1 ? "dia" : "dias";
                txt_InfoTempoPermanencia.Text = $" {qtdDias:D2} {mensagemDia}, {qtdHoras:D2}:{qtdMinutos:D2}";
            }
            else
            {
                txt_InfoTempoPermanencia.Text = $" {qtdHoras:D2}:{qtdMinutos:D2}";
            }

            lbl_ValorAPagar.Text = valorPagamento.ToString("C2");
        }

        private void btn_RegistrarSaida_Click(object sender, EventArgs e)
        {
            if (dadosSaida == null)
            {
                MessageBox.Show("Não foi possível registrar a saída do veículo, pois não foi possível localizar a movimentação aberta.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool sucesso = SaidaVeiculoRepository.RegistrarSaida(dadosSaida.IdMovimentacao, dataHoraSaida, valorPagamento);

            if (sucesso) 
            {
                MessageBox.Show("Saída do veículo registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}
