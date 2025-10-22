using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjCarro
{
    public class Carro
    {
        public int Id { get; private set; }    //Se colocar a propriedade como private é quando vai ulas apenas dentro da propria classe
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int Ano { get; private set; }
        public string Cor { get; private set; }
        public string Placa { get; private set; }

        public Carro(int id, string marca, string modelo,
            int ano, string cor, string placa)
        {
            Id = id;
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Cor = cor;
            Placa = placa;
        }

        public override string ToString()    //Para mostrar na tela
        {
            return $"{Id} \n{Marca} \n{Modelo} \n{Cor} \n{Placa}";
        }

        public string ToFile()    //vai retornar a mesma ToString, mas ao inves vai usar , -> caractere de separacao(cada linha um carro), QUANDO FOR GRAVAR NO ARQUIVO
        {
            return $"{Id}, {Marca}, {Modelo}, {Cor}, {Placa}";
        }

        public void setCor(string cor)
        {
            this.Cor = cor;
        }
    }
}
