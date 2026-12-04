using VeloCargo.Domain;

namespace VeloCargo.Services
{
    public static class MotorDePrecificacao
    {
        public static double CalcularValorFinal(PedidoDeFrete pedido)
        {
            double custoBase = pedido.VeiculoAlocado.CalcularCustoOperacional(pedido.DistanciaEstimadaKm);

            custoBase += pedido.PesoTotalKg * 0.50;

            double adicional = 0;

            bool temFragil = false;
            bool temRefrigerada = false;

            foreach (var vol in pedido.Volumes)
            {
                if (vol.Classificacao == ClassificacaoRisco.CargaFrágil) temFragil = true;
                if (vol.Classificacao == ClassificacaoRisco.CargaRefrigerada) temRefrigerada = true;
            }

            if (temFragil)
            {
                adicional += custoBase * 0.12;
            }
            if (temRefrigerada)
            {
                adicional += custoBase * 0.18;
            }

            double valorTotal = custoBase + adicional;

            if (pedido.Remetente.EhCorporativo && pedido.DistanciaEstimadaKm > 50)
            {
                valorTotal = valorTotal * 0.92; // Aplica 8% de desconto
            }

            return valorTotal;
        }
    }
}
