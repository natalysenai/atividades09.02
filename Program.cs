//1
// Console.WriteLine("Entre com o nome do primeiro usuário");
// string nome1 = Console.ReadLine();
// Console.WriteLine("Entre com a sua idade");
// int idade1 = int.Parse(Console.ReadLine());


// Console.WriteLine("Entre com o seu nome");
// string nome2 = Console.ReadLine();
// Console.WriteLine("Entre com a sua idade");
// int idade2 = int.Parse(Console.ReadLine());

// if (idade1 > idade2)
// {
//     Console.WriteLine("O primeiro usuário é mais velho");
// }
// else
// {
//     Console.WriteLine("O segundo usuário é mais velho");
// }

//2
// Console.WriteLine("Entre com o usuário");
// string usuario = Console.ReadLine();

// Console.WriteLine("Entre com a senha");
// string senha = Console.ReadLine();

// if (usuario == "nataly" && senha == "1234")
// {
//     Console.WriteLine("Usuário logado");
// }
// else
// {
//     for (int i = 0; i < 2; i++)
//     {
//         Console.WriteLine("Usuário ou senha inválidas, tente novamente");

//         Console.WriteLine("Entre com o usuário");
//         usuario = Console.ReadLine();

//         Console.WriteLine("Entre com a senha");
//         senha = Console.ReadLine();

//         if (usuario == "nataly" && senha == "1234")
//         {
//             Console.WriteLine("Usuário logado!");
//             break;
//         }
//     }
// }


//1. Entrada, Processamento e Saída
// Peça ao usuário dois números e mostre a soma, subtração, multiplicação e divisão entre eles.
// Console.WriteLine("Entre com o primeiro núemro");
// double numero1 = double.Parse(Console.ReadLine());
// Console.WriteLine("Entre com o segundo núemro");
// double numero2 = double.Parse(Console.ReadLine());
// double soma = numero1 + numero2;
// double subtração = numero1 - numero2;
// double multiplicação = numero1 * numero2;
// double divisão = numero1 / numero2;
// Console.WriteLine("Resultados");
// Console.WriteLine("O resultado da sua soma é de: " + soma);
// Console.WriteLine("O resultado da sua subtração é de: " + subtração);
// Console.WriteLine("O resultado da sua multiplicação é de: " + multiplicação);
// Console.WriteLine("O resultado da sua divisão é de: " + divisão);

//Leia um número e mostre o seu dobro e o seu triplo.
// Console.WriteLine("Entre com o valor desejado");
// double valor = double.Parse(Console.ReadLine());
// double soma1 = valor + valor;
// double soma2 = valor + valor + valor;
// Console.WriteLine("O dobro do valor escolhido é: " + soma1);
// Console.WriteLine("O triplo do valor escolhido é: " + soma2);

//Leia o nome de uma pessoa e exiba uma mensagem de boas-vindas personalizada.
// Console.WriteLine("Insira o seu nome");
// string nome = Console.ReadLine();
// Console.WriteLine("Boas vindas " + nome + "!");

//Leia a idade de uma pessoa e informe quantos anos ela terá daqui a 10 anos.
// Console.WriteLine("Insira a sua idade");
// int idade = int.Parse(Console.ReadLine());
// double soma = idade + 10;
// Console.WriteLine("Daqui 10 anos você terá " + soma + " anos!");

// 2. Estruturas Condicionais (if / else)
// Leia um número e informe se ele é par ou ímpar.
// Console.WriteLine("Entre com um número para saber se é par pu ímpar");
// double numero = double.Parse(Console.ReadLine());
// if(numero % 2 == 0)
// {
//     Console.WriteLine("O seu núemro é par");
// }
// else
// {
//     Console.WriteLine("O seu núemro é ímpar");
// }

// Leia dois números e mostre qual é o maior ou informe se são iguais.
// Console.WriteLine("Entre com o primeiro número");
// double numero1 = double.Parse(Console.ReadLine());
// Console.WriteLine("Entre com o segundo número");
// double numero2 = double.Parse(Console.ReadLine());
// if (numero1 > numero2)
// {
//     Console.WriteLine("O primeiro número é maior que o segundo número");
// }
// else if (numero2 > numero1)
// {
//     Console.WriteLine("O segundo número é maior que o primeiro número");
// }
// else
// {
//     Console.WriteLine("O dois números são iguais");
// }

// Leia a nota de um aluno e informe se ele está aprovado, em recuperação ou reprovado.
// Console.WriteLine("Entre com a sua nota");
// double nota = double.Parse(Console.ReadLine());
// if (nota > 7)
// {
//     Console.WriteLine("O aluno foi aprovado");
// }
// else if (nota == 5)
// {
//     Console.WriteLine("O aluno está de recuperação");
// }
// else
// {
//     Console.WriteLine("O aluno foi reprovado");
// }

// Leia a idade de uma pessoa e informe se ela é menor de idade, adulta ou idosa.
// Console.WriteLine("Entre com a sua idade");
// int idade = int.Parse(Console.ReadLine());
// if (idade < 18)
// {
//     Console.WriteLine("Você é menor de idade");
// }
// else if (idade <= 65)
// {
//     Console.WriteLine("Você é adulto");
// }
// else
// {
//     Console.WriteLine("Você é idoso");
// }

// Leia um número e informe se ele é positivo, negativo ou zero.
// Console.WriteLine("Entre com o seu número");
// double numero = double.Parse(Console.ReadLine());

// if (numero > 0)
// {
//     Console.WriteLine("O seu núemro escolhido é positivo");
// }
// else if (numero < 0)
// {
//     Console.WriteLine("O seu núemro escolhido é negativo");
// }
// else
// {
//     Console.WriteLine("O seu núemro escolhido é zero");
// }

// 3. Estruturas de Repetição (for / while)
// Mostre os números de 1 a 10 usando um laço.
// for (int i= 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

// Mostre os números pares de 1 a 50.
// for (int i = 1; i <= 50; i+= 2)
// {
//         Console.WriteLine(i);
// }

// Leia um número e mostre a tabuada dele.
// Console.WriteLine("Entre com o número desejado");
// double numero = double.Parse(Console.ReadLine());
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(numero + "x" + i + "=" + (numero * i));
// }

// Leia vários números até que o usuário digite 0 e mostre a soma de todos.
// int soma = 0;
// int n;
// do
// {
//     Console.WriteLine("Escreva um número (0 para sair)");
//     n = int.Parse(Console.ReadLine());
//     soma += n;
// }
// while (n != 0);
// Console.WriteLine("Soma total:" + soma);

// Leia 5 números e informe quantos são positivos.
