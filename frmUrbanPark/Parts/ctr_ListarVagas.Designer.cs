namespace frmUrbanPark.Parts
{
    partial class ctr_ListarVagas
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            flw_CardVagas = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flw_CardVagas
            // 
            flw_CardVagas.Dock = DockStyle.Fill;
            flw_CardVagas.Location = new Point(0, 0);
            flw_CardVagas.Name = "flw_CardVagas";
            flw_CardVagas.Padding = new Padding(10);
            flw_CardVagas.Size = new Size(945, 452);
            flw_CardVagas.TabIndex = 1;
            // 
            // ctr_ListarVagas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flw_CardVagas);
            Name = "ctr_ListarVagas";
            Size = new Size(945, 452);
            Load += ctr_ListarVagas_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flw_CardVagas;
    }
}
