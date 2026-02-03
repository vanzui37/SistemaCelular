using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemasCelulares.Models
{
    public abstract class Smartphone
    {
        // Propriedade pública conforme o diagrama (+)
        public string Numero { get; set; }

        // Propriedades privadas conforme o diagrama (-) para garantir o encapsulamento
        private string Modelo { get; set; }
        private string IMEI { get; set; }
        private int Memoria { get; set; }

        // Construtor para receber os parâmetros e atribuir aos campos
        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            Numero = numero;
            Modelo = modelo;
            IMEI = imei;
            Memoria = memoria;
        }

        public void Ligar()
        {
            Console.WriteLine("Ligando...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        // Método abstrato: sem corpo aqui, a lógica será definida nas filhas
        public abstract void InstalarAplicativo(string nome);
    }
}