void ExibirTituloDaOpcao(string titulo)
{      //lenght conta a quantidade de letras
    int quantidadeDeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");

}
/*Ex:1
Dictionary<string, decimal> contas = new()
{
    { "12345678900", 1500.75m },
    { "98765432100", 250.00m },
    { "11122233344", 3200.40m }
};



void ValidarSaldo()
{
    ExibirTituloDaOpcao("Saldo da Conta");
    Console.Write("Digite o cpf: ");
    string cpf=Console.ReadLine();
    if (contas.TryGetValue(cpf, out decimal saldo))
    {
        Console.WriteLine($"\nO saldo da conta {cpf} é: R$ {saldo:F2}\n");
        Thread.Sleep(2000);
        ValorPositivoNegativo(saldo);
    }
    else
    {
        Console.WriteLine("Conta não encontrada.");
    }

}


void ValorPositivoNegativo(decimal saldo)
{
    ExibirTituloDaOpcao("Situacao da conta: ");
    if (saldo > 0)
    {
        Console.WriteLine("O valor é positivo.");
    }
    else if (saldo < 0)
    {
        Console.WriteLine("O valor é negativo.");
    }
    else
    {
        Console.WriteLine("O valor é zero.");
    }
    Thread.Sleep(2000);

}
ValidarSaldo();*/

//Ex:2
/*
void PerecivelOuNaoPerecivel()
{
    ExibirTituloDaOpcao("Perecível ou Não Perecível");
    Console.Write("Digite o nome do produto: ");
    string produto = Console.ReadLine();
    Console.Write(@"Digite a codigo do produto: 
    1 - Perecível ou 2 - Não Perecível: ");
    int categoria = int.Parse(Console.ReadLine());
    switch (categoria)
    {
        case 1:
            Console.WriteLine($"\nO produto {produto} é Perecível.\n");
            break;
        case 2:
            Console.WriteLine($"\nO produto {produto} é Não Perecível.\n");
            break;
        default:
            Console.WriteLine("\nCategoria inválida.\n");
            break;
    }
    Thread.Sleep(2000);
}*/

//Ex 3
Dictionary<string, List<double>> informacaoAlunos= new() {
    { "João", new List<double> { 7.5, 8.0, 6.5 }
     },
    {
        "Maria", new List<double> { 9.0, 8.5, 7.5 }
    },
    {
        "Pedro", new List<double> { 6.0, 7.0, 8.0 }
    }
};

void Aluno()
{
    Console.Write("Nome do aluno:");
    string nome = Console.ReadLine()!;
    MediaDoAluno(nome);
}
void MediaDoAluno(string nome)
{
    if (informacaoAlunos.ContainsKey(nome))
    {
        double media = 0; 
        Console.WriteLine("\nRelatorio das notas\n");
        foreach (double nota in informacaoAlunos[nome])
        {
            Console.WriteLine($"\nNota: {nota}");
        }
        if (informacaoAlunos[nome].Count > 0)
        {
            media = informacaoAlunos[nome].Average();
            ClassificaoDaNota(media);
        }
        else if (informacaoAlunos[nome].Count == 0)
        {
            Console.WriteLine("Nota 0");
        }
    }
    else
    {
        Console.WriteLine("Nao existe nenhum aluno com esse nome");
    }
}
void ClassificaoDaNota(double media)
{
    Console.WriteLine("\nSituacao de sua nota:\n");
    if (media >= 9)
    {
        Console.WriteLine("Nota A");
    }
    else if(media>=7 || media < 9)
    {
        Console.WriteLine("Nota B");
    }
    else if(media >= 5 || media < 7)
    {
        Console.WriteLine("Nota C");
    }
    else
    {
        Console.WriteLine("Nota D");
    }
}

Aluno();