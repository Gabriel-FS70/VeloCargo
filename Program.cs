using System;
using System.Collections.Generic;
using VeloCargo.Domain;
using VeloCargo.Services;

class Program
{
    static void Main(string[] args)
    {
        List<Veiculo> frota = new List<Veiculo>
        {
            new Motocicleta("ABC-1234", "Honda CG 160", 2023, 50, 160, true),
            new UtilitarioUrbano("DEF-5678", "Fiat Fiorino", 2022, 650, 3.3, true),
            new CaminhaoRefrigerado("GHI-9012", "Mercedes-Benz Sprinter", 2021, 1800, -20, true)
        };

        List<Cliente> clientes = new List<Cliente>
        {
            new Cliente("Comércio Central Ltda", "12.345.678/0001-99", "Rua A, 100 - Centro", true),
            new Cliente("Maria Silva", "123.456.789-00", "Av. Paulista, 1000 - Bela Vista", false)
        };

        List<PedidoDeFrete> pedidos = new List<PedidoDeFrete>();

        var pedido1 = new PedidoDeFrete(clientes[0], clientes[1], 45.0, frota[0]);
        pedido1.AdicionarVolume(new Volume("Caixa de Eletrônicos", 15, ClassificacaoRisco.CargaFrágil));
        pedidos.Add(pedido1);

        bool sair = false;
        while (!sair)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("       SISTEMA VELOCARGO - LOGÍSTICA    ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Listar Frota (Veículos e Status)");
            Console.WriteLine("2. Consultar Pedido por Código de Rastreio");
            Console.WriteLine("3. Exibir Relatório / Consolidação Financeira");
            Console.WriteLine("0. Sair do Sistema");
            Console.WriteLine("========================================");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- LISTA DA FROTA ---");
                    foreach (var v in frota)
                    {
                        string status = v.Disponivel ? "Disponível" : "Em Rota";
                        Console.WriteLine($"Placa: {v.Placa} | Modelo: {v.Modelo} | Cap. Max: {v.CapacidadeMaxKg}kg | Status: {status}");
                    }
                    Console.WriteLine("\nPressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.Write("Digite o código de rastreamento (ex: VC-1001): ");
                    string codigo = Console.ReadLine();
                    var pedidoEncontrado = pedidos.Find(p => p.CodigoRastreamento.Equals(codigo, StringComparison.OrdinalIgnoreCase));

                    if (pedidoEncontrado != null)
                    {
                        double valorFrete = MotorDePrecificacao.CalcularValorFinal(pedidoEncontrado);
                        Console.WriteLine($"\n--- DETALHES DO PEDIDO: {pedidoEncontrado.CodigoRastreamento} ---");
                        Console.WriteLine($"Remetente: {pedidoEncontrado.Remetente.NomeRazaoSocial}");
                        Console.WriteLine($"Destinatário: {pedidoEncontrado.Destinatario.NomeRazaoSocial}");
                        Console.WriteLine($"Veículo Alocado: {pedidoEncontrado.VeiculoAlocado.Modelo} ({pedidoEncontrado.VeiculoAlocado.Placa})");
                        Console.WriteLine($"Peso Total: {pedidoEncontrado.PesoTotalKg} kg");
                        Console.WriteLine($"Distância: {pedidoEncontrado.DistanciaEstimadaKm} km");
                        Console.WriteLine($"Valor Total do Frete: R$ {valorFrete:F2}");
                        
                        Console.WriteLine("\nHistórico de Eventos:");
                        foreach (var evento in pedidoEncontrado.Historico)
                        {
                            Console.WriteLine($"[{evento.DataHora:dd/MM/yyyy HH:mm}] {evento.Descricao}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nPedido não encontrado!");
                    }
                    Console.WriteLine("\nPressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    double faturamentoTotal = 0;
                    double pesoTotalMovimentado = 0;
                    foreach (var p in pedidos)
                    {
                        faturamentoTotal += MotorDePrecificacao.CalcularValorFinal(p);
                        pesoTotalMovimentado += p.PesoTotalKg;
                    }

                    Console.WriteLine("--- RELATÓRIO / CONSOLIDAÇÃO FINANCEIRA DO DIA ---");
                    Console.WriteLine($"Faturamento Bruto Total: R$ {faturamentoTotal:F2}");
                    Console.WriteLine($"Peso Total Movimentado: {pesoTotalMovimentado} kg");
                    Console.WriteLine($"Total de Pedidos Registrados: {pedidos.Count}");
                    Console.WriteLine("\nPressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "0":
                    sair = true;
                    break;

                default:
                    Console.WriteLine("\nOpção inválida! Pressione qualquer tecla para tentar novamente.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
