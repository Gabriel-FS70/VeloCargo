using System;
using System.Collections.Generic;
using System.Linq;

namespace VeloCargo.Domain
{
    public class Cliente
    {
        public string NomeRazaoSocial { get; set; }
        public string DocumentoCpfCnpj { get; set; }
        public string EnderecoColeta { get; set; }
        public bool EhCorporativo { get; set; }

        public Cliente(string nome, string documento, string endereco, bool corporativo = false)
        {
            NomeRazaoSocial = nome;
            DocumentoCpfCnpj = documento;
            EnderecoColeta = endereco;
            EhCorporativo = corporativo;
        }
    }

    public enum ClassificacaoRisco
    {
        CargaGeral,
        CargaFrágil,
        CargaRefrigerada
    }

    public class Volume
    {
        public string Descricao { get; set; }
        public double PesoIndividualKg { get; set; }
        public ClassificacaoRisco Classificacao { get; set; }

        public Volume(string descricao, double peso, ClassificacaoRisco classificacao)
        {
            Descricao = descricao;
            PesoIndividualKg = peso;
            Classificacao = classificacao;
        }
    }

    public class HistoricoEvento
    {
        public DateTime DataHora { get; set; } = DateTime.Now;
        public string Descricao { get; set; }

        public HistoricoEvento(string descricao)
        {
            Descricao = descricao;
        }
    }

    public class PedidoDeFrete
    {
        private static int _contadorSeq = 1001;
        
        public string CodigoRastreamento { get; private set; }
        public Cliente Remetente { get; set; }
        public Cliente Destinatario { get; set; }
        public double DistanciaEstimadaKm { get; set; }
        public Veiculo VeiculoAlocado { get; set; }
        
        private List<Volume> _volumes = new List<Volume>();
        public IReadOnlyCollection<Volume> Volumes => _volumes.AsReadOnly();

        public List<HistoricoEvento> Historico { get; set; } = new List<HistoricoEvento>();

        // Propriedade calculada dinamicamente: soma o peso de todos os volumes
        public double PesoTotalKg => _volumes.Sum(v => v.PesoIndividualKg);

        public PedidoDeFrete(Cliente remetente, Cliente destinatario, double distanciaKm, Veiculo veiculo)
        {
            CodigoRastreamento = $"VC-{_contadorSeq++}";
            Remetente = remetente;
            Destinatario = destinatario;
            DistanciaEstimadaKm = distanciaKm;
            VeiculoAlocado = veiculo;

            AdicionarHistorico($"Pedido Registrado - Código {CodigoRastreamento}");
        }

        public void AdicionarVolume(Volume volume)
        {
            _volumes.Add(volume);
        }

        public void AdicionarHistorico(string descricaoEvento)
        {
            Historico.Add(new HistoricoEvento(descricaoEvento));
        }
    }
}