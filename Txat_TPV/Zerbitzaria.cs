using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.IO;

namespace Txat_TPV
{
    
    public class Zerbitzaria
    {
        private readonly int portua;
        private TcpListener? listener;
        private Thread? hariaBaimendu;
        private readonly List<ErabiltzaileaKudeatzailea> erabiltzaileak = new();
        private bool running = false;

        public Zerbitzaria(int port)
        {
            this.portua = port;
        }

        public void Hasi()
        {
            if (running) return;
            listener = new TcpListener(IPAddress.Loopback, portua);
            listener.Start();
            running = true;
            hariaBaimendu = new Thread(OnartuZirkuitua) { IsBackground = true };
            hariaBaimendu.Start();
        }

        public void Bukatu()
        {
            running = false;
            try { listener?.Stop(); } catch { }
            lock (erabiltzaileak)
            {
                foreach (var c in erabiltzaileak.ToArray()) c.Deskonektatu();
                erabiltzaileak.Clear();
            }
        }

        private void OnartuZirkuitua()
        {
            try
            {
                while (running)
                {
                    var tcp = listener!.AcceptTcpClient();
                    var handler = new ErabiltzaileaKudeatzailea(tcp, this);
                    lock (erabiltzaileak) { erabiltzaileak.Add(handler); }
                    handler.Hasi();
                }
            }
            catch (SocketException) { 
            }
            catch (Exception ex) { Console.WriteLine("Zerbitzaria baimendu errorea loop-arekin: " + ex); }
        }

        internal void Transmisioa(string mezua, ErabiltzaileaKudeatzailea? exzepzioa = null)
        {
            lock (erabiltzaileak)
            {
                foreach (var c in erabiltzaileak.ToArray())
                {
                    if (c != exzepzioa)
                    {
                        c.Bidali(mezua);
                    }
                }
            }
        }

        internal void ErabiltzaileaKendu(ErabiltzaileaKudeatzailea erabiltzailea)
        {
            lock (erabiltzaileak) { erabiltzaileak.Remove(erabiltzailea); }
        }
    }
}