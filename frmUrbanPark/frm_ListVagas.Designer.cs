using frmUrbanPark.Parts;

namespace UrbanParkGerenciamento
{
    partial class ctr_ListarVagas : UserControl 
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctr_ListarVagas));
            flw_CardVagas = new FlowLayoutPanel();
            // 
            // flw_CardVagas
            // 
            flw_CardVagas.Dock = DockStyle.Fill;
            flw_CardVagas.Location = new Point(0, 0);
            flw_CardVagas.Name = "flw_CardVagas";
            flw_CardVagas.Padding = new Padding(10);
            flw_CardVagas.Size = new Size(823, 469);
            flw_CardVagas.TabIndex = 0;
   
        }

        #endregion

        private FlowLayoutPanel flw_CardVagas;
    }
}