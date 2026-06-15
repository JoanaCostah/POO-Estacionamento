using Estacionamento.Models;

EstacionamentoService estacionamento = new EstacionamentoService();

int opcao = -1;

while (opcao != 0)
{
    Console.Clear();

    Console.WriteLine("=== ESTACIONAMENTO ===");
    Console.WriteLine("1 - Entrada de veículo");
    Console.WriteLine("2 - Saída de veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Mostrar vagas");
    Console.WriteLine("5 - Pesquisar veículo");
    Console.WriteLine("6 - Histórico");
    Console.WriteLine("7 - Faturamento");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    opcao = int.Parse(Console.ReadLine());

    Console.Clear();

    switch (opcao)
    {
        case 1:
            Console.Write("Placa: ");
            string placaEntrada = Console.ReadLine().ToUpper();

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Hora de entrada: ");
            int horaEntrada = int.Parse(Console.ReadLine());

            if (estacionamento.EstacionamentoLotado())
            {
                Console.WriteLine("Estacionamento lotado.");
            }
            else if (estacionamento.PlacaExiste(placaEntrada))
            {
                Console.WriteLine("Placa já cadastrada.");
            }
            else
            {
                estacionamento.EntradaVeiculo(placaEntrada, modelo, horaEntrada);
                Console.WriteLine("Veículo cadastrado com sucesso.");
            }

            break;

        case 2:
            Console.Write("Placa: ");
            string placaSaida = Console.ReadLine().ToUpper();

            Console.Write("Hora de saída: ");
            int horaSaida = int.Parse(Console.ReadLine());

            Ticket ticket = estacionamento.SaidaVeiculo(placaSaida, horaSaida);

            if (ticket == null)
            {
                Console.WriteLine("Veículo não encontrado.");
            }
            else
            {
                Console.WriteLine("=== TICKET ===");
                Console.WriteLine($"Placa: {ticket.Placa}");
                Console.WriteLine($"Modelo: {ticket.Modelo}");
                Console.WriteLine($"Entrada: {ticket.HoraEntrada}h");
                Console.WriteLine($"Saída: {ticket.HoraSaida}h");
                Console.WriteLine($"Tempo: {ticket.TempoEstacionado}h");
                Console.WriteLine($"Valor: R$ {ticket.ValorPago:F2}");
            }

            break;

        case 3:
            List<Veiculo> veiculos = estacionamento.ListarVeiculos();

            if (veiculos.Count == 0)
            {
                Console.WriteLine("Nenhum veículo estacionado.");
            }
            else
            {
                foreach (Veiculo veiculo in veiculos)
                {
                    Console.WriteLine($"{veiculo.Placa} - {veiculo.Modelo} - {veiculo.HoraEntrada}h");
                }
            }

            break;

        case 4:
            Console.WriteLine($"Total de vagas: {estacionamento.TotalVagas}");
            Console.WriteLine($"Ocupadas: {estacionamento.VagasOcupadas()}");
            Console.WriteLine($"Livres: {estacionamento.VagasLivres()}");

            break;

        case 5:
            Console.Write("Placa: ");
            string placaPesquisa = Console.ReadLine().ToUpper();

            Veiculo veiculoEncontrado = estacionamento.BuscarVeiculo(placaPesquisa);

            if (veiculoEncontrado == null)
            {
                Console.WriteLine("Veículo não encontrado.");
            }
            else
            {
                Console.WriteLine($"Placa: {veiculoEncontrado.Placa}");
                Console.WriteLine($"Modelo: {veiculoEncontrado.Modelo}");
                Console.WriteLine($"Entrada: {veiculoEncontrado.HoraEntrada}h");
            }

            break;

        case 6:
            List<Ticket> historico = estacionamento.ListarHistorico();

            if (historico.Count == 0)
            {
                Console.WriteLine("Nenhum histórico.");
            }
            else
            {
                foreach (Ticket item in historico)
                {
                    Console.WriteLine($"{item.Placa} - {item.Modelo} - R$ {item.ValorPago:F2}");
                }
            }

            break;

        case 7:
            Console.WriteLine($"Faturamento total: R$ {estacionamento.FaturamentoTotal:F2}");

            break;

        case 0:
            Console.WriteLine("Saindo...");
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla...");
    Console.ReadKey();
}