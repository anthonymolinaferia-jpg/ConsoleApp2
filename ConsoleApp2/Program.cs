using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[]args)
        {
            int filas, columnas;

            
            do
            {
                Console.Write("Ingrese el número de filas (mínimo 3): ");
                filas = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el número de columnas (mínimo 3): ");
                columnas = int.Parse(Console.ReadLine());

                if (filas < 3 || columnas < 3)
                {
                    Console.WriteLine("ERROR: La matriz debe ser mínimo de 3x3.\n");
                }

            } while (filas < 3 || columnas < 3);

            int[,] matriz = new int[filas, columnas];

            
            Console.WriteLine("\nIngrese los valores de la matriz:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Elemento[{i},{j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }

            
            Console.WriteLine("\nMATRIZ COMPLETA:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }

            
            int positivos = 0, negativos = 0, ceros = 0;
            int suma = 0;

            
            int menor = matriz[0, 0];
            int filaMenor = 0;
            int columnaMenor = 0;

           
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    int valor = matriz[i, j];
                    suma += valor;

                    if (valor > 0) positivos++;
                    else if (valor < 0) negativos++;
                    else ceros++;

                    if (valor < menor)
                    {
                        menor = valor;
                        filaMenor = i;
                        columnaMenor = j;
                    }
                }
            }

            
            Console.WriteLine("\nRESULTADOS:");
            Console.WriteLine($"Cantidad de positivos: {positivos}");
            Console.WriteLine($"Cantidad de negativos: {negativos}");
            Console.WriteLine($"Cantidad de ceros: {ceros}");

            double promedio = (double)suma / (filas * columnas);
            Console.WriteLine($"Promedio de todos los elementos: {promedio:F2}");

            Console.WriteLine($"Número menor de toda la matriz: {menor}");
            Console.WriteLine($"Posición del menor -> Fila: {filaMenor}, Columna: {columnaMenor}");
        }
    }
}
    

