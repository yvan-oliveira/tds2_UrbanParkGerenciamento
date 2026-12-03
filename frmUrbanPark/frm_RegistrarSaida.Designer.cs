namespace frmUrbanPark
{
    partial class frm_RegistrarSaida
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_RegistrarSaida));
            grp_DadosVeiculo = new GroupBox();
            lbl_PlacaVeiculo = new Label();
            msk_Placaveiculo = new MaskedTextBox();
            txt_NumeroVaga = new TextBox();
            lbl_Vaga = new Label();
            txt_CorModelo = new TextBox();
            txt_NomeCliente = new TextBox();
            lbl_CorModelo = new Label();
            lbl_Cliente = new Label();
            imgIconePesquisa = new ImageList(components);
            pnl_Cabecalho = new Panel();
            label1 = new Label();
            lbl_Subtitulo = new Label();
            panel3 = new Panel();
            panel2 = new Panel();
            lbl_Titulo = new Label();
            pic_Logo = new PictureBox();
            btn_RegistrarSaida = new Button();
            imgIconeConfirmar = new ImageList(components);
            grp_Movimentacao = new GroupBox();
            btn_AtualizarDtHora = new Button();
            dtp_InfoHrSaida = new DateTimePicker();
            lbl_HoraSaida = new Label();
            dtp_InfoDtSaida = new DateTimePicker();
            txt_DtHoraEntrada = new DateTimePicker();
            lbl_DataSaida = new Label();
            lbl_DataHoraEntrada = new Label();
            txt_InfoTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            grpCalculo = new GroupBox();
            panel1 = new Panel();
            lbl_ValorPagar = new Label();
            lbl_ValorAPagar = new Label();
            txt_InfoTarifa = new TextBox();
            lbl_TempoPermanencia = new Label();
            btn_Cancelar = new Button();
            imgIconeCancelar = new ImageList(components);
            imageList1 = new ImageList(components);
            grp_DadosVeiculo.SuspendLayout();
            pnl_Cabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_Logo).BeginInit();
            grp_Movimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // grp_DadosVeiculo
            // 
            grp_DadosVeiculo.BackColor = SystemColors.Control;
            grp_DadosVeiculo.Controls.Add(lbl_PlacaVeiculo);
            grp_DadosVeiculo.Controls.Add(msk_Placaveiculo);
            grp_DadosVeiculo.Controls.Add(txt_NumeroVaga);
            grp_DadosVeiculo.Controls.Add(lbl_Vaga);
            grp_DadosVeiculo.Controls.Add(txt_CorModelo);
            grp_DadosVeiculo.Controls.Add(txt_NomeCliente);
            grp_DadosVeiculo.Controls.Add(lbl_CorModelo);
            grp_DadosVeiculo.Controls.Add(lbl_Cliente);
            grp_DadosVeiculo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grp_DadosVeiculo.ForeColor = SystemColors.HotTrack;
            grp_DadosVeiculo.Location = new Point(12, 116);
            grp_DadosVeiculo.Name = "grp_DadosVeiculo";
            grp_DadosVeiculo.Size = new Size(400, 338);
            grp_DadosVeiculo.TabIndex = 4;
            grp_DadosVeiculo.TabStop = false;
            grp_DadosVeiculo.Text = "Dados do Veículo";
            // 
            // lbl_PlacaVeiculo
            // 
            lbl_PlacaVeiculo.AutoSize = true;
            lbl_PlacaVeiculo.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_PlacaVeiculo.ForeColor = Color.Black;
            lbl_PlacaVeiculo.Location = new Point(23, 43);
            lbl_PlacaVeiculo.Name = "lbl_PlacaVeiculo";
            lbl_PlacaVeiculo.Size = new Size(124, 21);
            lbl_PlacaVeiculo.TabIndex = 1;
            lbl_PlacaVeiculo.Text = "Placa do veículo:";
            // 
            // msk_Placaveiculo
            // 
            msk_Placaveiculo.BorderStyle = BorderStyle.FixedSingle;
            msk_Placaveiculo.Location = new Point(153, 39);
            msk_Placaveiculo.Mask = "AAAAAAA";
            msk_Placaveiculo.Name = "msk_Placaveiculo";
            msk_Placaveiculo.ReadOnly = true;
            msk_Placaveiculo.Size = new Size(241, 29);
            msk_Placaveiculo.TabIndex = 7;
            // 
            // txt_NumeroVaga
            // 
            txt_NumeroVaga.BorderStyle = BorderStyle.FixedSingle;
            txt_NumeroVaga.Location = new Point(150, 194);
            txt_NumeroVaga.Name = "txt_NumeroVaga";
            txt_NumeroVaga.ReadOnly = true;
            txt_NumeroVaga.Size = new Size(60, 29);
            txt_NumeroVaga.TabIndex = 7;
            txt_NumeroVaga.TextAlign = HorizontalAlignment.Center;
            // 
            // lbl_Vaga
            // 
            lbl_Vaga.AutoSize = true;
            lbl_Vaga.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Vaga.ForeColor = Color.Black;
            lbl_Vaga.Location = new Point(21, 198);
            lbl_Vaga.Name = "lbl_Vaga";
            lbl_Vaga.Size = new Size(48, 21);
            lbl_Vaga.TabIndex = 6;
            lbl_Vaga.Text = "Vaga:";
            // 
            // txt_CorModelo
            // 
            txt_CorModelo.BorderStyle = BorderStyle.FixedSingle;
            txt_CorModelo.Location = new Point(150, 141);
            txt_CorModelo.Name = "txt_CorModelo";
            txt_CorModelo.ReadOnly = true;
            txt_CorModelo.Size = new Size(241, 29);
            txt_CorModelo.TabIndex = 5;
            // 
            // txt_NomeCliente
            // 
            txt_NomeCliente.BorderStyle = BorderStyle.FixedSingle;
            txt_NomeCliente.Location = new Point(150, 90);
            txt_NomeCliente.Name = "txt_NomeCliente";
            txt_NomeCliente.ReadOnly = true;
            txt_NomeCliente.Size = new Size(241, 29);
            txt_NomeCliente.TabIndex = 4;
            // 
            // lbl_CorModelo
            // 
            lbl_CorModelo.AutoSize = true;
            lbl_CorModelo.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_CorModelo.ForeColor = Color.Black;
            lbl_CorModelo.Location = new Point(21, 145);
            lbl_CorModelo.Name = "lbl_CorModelo";
            lbl_CorModelo.Size = new Size(105, 21);
            lbl_CorModelo.TabIndex = 3;
            lbl_CorModelo.Text = "Cor / Modelo:";
            // 
            // lbl_Cliente
            // 
            lbl_Cliente.AutoSize = true;
            lbl_Cliente.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Cliente.ForeColor = Color.Black;
            lbl_Cliente.Location = new Point(21, 94);
            lbl_Cliente.Name = "lbl_Cliente";
            lbl_Cliente.Size = new Size(62, 21);
            lbl_Cliente.TabIndex = 2;
            lbl_Cliente.Text = "Cliente:";
            // 
            // imgIconePesquisa
            // 
            imgIconePesquisa.ColorDepth = ColorDepth.Depth32Bit;
            imgIconePesquisa.ImageStream = (ImageListStreamer)resources.GetObject("imgIconePesquisa.ImageStream");
            imgIconePesquisa.TransparentColor = Color.Transparent;
            imgIconePesquisa.Images.SetKeyName(0, "iconPesquisa.png");
            // 
            // pnl_Cabecalho
            // 
            pnl_Cabecalho.BackColor = SystemColors.HotTrack;
            pnl_Cabecalho.Controls.Add(label1);
            pnl_Cabecalho.Controls.Add(lbl_Subtitulo);
            pnl_Cabecalho.Controls.Add(panel3);
            pnl_Cabecalho.Controls.Add(panel2);
            pnl_Cabecalho.Controls.Add(lbl_Titulo);
            pnl_Cabecalho.Controls.Add(pic_Logo);
            pnl_Cabecalho.Dock = DockStyle.Top;
            pnl_Cabecalho.ForeColor = SystemColors.HighlightText;
            pnl_Cabecalho.Location = new Point(0, 0);
            pnl_Cabecalho.Name = "pnl_Cabecalho";
            pnl_Cabecalho.Size = new Size(945, 100);
            pnl_Cabecalho.TabIndex = 5;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe Fluent Icons", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(462, 54);
            label1.Name = "label1";
            label1.Size = new Size(373, 27);
            label1.TabIndex = 3;
            label1.Text = "Finaliza  a movimentação do veículo no estacionado.";
            // 
            // lbl_Subtitulo
            // 
            lbl_Subtitulo.BackColor = Color.Transparent;
            lbl_Subtitulo.Font = new Font("Segoe Fluent Icons", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Subtitulo.ForeColor = Color.White;
            lbl_Subtitulo.Location = new Point(458, 9);
            lbl_Subtitulo.Name = "lbl_Subtitulo";
            lbl_Subtitulo.Size = new Size(238, 49);
            lbl_Subtitulo.TabIndex = 2;
            lbl_Subtitulo.Text = "Registrar Saída";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Location = new Point(434, 16);
            panel3.Name = "panel3";
            panel3.Size = new Size(1, 65);
            panel3.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Location = new Point(162, 16);
            panel2.Name = "panel2";
            panel2.Size = new Size(1, 65);
            panel2.TabIndex = 4;
            // 
            // lbl_Titulo
            // 
            lbl_Titulo.BackColor = Color.Transparent;
            lbl_Titulo.Font = new Font("Segoe Fluent Icons", 45.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Titulo.ForeColor = Color.White;
            lbl_Titulo.Location = new Point(169, 4);
            lbl_Titulo.Name = "lbl_Titulo";
            lbl_Titulo.Size = new Size(259, 88);
            lbl_Titulo.TabIndex = 1;
            lbl_Titulo.Text = "UrbanPark";
            // 
            // pic_Logo
            // 
            pic_Logo.Image = Properties.Resources.logo;
            pic_Logo.Location = new Point(38, 12);
            pic_Logo.Name = "pic_Logo";
            pic_Logo.Size = new Size(100, 73);
            pic_Logo.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_Logo.TabIndex = 0;
            pic_Logo.TabStop = false;
            // 
            // btn_RegistrarSaida
            // 
            btn_RegistrarSaida.BackColor = Color.ForestGreen;
            btn_RegistrarSaida.FlatAppearance.BorderColor = Color.Gainsboro;
            btn_RegistrarSaida.FlatStyle = FlatStyle.Flat;
            btn_RegistrarSaida.Font = new Font("Segoe UI", 12F);
            btn_RegistrarSaida.ForeColor = Color.White;
            btn_RegistrarSaida.ImageAlign = ContentAlignment.MiddleLeft;
            btn_RegistrarSaida.ImageIndex = 0;
            btn_RegistrarSaida.ImageList = imgIconeConfirmar;
            btn_RegistrarSaida.Location = new Point(579, 507);
            btn_RegistrarSaida.Name = "btn_RegistrarSaida";
            btn_RegistrarSaida.Size = new Size(197, 33);
            btn_RegistrarSaida.TabIndex = 2;
            btn_RegistrarSaida.Text = "Registrar Entrada";
            btn_RegistrarSaida.UseVisualStyleBackColor = false;
            btn_RegistrarSaida.Click += btn_RegistrarSaida_Click;
            // 
            // imgIconeConfirmar
            // 
            imgIconeConfirmar.ColorDepth = ColorDepth.Depth32Bit;
            imgIconeConfirmar.ImageStream = (ImageListStreamer)resources.GetObject("imgIconeConfirmar.ImageStream");
            imgIconeConfirmar.TransparentColor = Color.Transparent;
            imgIconeConfirmar.Images.SetKeyName(0, "iconCheck.png");
            // 
            // grp_Movimentacao
            // 
            grp_Movimentacao.Controls.Add(btn_AtualizarDtHora);
            grp_Movimentacao.Controls.Add(dtp_InfoHrSaida);
            grp_Movimentacao.Controls.Add(lbl_HoraSaida);
            grp_Movimentacao.Controls.Add(dtp_InfoDtSaida);
            grp_Movimentacao.Controls.Add(txt_DtHoraEntrada);
            grp_Movimentacao.Controls.Add(lbl_DataSaida);
            grp_Movimentacao.Controls.Add(lbl_DataHoraEntrada);
            grp_Movimentacao.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grp_Movimentacao.ForeColor = SystemColors.HotTrack;
            grp_Movimentacao.Location = new Point(434, 116);
            grp_Movimentacao.Name = "grp_Movimentacao";
            grp_Movimentacao.Size = new Size(499, 193);
            grp_Movimentacao.TabIndex = 7;
            grp_Movimentacao.TabStop = false;
            grp_Movimentacao.Text = "Movimentação";
            // 
            // btn_AtualizarDtHora
            // 
            btn_AtualizarDtHora.ForeColor = SystemColors.ControlText;
            btn_AtualizarDtHora.Location = new Point(362, 145);
            btn_AtualizarDtHora.Name = "btn_AtualizarDtHora";
            btn_AtualizarDtHora.Size = new Size(104, 29);
            btn_AtualizarDtHora.TabIndex = 17;
            btn_AtualizarDtHora.Text = "Atualizar";
            btn_AtualizarDtHora.UseVisualStyleBackColor = true;
            btn_AtualizarDtHora.Click += btn_AtualizarDtHora_Click;
            // 
            // dtp_InfoHrSaida
            // 
            dtp_InfoHrSaida.CalendarFont = new Font("Segoe UI", 12F);
            dtp_InfoHrSaida.CustomFormat = "HH:mm";
            dtp_InfoHrSaida.Font = new Font("Segoe UI", 12F);
            dtp_InfoHrSaida.Format = DateTimePickerFormat.Custom;
            dtp_InfoHrSaida.Location = new Point(205, 145);
            dtp_InfoHrSaida.Name = "dtp_InfoHrSaida";
            dtp_InfoHrSaida.ShowUpDown = true;
            dtp_InfoHrSaida.Size = new Size(104, 29);
            dtp_InfoHrSaida.TabIndex = 13;
            // 
            // lbl_HoraSaida
            // 
            lbl_HoraSaida.AutoSize = true;
            lbl_HoraSaida.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_HoraSaida.ForeColor = Color.Black;
            lbl_HoraSaida.Location = new Point(28, 152);
            lbl_HoraSaida.Name = "lbl_HoraSaida";
            lbl_HoraSaida.Size = new Size(109, 21);
            lbl_HoraSaida.TabIndex = 12;
            lbl_HoraSaida.Text = "Hora de Saída:";
            // 
            // dtp_InfoDtSaida
            // 
            dtp_InfoDtSaida.CalendarFont = new Font("Segoe UI", 12F);
            dtp_InfoDtSaida.Font = new Font("Segoe UI", 12F);
            dtp_InfoDtSaida.Format = DateTimePickerFormat.Short;
            dtp_InfoDtSaida.Location = new Point(205, 96);
            dtp_InfoDtSaida.Name = "dtp_InfoDtSaida";
            dtp_InfoDtSaida.Size = new Size(262, 29);
            dtp_InfoDtSaida.TabIndex = 11;
            // 
            // txt_DtHoraEntrada
            // 
            txt_DtHoraEntrada.CalendarFont = new Font("Segoe UI", 12F);
            txt_DtHoraEntrada.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            txt_DtHoraEntrada.Enabled = false;
            txt_DtHoraEntrada.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txt_DtHoraEntrada.Format = DateTimePickerFormat.Custom;
            txt_DtHoraEntrada.Location = new Point(205, 44);
            txt_DtHoraEntrada.Name = "txt_DtHoraEntrada";
            txt_DtHoraEntrada.Size = new Size(262, 29);
            txt_DtHoraEntrada.TabIndex = 10;
            // 
            // lbl_DataSaida
            // 
            lbl_DataSaida.AutoSize = true;
            lbl_DataSaida.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_DataSaida.ForeColor = Color.Black;
            lbl_DataSaida.Location = new Point(24, 102);
            lbl_DataSaida.Name = "lbl_DataSaida";
            lbl_DataSaida.Size = new Size(87, 21);
            lbl_DataSaida.TabIndex = 2;
            lbl_DataSaida.Text = "Data Saída:";
            // 
            // lbl_DataHoraEntrada
            // 
            lbl_DataHoraEntrada.AutoSize = true;
            lbl_DataHoraEntrada.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_DataHoraEntrada.ForeColor = Color.Black;
            lbl_DataHoraEntrada.Location = new Point(22, 49);
            lbl_DataHoraEntrada.Name = "lbl_DataHoraEntrada";
            lbl_DataHoraEntrada.Size = new Size(170, 21);
            lbl_DataHoraEntrada.TabIndex = 1;
            lbl_DataHoraEntrada.Text = "Data / Hora de Entrada:";
            // 
            // txt_InfoTempoPermanencia
            // 
            txt_InfoTempoPermanencia.BorderStyle = BorderStyle.FixedSingle;
            txt_InfoTempoPermanencia.Location = new Point(239, 28);
            txt_InfoTempoPermanencia.Name = "txt_InfoTempoPermanencia";
            txt_InfoTempoPermanencia.ReadOnly = true;
            txt_InfoTempoPermanencia.Size = new Size(241, 29);
            txt_InfoTempoPermanencia.TabIndex = 6;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = Color.Black;
            lblTarifaVigente.Location = new Point(16, 76);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(107, 21);
            lblTarifaVigente.TabIndex = 14;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(panel1);
            grpCalculo.Controls.Add(txt_InfoTarifa);
            grpCalculo.Controls.Add(lbl_TempoPermanencia);
            grpCalculo.Controls.Add(txt_InfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpCalculo.ForeColor = SystemColors.HotTrack;
            grpCalculo.Location = new Point(436, 315);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Size = new Size(497, 172);
            grpCalculo.TabIndex = 15;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Calculo do Estacionamento";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(223, 247, 231);
            panel1.Controls.Add(lbl_ValorPagar);
            panel1.Controls.Add(lbl_ValorAPagar);
            panel1.Location = new Point(16, 117);
            panel1.Name = "panel1";
            panel1.Size = new Size(464, 41);
            panel1.TabIndex = 19;
            // 
            // lbl_ValorPagar
            // 
            lbl_ValorPagar.AutoSize = true;
            lbl_ValorPagar.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lbl_ValorPagar.ForeColor = Color.Black;
            lbl_ValorPagar.Location = new Point(4, 8);
            lbl_ValorPagar.Name = "lbl_ValorPagar";
            lbl_ValorPagar.Size = new Size(131, 25);
            lbl_ValorPagar.TabIndex = 15;
            lbl_ValorPagar.Text = "Valor a Pagar:";
            // 
            // lbl_ValorAPagar
            // 
            lbl_ValorAPagar.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lbl_ValorAPagar.ForeColor = Color.DarkGreen;
            lbl_ValorAPagar.Location = new Point(274, 5);
            lbl_ValorAPagar.Name = "lbl_ValorAPagar";
            lbl_ValorAPagar.Size = new Size(187, 32);
            lbl_ValorAPagar.TabIndex = 17;
            lbl_ValorAPagar.Text = "R$ 0,00";
            lbl_ValorAPagar.TextAlign = ContentAlignment.TopRight;
            // 
            // txt_InfoTarifa
            // 
            txt_InfoTarifa.BorderStyle = BorderStyle.FixedSingle;
            txt_InfoTarifa.Location = new Point(239, 76);
            txt_InfoTarifa.Name = "txt_InfoTarifa";
            txt_InfoTarifa.ReadOnly = true;
            txt_InfoTarifa.Size = new Size(241, 29);
            txt_InfoTarifa.TabIndex = 18;
            // 
            // lbl_TempoPermanencia
            // 
            lbl_TempoPermanencia.AutoSize = true;
            lbl_TempoPermanencia.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_TempoPermanencia.ForeColor = Color.Black;
            lbl_TempoPermanencia.Location = new Point(16, 36);
            lbl_TempoPermanencia.Name = "lbl_TempoPermanencia";
            lbl_TempoPermanencia.Size = new Size(171, 21);
            lbl_TempoPermanencia.TabIndex = 16;
            lbl_TempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // btn_Cancelar
            // 
            btn_Cancelar.BackColor = Color.FromArgb(239, 239, 241);
            btn_Cancelar.FlatAppearance.BorderColor = Color.Gray;
            btn_Cancelar.FlatStyle = FlatStyle.Flat;
            btn_Cancelar.Font = new Font("Segoe UI", 12F);
            btn_Cancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Cancelar.ImageIndex = 0;
            btn_Cancelar.ImageList = imgIconeCancelar;
            btn_Cancelar.Location = new Point(803, 507);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(130, 33);
            btn_Cancelar.TabIndex = 16;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.UseVisualStyleBackColor = false;
            btn_Cancelar.Click += btn_Cancelar_Click;
            // 
            // imgIconeCancelar
            // 
            imgIconeCancelar.ColorDepth = ColorDepth.Depth32Bit;
            imgIconeCancelar.ImageStream = (ImageListStreamer)resources.GetObject("imgIconeCancelar.ImageStream");
            imgIconeCancelar.TransparentColor = Color.Transparent;
            imgIconeCancelar.Images.SetKeyName(0, "iconeCancelar.png");
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "iconeConfirmar.png");
            // 
            // frm_RegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(945, 549);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_RegistrarSaida);
            Controls.Add(grpCalculo);
            Controls.Add(grp_Movimentacao);
            Controls.Add(pnl_Cabecalho);
            Controls.Add(grp_DadosVeiculo);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frm_RegistrarSaida";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " UrbanPark - Registrar Saída";
            Load += frm_RegistrarSaida_Load;
            grp_DadosVeiculo.ResumeLayout(false);
            grp_DadosVeiculo.PerformLayout();
            pnl_Cabecalho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic_Logo).EndInit();
            grp_Movimentacao.ResumeLayout(false);
            grp_Movimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox grp_DadosVeiculo;
        private TextBox txt_CorModelo;
        private TextBox txt_NomeCliente;
        private Label lbl_CorModelo;
        private Label lbl_Cliente;
        private Label lbl_PlacaVeiculo;
        private Panel pnl_Cabecalho;
        private Label label1;
        private Label lbl_Subtitulo;
        private Label lbl_Titulo;
        private PictureBox pic_Logo;
        private Button btn_RegistrarSaida;
        private Label lbl_Vaga;
        private TextBox txt_NumeroVaga;
        private GroupBox grp_Movimentacao;
        private TextBox txt_InfoTempoPermanencia;
        private Label lbl_DataHoraEntrada;
        private Label lbl_DataSaida;
        private DateTimePicker dtp_InfoDtSaida;
        private DateTimePicker txt_DtHoraEntrada;
        private Label lbl_HoraSaida;
        private DateTimePicker dtp_InfoHrSaida;
        private Label lblTarifaVigente;
        private GroupBox grpCalculo;
        private Label lbl_TempoPermanencia;
        private Label lbl_ValorPagar;
        private Label lbl_ValorAPagar;
        private TextBox txt_InfoTarifa;
        private Panel panel1;
        private MaskedTextBox msk_Placaveiculo;
        private Panel panel2;
        private Panel panel3;
        private Button btn_Cancelar;
        private ImageList imgIconeConfirmar;
        private ImageList imgIconeCancelar;
        private ImageList imageList1;
        private ImageList imgIconePesquisa;
        private Button btn_AtualizarDtHora;
    }
}