using System.Runtime.Intrinsics.X86;

int operacao;

while(true)
{
Console.WriteLine("--------------------");
Console.WriteLine("Calculadora");
Console.WriteLine("--------------------");

Console.WriteLine();

Console.WriteLine("Escolha a operação:");
Console.WriteLine();
Console.Write(" 1 - Adição");
Console.WriteLine();
Console.Write(" 2 - Subtração");
Console.WriteLine();
Console.Write(" 3 - Multiplicação");
Console.WriteLine();
Console.Write(" 4 - Divisão");
Console.WriteLine();
Console.Write(" 5 - Sair");
 operacao = Convert.ToInt32(Console.ReadLine());
if (operacao == 5)
break;

System.Console.WriteLine();

 Console.WriteLine("Digite o primeiro numero");
  decimal  primeiroNumero = Convert.ToDecimal(Console.ReadLine());

System.Console.WriteLine();

Console.WriteLine("Digite o segundo numero");
decimal segundoNumero = Convert.ToDecimal(Console.ReadLine());
    

decimal resultado = 0;


switch (operacao)
{
    case 1:
   resultado = primeiroNumero + segundoNumero;
    break;
    case 2:
    resultado = primeiroNumero - segundoNumero;
    break;
    case 3:
    resultado = primeiroNumero * segundoNumero;
    break;
    case 4:
    
    if (segundoNumero == 0)
            {
                System.Console.WriteLine("Não é possivel dividir um número por zero!!");
                Console.ReadKey();
            }
             resultado = primeiroNumero / segundoNumero;
    break;
    default:
    System.Console.WriteLine("Opção invalida");
    Console.ReadKey();
    break;
    
}

System.Console.WriteLine("O resultado foi " + resultado);
Console.ReadKey();
    
}