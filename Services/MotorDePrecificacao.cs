using VeloCargo.Domain;

namespace VeloCargo.Services
{
    public static class MotorDePrecificacao
    {
        public static double CalcularValorFinal(PedidoDeFrete pedido)
        {
            // 1. Custo Base: distância * custo operacional do veículo alocado
            double custoBase = pedido.VeiculoAlocado.CalcularCustoOperacional(pedido.DistanciaEstimadaKm);

            // Adiciona taxa por quilograma baseada no peso total
            custoBase += pedido.PesoTotalKg * 0.50;

            double adicional = 0;

            // 2. Verificar se tem carga Frágil (+12%) ou Refrigerada (+18%)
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

            // 3. Desconto Corporativo: 8% se cliente for corporativo e distância > 50km
            if (pedido.Remetente.EhCorporativo && pedido.DistanciaEstimadaKm > 50)
            {
                valorTotal = valorTotal * 0.92; // Aplica 8% de desconto
            }

            return valorTotal;
        }
    }
}