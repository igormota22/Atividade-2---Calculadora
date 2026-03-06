using System.Runtime.Intrinsics.X86;

String[] historicoOperacoes = new string[100];
int totalOperacoes = 0;


while(true)
{
Console.WriteLine("--------------------");
Console.WriteLine("Calculadora");
Console.WriteLine("--------------------");

Console.WriteLine();

Console.WriteLine("Escolha a operação:");
Console.WriteLine("");
Console.Write(" 1 - Adição");
Console.Write(" 2 - Subtração");
Console.Write(" 3 - Multiplicação");
Console.Write(" 4 - Divisão");
Console.WriteLine(" 5 - Tabuada");
Console.WriteLine(" 6 - Histórico");
Console.Write(" 7 - Sair");
string operacao = Console.ReadLine().ToUpper();
if (operacao == "7")
break;

System.Console.WriteLine();


if (operacao == "6")
    {
Console.WriteLine("--------------------");
Console.WriteLine("Histórico de operações");
Console.WriteLine("--------------------");

        if (totalOperacoes == 0)
    {
        System.Console.WriteLine("Ainda não houve operações");
        Console.ReadKey();
        
    }
    else
    {
        
        for (int i = 0; i < totalOperacoes; i++)
        {
             System.Console.WriteLine(historicoOperacoes[i]);
        }
        
       
    }
     Console.ReadKey();
    continue;
    }

    

if(operacao == "5")
    {
          Console.WriteLine("Digite o número desejado");
    int numeroTabuada = Convert.ToInt32(Console.ReadLine());

    for (int i = 1; i <= 10; i++)
            {
                System.Console.WriteLine($" {numeroTabuada} x {i} = {numeroTabuada * i}");
            }
            Console.ReadKey();
            continue;

    }

 Console.WriteLine("Digite o primeiro numero");
  string  stringPrimeiroNumero = Console.ReadLine();

System.Console.WriteLine();

Console.WriteLine("Digite o segundo numero");
string stringSegundoNumero =  Console.ReadLine();

bool primeiroNumeroVazio = String.IsNullOrEmpty(stringPrimeiroNumero);
bool segundoNumeroVazio = String.IsNullOrEmpty(stringSegundoNumero);

if (primeiroNumeroVazio == true || segundoNumeroVazio == true)
    {
        System.Console.WriteLine("Digite um valor valido");
        Console.ReadKey();
        continue;
    }

    decimal primeiroNumero = Convert.ToDecimal(stringPrimeiroNumero);
    decimal segundoNumero = Convert.ToDecimal(stringSegundoNumero);


string operacaoTexto = "";
decimal resultado = 0;


switch (operacao)
{
    case "1":
   resultado = primeiroNumero + segundoNumero;
   operacaoTexto = $"{primeiroNumero} + {segundoNumero} = {resultado}";
    break;
    case "2":
    resultado = primeiroNumero - segundoNumero;
     operacaoTexto = $"{primeiroNumero} - {segundoNumero} = {resultado}";
    break;
    case "3":
    resultado = primeiroNumero * segundoNumero;
     operacaoTexto = $"{primeiroNumero} x {segundoNumero} = {resultado}";
    break;
    case "4":
    
    if (segundoNumero == 0)
            {
                System.Console.WriteLine("Não é possivel dividir um número por zero!!");
                Console.ReadKey();
            }
             resultado = primeiroNumero / segundoNumero;
              operacaoTexto = $"{primeiroNumero} / {segundoNumero} = {resultado}";
    break;
  
    default:
    System.Console.WriteLine("Opção invalida");
    Console.ReadKey();
    break;
    
}

System.Console.WriteLine("O resultado foi " + resultado);
Console.ReadKey();
    
    if(totalOperacoes < historicoOperacoes.Length)
    {
        historicoOperacoes[totalOperacoes] = operacaoTexto;
        totalOperacoes++;
    }

    Console.WriteLine("--------------");
    Console.WriteLine("RESULTADO");
    Console.WriteLine("--------------");
    Console.ReadKey();

}