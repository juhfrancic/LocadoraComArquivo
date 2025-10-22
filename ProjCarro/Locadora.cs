using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjCarro
{
    public class Locadora
    {
        public List<Carro> carros { get; }   //o get é para tornar a lista publica em outras classes

        public Locadora(List<Carro> carros)
        {
            this.carros = carros;
        }

        public void CadastrarCarro()
        {
            Console.WriteLine("Informe o Id: ");
            var id = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Informe a marca: ");
            var marca = Console.ReadLine();
            Console.WriteLine("informe o modelo: ");
            var modelo = Console.ReadLine();
            Console.WriteLine("Informe o ano: ");
            var ano = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Informe a cor: ");
            var cor = Console.ReadLine();
            Console.WriteLine("Informe a placa");
            var placa = Console.ReadLine();

            this.carros.Add(new Carro(id, marca, modelo, ano, cor, placa));
        }
        public void ListarTodosCarros()
        {
            foreach (var carro in this.carros)
                Console.WriteLine(carro + "\n");
        }

        private Carro BuscarCarro(int id)
        {
            return this.carros.Find(c => c.Id == id);
        }

        public void AtulizarCarro()
        {
            Console.WriteLine("Qual o Id do carro: ");
            var id = int.Parse(Console.ReadLine()!);
            var carro = BuscarCarro(id);

            if(carro is null)
            {
                Console.WriteLine("Carro não encontrado");
            }
            else
            {
                Console.WriteLine("Qual a nova cor: ");
                var corNova = Console.ReadLine();
                carro.setCor(corNova);
                Console.WriteLine(carro);
            }
        }

        public void RemoverCarro()
        {
            Console.WriteLine("Informe o ID do carro: ");
            var id = int.Parse(Console.ReadLine()!);
            var carro = BuscarCarro(id);
            if(carro is null)
            {
                Console.WriteLine("Carro não exite");
            }
            else
            {
                this.carros.Remove(carro);
                Console.WriteLine("Carro removido com sucesso!");
            }
        }
    }
}
