using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark.Parts
{
    public partial class ctr_Veiculos : ctr_Base
    {
        public override string Titulo => "Cadastro de veículos";
        public override string Subtitulo => "Placa, modelo, cor e cliente.";

        public ctr_Veiculos()
        {
            InitializeComponent();
        }
    }
}
