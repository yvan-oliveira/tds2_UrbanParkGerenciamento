using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using UrbanParkGerenciamento.Parts;

namespace UrbanParkGerenciamento
{
    public partial class frm_RegistrarEntrada : Form
    {
        private string _numVaga;
        private int _idvaga;
        private DadosEntradaVeiculo? dadosVeiculo = null;

        public frm_RegistrarEntrada()
        {
            InitializeComponent();
        }

        public frm_RegistrarEntrada(string numVaga, int idvaga) : this()
        {
            this._numVaga = numVaga;
            this._idvaga = idvaga;
        }

        private void frm_RegistrarEntrada_Load(object sender, EventArgs e)
        {
            txt_VagaSelecionada.Text = _numVaga;
            msk_Placaveiculo.Focus();
            dtp_InfoDtEntrada.Value = DateTime.Now.Date;
            dtp_InfoHrEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void btn_BuscarPorPlaca_Click(object sender, EventArgs e)
        {
            dadosVeiculo = new DadosEntradaVeiculo();

            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(msk_Placaveiculo.Text);

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veículo não encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                btn_RegistrarEntrada.Enabled = false;
                msk_Placaveiculo.Clear();
                txt_NomeCliente.Clear();
                txt_CorModelo.Clear();
                msk_Placaveiculo.Focus();
                return;
            }

            MessageBox.Show("Veículo encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btn_RegistrarEntrada.Enabled = true;
            txt_NomeCliente.Text = dadosVeiculo.NomeCliente;
            txt_CorModelo.Text = $"{dadosVeiculo.Modelo} / {dadosVeiculo.Cor}";
        }

        private void msk_Placaveiculo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_BuscarPorPlaca_Click(sender, e);
                e.SuppressKeyPress = true; // Evita o som ("beep") do Windows
            }
        }

        private void btn_RegistrarEntrada_Click(object sender, EventArgs e)
        {
            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }

            DateTime dataHoraEntrada = dtp_InfoDtEntrada.Value.Date
                .AddHours(dtp_InfoHrEntrada.Value.Hour)
                .AddMinutes(dtp_InfoHrEntrada.Value.Minute)
                .AddSeconds(dtp_InfoHrEntrada.Value.Hour);

            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idVaga = this._idvaga;
            int idFuncionario = 3;

            Movimentacao movimentacao = new(idVeiculo, idVaga, idFuncionario, dataHoraEntrada);

            MovimentacaoRepository.RegistrarEntrada(movimentacao);

            MessageBox.Show("Entrada registrada com sucesso!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);


            this.DialogResult = DialogResult.OK;
            this.Close();

            
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
