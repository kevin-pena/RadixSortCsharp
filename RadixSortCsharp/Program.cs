using System;
using System.Linq;

public static class RadixSortAlgorithm
{
    // Método auxiliar (privado) - No tiene salidas de consola.
    private static void CountingSort(int[] arr, int exp)
    {
        int n = arr.Length;
        int[] output = new int[n];
        int[] count = new int[10];

        // 1. Conteo de ocurrencias
        for (int i = 0; i < n; i++)
        {
            int digit = (arr[i] / exp) % 10;
            count[digit]++;
        }

        // 2. Conteo acumulado
        for (int i = 1; i < 10; i++)
        {
            count[i] += count[i - 1];
        }

        // 3. Construir el array de salida (estable)
        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (arr[i] / exp) % 10;
            output[count[digit] - 1] = arr[i];
            count[digit]--;
        }

        // 4. Copiar la salida al array de entrada (modifica el original)
        for (int i = 0; i < n; i++)
        {
            arr[i] = output[i];
        }
    }
    // Modifica el array 'arr' directamente.
    public static void RadixSort(int[] arr)
    {
        if (arr == null || arr.Length == 0)
            return;

        int max1 = arr.Max();
        int exp = 1;

        while (max1 / exp >= 1)
        {
            CountingSort(arr, exp);
            exp *= 10;
        }
    }
}

public class Program
{
    public static void Main()
    {
        int[] miArray = new int[] { 170, 45, 75, 90, 802, 24, 2, 66 };

        Console.WriteLine($"Array Original: [{string.Join(", ", miArray)}]");

        //LLAMADA A LA FUNCIÓN DE ORDENAMIENTO
        // La función RadixSort ordena 'miArray' internamente.
        RadixSortAlgorithm.RadixSort(miArray);

        Console.WriteLine($"Array Ordenado: [{string.Join(", ", miArray)}]");
    }
}