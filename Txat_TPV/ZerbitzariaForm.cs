using System;
using System.Windows.Forms;

namespace Txat_TPV

{
    public class ZerbitzariaForm : Form
    {
        private Button btnHasiZerbitzaria;
        private Button btnIrekiErabiltzailea;
        private Zerbitzaria? zerbitzaria;
        private Label lblEgoera;

        public ZerbitzariaForm()
        {
            Text = "Txat_TPV - Zerbitzaria";
            Width = 400; Height = 150;
            StartPosition = FormStartPosition.CenterScreen;

            btnHasiZerbitzaria = new Button() { Text = "Piztu Zerbitzaria", Left = 20, Top = 20, Width = 120 };
            btnIrekiErabiltzailea = new Button() { Text = "Ireki txat-a", Left = 160, Top = 20, Width = 200 };
            lblEgoera = new Label() { Left = 20, Top = 60, Width = 340, Height = 30, Text = "Zerbitzaria itzalita dago." };

            btnHasiZerbitzaria.Click += BtnHasiZerbitzaria_Klik;
            btnIrekiErabiltzailea.Click += BtnIrekiErabiltzailea_Klik;

            Controls.Add(btnHasiZerbitzaria);
            Controls.Add(btnIrekiErabiltzailea);
            Controls.Add(lblEgoera);
        }

        private void BtnHasiZerbitzaria_Klik(object? sender, EventArgs e)
        {
            if (zerbitzaria == null)
            {
                zerbitzaria = new Zerbitzaria(5555);
                zerbitzaria.Hasi();
                lblEgoera.Text = "Zerbitzaria piztuta dago 5555 portuan.";
                btnHasiZerbitzaria.Text = "Itzali Zerbitzaria";
            }
            else
            {
                zerbitzaria.Bukatu();
                zerbitzaria = null;
                lblEgoera.Text = "Zerbitzaria itzalita.";
                btnHasiZerbitzaria.Text = "Piztu Zerbitzaria";
            }
        }

        private void BtnIrekiErabiltzailea_Klik(object? sender, EventArgs e)
        {
            var form = new TxatForm();
            form.Show();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            zerbitzaria?.Bukatu();
            base.OnFormClosing(e);
        }
    }
}