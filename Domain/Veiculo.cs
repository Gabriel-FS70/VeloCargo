using System;

namespace VeloCargo.Domain
{
    // Classe base abstrata (não pode ser instanciada diretamente, apenas herdada)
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

        // Método abstrato: cada veículo vai implementar sua própria regra de custo
        public abstract double CalcularCustoOperacional(double distanciaKm);
        
        public virtual bool ValidarAptitude(double pesoCarga, bool ehPerecivel)
        {
            return Disponivel && pesoCarga <= CapacidadeMaxKg;
        }
    }

    // 1. Motocicleta de Entrega Rápida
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
            // Exemplo de custo base por km para moto
            return distanciaKm * 1.50;
        }
    }

    // 2. Utilitário Urbano (VUC)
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

    // 3. Caminhão Refrigerado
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

        // Caminhão refrigerado é o único autorizado para cargas perecíveis/farmacêuticas
        public override bool ValidarAptitude(double pesoCarga, bool ehPerecivel)
        {
            if (ehPerecivel && !CertificadoSanitarioValido) return false;
            return base.ValidarAptitude(pesoCarga, ehPerecivel);
        }
    }
}