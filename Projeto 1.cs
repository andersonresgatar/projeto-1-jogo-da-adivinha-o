
// Projeto 1: JOGO DA ADIVINHAÇÃO

using System;

// Dados do jogador

Console.Write("Olá jogador, qual o seu nome? ");
string nome = Console.ReadLine();

Console.WriteLine($"{nome}, seja bem-vindo ao JOGO DA ADIVINHAÇÃO.");
Console.WriteLine("Está preparado? Digite s = Sim ou n = Não");

string resposta = Console.ReadLine().ToLower();

// Início do jogo

if (resposta == "s")
{
    string comando = "s";

    while (comando == "s")
    {
        int secreto = Random.Shared.Next(1, 11);
        int pontos = 0;

        Console.WriteLine("Boa sorte! Você terá 3 tentativas para acertar um número de 1 a 10.");

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Tentativa {i} de 3");

            Console.Write("Qual é o seu palpite? ");
            int palpite = int.Parse(Console.ReadLine());

            if (palpite == secreto)
            {
                Console.WriteLine("VOCÊ ACERTOU!");
                pontos = 1;
                break;
            }
            else if (palpite < secreto)
            {
                Console.WriteLine("O número secreto é MAIOR!");
            }
            else
            {
                Console.WriteLine("O número secreto é MENOR!");
            }
        }

        if (pontos == 0)
        {
            Console.WriteLine("Que pena! Você perdeu!");
            Console.WriteLine($"O número secreto era {secreto}.");
        }

        // Jogar novamente

        Console.WriteLine($"{nome}, você gostaria de jogar novamente?");
        Console.WriteLine("Digite s = Sim ou n = Não");

        comando = Console.ReadLine().ToLower();
    }
    
    Console.WriteLine("Que pena! Até a próxima!");
}

else if (resposta == "n")
{
    Console.WriteLine("Que pena! Até a próxima!");
}