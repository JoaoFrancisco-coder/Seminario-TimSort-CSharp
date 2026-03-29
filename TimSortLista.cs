using System;

// Arquivo: TimsortLista.cs
public class TimsortLista
{
    // O array interno que vai guardar os dados da lista
    private int[] elementos;

    // Controla quantos elementos realmente existem na lista no momento
    private int quantidade;

    // Tamanho do bloco para o Tim Sort
    private const int RUN = 4;

    // Construtor: define o tamanho máximo da lista quando ela for criada
    public TimsortLista(int capacidadeMaxima)
    {
        elementos = new int[capacidadeMaxima];
        quantidade = 0;
    }

    // Método para Inserir no final da lista
    public void Inserir(int valor)
    {
        if (quantidade < elementos.Length)
        {
            elementos[quantidade] = valor;
            quantidade++;
        }
        else
        {
            Console.WriteLine("Erro: A lista estática está cheia!");
        }
    }

    // Método para Mostrar os dados
    public void Exibir()
    {
        for (int i = 0; i < quantidade; i++)
        {
            Console.Write(elementos[i] + " ");
        }
        Console.WriteLine();
    }

    // --- INÍCIO DA LÓGICA DO TIM SORT ---

    // 1. Insertion Sort 
    private void InsertionSort(int left, int right)
    {
        for (int i = left + 1; i <= right; i++)
        {
            int temp = elementos[i];
            int j = i - 1;

            while (j >= left && elementos[j] > temp)
            {
                elementos[j + 1] = elementos[j];
                j--;
            }
            elementos[j + 1] = temp;
        }
    }

    // 2. Merge (Intercalação)
    private void Merge(int l, int m, int r)
    {
        int len1 = m - l + 1;
        int len2 = r - m;

        int[] leftArr = new int[len1];
        int[] rightArr = new int[len2];

        for (int x = 0; x < len1; x++) leftArr[x] = elementos[l + x];
        for (int x = 0; x < len2; x++) rightArr[x] = elementos[m + 1 + x];

        int i = 0, j = 0, k = l;

        while (i < len1 && j < len2)
        {
            if (leftArr[i] <= rightArr[j])
            {
                elementos[k] = leftArr[i];
                i++;
            }
            else
            {
                elementos[k] = rightArr[j];
                j++;
            }
            k++;
        }

        while (i < len1)
        {
            elementos[k] = leftArr[i];
            k++; i++;
        }

        while (j < len2)
        {
            elementos[k] = rightArr[j];
            k++; j++;
        }
    }

    // 3. Método principal de ordenação
    public void Ordenar()
    {
        if (quantidade <= 1) return;

        for (int i = 0; i < quantidade; i += RUN)
        {
            InsertionSort(i, Math.Min((i + RUN - 1), (quantidade - 1)));
        }

        for (int size = RUN; size < quantidade; size = 2 * size)
        {
            for (int left = 0; left < quantidade; left += 2 * size)
            {
                int mid = left + size - 1;
                int right = Math.Min((left + 2 * size - 1), (quantidade - 1));

                if (mid < right)
                {
                    Merge(left, mid, right);
                }
            }
        }
    }
}