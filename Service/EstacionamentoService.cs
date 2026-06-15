using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento.Models
{
    public class EstacionamentoService
    {
        private List<Veiculo> veiculos = new List<Veiculo>();
        private List<Ticket> historico = new List<Ticket>();

        public int TotalVagas { get; private set; } = 10;
        public double FaturamentoTotal { get; private set; } = 0;

        public bool EstacionamentoLotado()
        {
            return veiculos.Count >= TotalVagas;
        }

        public bool PlacaExiste(string placa)
        {
            foreach (Veiculo veiculo in veiculos)
            {
                if (veiculo.Placa == placa)
                {
                    return true;
                }
            }

            return false;
        }

        public void EntradaVeiculo(string placa, string modelo, int horaEntrada)
        {
            Veiculo veiculo = new Veiculo(placa, modelo, horaEntrada);
            veiculos.Add(veiculo);
        }

        public Veiculo BuscarVeiculo(string placa)
        {
            foreach (Veiculo veiculo in veiculos)
            {
                if (veiculo.Placa == placa)
                {
                    return veiculo;
                }
            }

            return null;
        }

        public Ticket SaidaVeiculo(string placa, int horaSaida)
        {
            Veiculo veiculo = BuscarVeiculo(placa);

            if (veiculo == null)
            {
                return null;
            }

            int tempo = CalcularTempo(veiculo.HoraEntrada, horaSaida);
            double valor = CalcularValor(tempo);

            Ticket ticket = new Ticket(
                veiculo.Placa,
                veiculo.Modelo,
                veiculo.HoraEntrada,
                horaSaida,
                tempo,
                valor
            );

            historico.Add(ticket);
            FaturamentoTotal += valor;
            veiculos.Remove(veiculo);

            return ticket;
        }

        public List<Veiculo> ListarVeiculos()
        {
            return veiculos;
        }

        public List<Ticket> ListarHistorico()
        {
            return historico;
        }

        public int VagasOcupadas()
        {
            return veiculos.Count;
        }

        public int VagasLivres()
        {
            return TotalVagas - veiculos.Count;
        }

        private int CalcularTempo(int horaEntrada, int horaSaida)
        {
            int tempo;

            if (horaSaida >= horaEntrada)
            {
                tempo = horaSaida - horaEntrada;
            }
            else
            {
                tempo = (24 - horaEntrada) + horaSaida;
            }

            if (tempo == 0)
            {
                tempo = 1;
            }

            return tempo;
        }

        private double CalcularValor(int horas)
        {
            if (horas <= 1)
            {
                return 10;
            }
            else if (horas <= 3)
            {
                return 20;
            }
            else
            {
                return 35;
            }
        }
    }
}