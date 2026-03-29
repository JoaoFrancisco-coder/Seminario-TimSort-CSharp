using System;

// Arquivo: Program.cs
class Program
{
    static void Main()
    {
        // Instancia a nossa estrutura passando a capacidade máxima
        TimsortLista minhaLista = new TimsortLista(20);

        // Inserimos os elementos de forma desordenada
        minhaLista.Inserir(34);
        minhaLista.Inserir(7);
        minhaLista.Inserir(23);
        minhaLista.Inserir(32);
        minhaLista.Inserir(5);
        minhaLista.Inserir(62);
        minhaLista.Inserir(12);
        minhaLista.Inserir(2);

        Console.WriteLine("Lista Estática ANTES do Tim Sort:");
        minhaLista.Exibir();

        // Chamamos o método de ordenação
        minhaLista.Ordenar();

        Console.WriteLine("\nLista Estática DEPOIS do Tim Sort:");
        minhaLista.Exibir();

        // Comando para manter a tela do executável (.exe) aberta até você apertar Enter
        Console.WriteLine("\nPressione ENTER para encerrar...");
        Console.ReadLine();
    }
}