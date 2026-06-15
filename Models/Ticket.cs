using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento.Models
{
public class Ticket
{
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public int HoraEntrada { get; set; }
    public int HoraSaida { get; set; }
    public int TempoEstacionado { get; set; }
    public double ValorPago { get; set; }

    public Ticket(string placa, string modelo, int horaEntrada, int horaSaida, int tempoEstacionado, double valorPago)
    {
        Placa = placa;
        Modelo = modelo;
        HoraEntrada = horaEntrada;
        HoraSaida = horaSaida;
        TempoEstacionado = tempoEstacionado;
        ValorPago = valorPago;
    }
}
}