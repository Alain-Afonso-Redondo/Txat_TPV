using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace Txat_TPV
{
    public class ErabiltzaileaKudeatzailea
    {
        private readonly TcpClient erabiltzailea;
        private readonly Zerbitzaria zerbitzaria;
        private Thread? haria;
        private StreamReader? irakurlea;
        private StreamWriter? idazlea;
        public string? Izena;

        public ErabiltzaileaKudeatzailea(TcpClient erabiltzailea, Zerbitzaria zerbitzaria)
        {
            this.erabiltzailea = erabiltzailea;
            this.zerbitzaria = zerbitzaria;
        }

        public void Hasi()
        {
            haria = new Thread(Run) { IsBackground = true };
            haria.Start();
        }

        private void Run()
        {
            try
            {
                using var ns = erabiltzailea.GetStream();
                irakurlea = new StreamReader(ns);
                idazlea = new StreamWriter(ns) { AutoFlush = true };

               
                Izena = irakurlea.ReadLine() ?? "Anonimoa";
                zerbitzaria.Transmisioa($"{Izena} txatara sartu da.");

                string? line;
                while ((line = irakurlea.ReadLine()) != null)
                {
                    zerbitzaria.Transmisioa($"{Izena}: {line}");
                }
            }
            catch (IOException) { 
            }
            catch (Exception ex) { Console.WriteLine("Errorea erabiltzailea konektatzean: " + ex); }
            finally
            {
                zerbitzaria.Transmisioa($"{Izena} txatatik atera da.");
                Deskonektatu();
            }
        }

        public void Bidali(string mezua)
        {
            try
            {
                idazlea?.WriteLine(mezua);
            }
            catch
            {
            }
        }

        public void Deskonektatu()
        {
            try { 
                erabiltzailea.Close(); 
            
            }catch {
            }
            zerbitzaria.ErabiltzaileaKendu(this);
        }
    }
}