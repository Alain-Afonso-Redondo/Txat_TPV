using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace Txat_TPV
{
    public class TxatForm : Form
    {
        private TextBox txtIzena;
        private TextBox txtMezuak;
        private TextBox txtInput;
        private Button btnBidali;
        private Button btnKonektatu;
        private TcpClient? erabiltzailea;
        private StreamReader? irakurlea;
        private StreamWriter? idazlea;
        private Thread? entzunHaria;

        public TxatForm()
        {
            Text = "Txat-a";
            Width = 500; Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            var lbl = new Label() { Left = 10, Top = 10, Text = "Izena:", Width = 40 };
            txtIzena = new TextBox() { Left = 60, Top = 8, Width = 200, Text = "Erabiltzailea" + new Random().Next(1000) };
            btnKonektatu = new Button() { Left = 280, Top = 6, Width = 180, Text = "Konektatu" };
            btnKonektatu.Click += BtnConnect_Click;

            txtMezuak = new TextBox() { Left = 10, Top = 40, Width = 450, Height = 260, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
            txtInput = new TextBox() { Left = 10, Top = 310, Width = 360, Height = 25 };
            btnBidali = new Button() { Left = 380, Top = 310, Width = 80, Height = 25, Text = "Bidali" };
            btnBidali.Click += BtnSend_Click;
            btnBidali.Enabled = false;

            Controls.Add(lbl);
            Controls.Add(txtIzena);
            Controls.Add(btnKonektatu);
            Controls.Add(txtMezuak);
            Controls.Add(txtInput);
            Controls.Add(btnBidali);
        }

        private void BtnConnect_Click(object? sender, EventArgs e)
        {
            if (erabiltzailea != null)
            {
                Disconnect();
                btnKonektatu.Text = "Konektatu";
                btnBidali.Enabled = false;
                return;
            }

            try
            {
                erabiltzailea = new TcpClient("127.0.0.1", 5555);
                var ns = erabiltzailea.GetStream();
                irakurlea = new StreamReader(ns);
                idazlea = new StreamWriter(ns) { AutoFlush = true };
                
                idazlea.WriteLine(txtIzena.Text);
                entzunHaria = new Thread(ListenLoop) { IsBackground = true };
                entzunHaria.Start();
                btnKonektatu.Text = "Deskonektatu";
                btnBidali.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ezin da konektatu: " + ex.Message);
                erabiltzailea = null;
            }
        }

        private void ListenLoop()
        {
            try
            {
                string? line;
                while (erabiltzailea != null && (line = irakurlea?.ReadLine()) != null)
                {
                    AppendText(line + Environment.NewLine);
                }
            }
            catch { }
            finally
            {
                AppendText("Zerbitzaritik deskonektatuta." + Environment.NewLine);
                BeginInvoke(() => { btnBidali.Enabled = false; btnKonektatu.Text = "Konektatu"; erabiltzailea = null; });
            }
        }

        private void AppendText(string text)
        {
            if (txtMezuak.InvokeRequired)
            {
                txtMezuak.BeginInvoke(new Action(() => txtMezuak.AppendText(text)));
            }
            else txtMezuak.AppendText(text);
        }

        private void BtnSend_Click(object? sender, EventArgs e)
        {
            if (erabiltzailea == null || idazlea == null) return;
            var msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;
            try
            {
                idazlea.WriteLine(msg);
                txtInput.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mezua bildatzeko arazoa: " + ex.Message);
            }
        }

        private void Disconnect()
        {
            try { erabiltzailea?.Close(); } catch { }
            erabiltzailea = null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Disconnect();
            base.OnFormClosing(e);
        }
    }
}