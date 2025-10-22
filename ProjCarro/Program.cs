// See https://aka.ms/new-console-template for more information
using ProjCarro;

string CarregarPrograma()
{
    string diretorio = @"C:\Locadora\Dados\";
    string arquivo = "carros.db";
    if (!Directory.Exists(diretorio))
    {
        Directory.CreateDirectory(diretorio);
    }
    if (!File.Exists(Path.Combine(diretorio, arquivo)))
    {
        File.Create(Path.Combine(diretorio, arquivo));
    }
    return Path.Combine(diretorio,arquivo);
}

List<Carro> LerArquivo(){
    var caminhoCompleto = CarregarPrograma();    //Como retorna string tem que guardar

    StreamReader reader = new StreamReader(caminhoCompleto);
    using (reader)
    {
        if(reader.ReadToEnd() is null)
        {
            return [];
        }
        else
        {
            List<Carro> carros = new List<Carro>();
            while (reader.ReadLine() is not null)
            {
                string linha = reader.ReadLine();
                var valores = linha.Split(",");    //Split cria um vetor, separando por , entao valores é um vetor
                Carro carro = new Carro(int.Parse(valores[0]), valores[1], valores[2], int.Parse(valores[3]), valores[4], valores[5]);
                carros.Add(carro);
            }
            reader.Close();
            return carros;
        }
    }
}

void GravarArquivo(List<Carro> carros)
{
    var caminho = CarregarPrograma();

    StreamWriter sw = new StreamWriter(caminho);
    using (sw)
    {
        foreach(Carro carro in carros)
            sw.WriteLine(carro.ToFile());
        sw.Close();    //Tem que fechar senão não salvaaa
    }   
}

var locadora = new Locadora(LerArquivo());

locadora.CadastrarCarro();
locadora.CadastrarCarro();
locadora.CadastrarCarro();

locadora.ListarTodosCarros();
locadora.AtulizarCarro();
locadora.RemoverCarro();
locadora.ListarTodosCarros();

GravarArquivo(locadora.carros);
