using System;

namespace VeloCargo.Domain
{
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public double CapacidadeMaxKg { get; set; }
        public bool Disponivel { get; set; } = true;

        protected Veiculo(string placa, string modelo, int ano, double capacidadeMaxKg)
        {
            Placa = placa;
            Modelo = modelo;
            Ano = ano;
            CapacidadeMaxKg = capacidadeMaxKg;
        }

        public abstract double CalcularCustoOperacional(double distanciaKm);
        
        public virtual bool ValidarAptitude(double pesoCarga, bool ehPerecivel)
        {
            return Disponivel && pesoCarga <= CapacidadeMaxKg;
        }
    }

    public class Motocicleta : Veiculo
    {
        public int Cilindrada { get; set; }
        public bool TemBauTermico { get; set; }

        public Motocicleta(string placa, string modelo, int ano, double capacidadeMaxKg, int cilindrada, bool temBauTermico)
            : base(placa, modelo, ano, capacidadeMaxKg)
        {
            Cilindrada = cilindrada;
            TemBauTermico = temBauTermico;
        }

        public override double CalcularCustoOperacional(double distanciaKm)
        {
            return distanciaKm * 1.50;
        }
    }

    public class UtilitarioUrbano : Veiculo
    {
        public double VolumeInternoM3 { get; set; }
        public bool EixoReforcado { get; set; }

        public UtilitarioUrbano(string placa, string modelo, int ano, double capacidadeMaxKg, double volumeInternoM3, bool eixoReforcado)
            : base(placa, modelo, ano, capacidadeMaxKg)
        {
            VolumeInternoM3 = volumeInternoM3;
            EixoReforcado = eixoReforcado;
        }

        public override double CalcularCustoOperacional(double distanciaKm)
        {
            return distanciaKm * 3.20;
        }
    }

    public class CaminhaoRefrigerado : Veiculo
    {
        public double TemperaturaMinimaSuportada { get; set; }
        public bool CertificadoSanitarioValido { get; set; }

        public CaminhaoRefrigerado(string placa, string modelo, int ano, double capacidadeMaxKg, double tempMin, bool certValido)
            : base(placa, modelo, ano, capacidadeMaxKg)
        {
            TemperaturaMinimaSuportada = tempMin;
            CertificadoSanitarioValido = certValido;
        }

        public override double CalcularCustoOperacional(double distanciaKm)
        {
            return distanciaKm * 6.50;
        }

        public override bool ValidarAptitude(double pesoCarga, bool ehPerecivel)
        {
            if (ehPerecivel && !CertificadoSanitarioValido) return false;
            return base.ValidarAptitude(pesoCarga, ehPerecivel);
        }
    }
}
