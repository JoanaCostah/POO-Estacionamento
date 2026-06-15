using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento.Models
{
public class Veiculo
{
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public int HoraEntrada { get; set; }

    public Veiculo(string placa, string modelo, int horaEntrada)
    {
        Placa = placa;
        Modelo = modelo;
        HoraEntrada = horaEntrada;
    }
}
}