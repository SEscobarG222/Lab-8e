using System;

namespace AnalisisNotas
{
    class Program
    {
        static void Main(string[] args)
        {
            double sumaNotas = 0, nota, promedio;
            int aprobados = 0, reprobados = 0;

            Console.WriteLine("--- Analisis de Notas de 10 Estudiantes ---");

            for (int i = 1; i <= 10; i++)
            {
                Console.Write("Ingrese la nota " + i + ": ");

                if (double.TryParse(Console.ReadLine(), out nota))
                {
                    sumaNotas += nota;

                    if (nota >= 61)
                    {
                        aprobados++;
                    }
                    else
                    {
                        reprobados++;
                    }
                }
                else
                {
                    sumaNotas += 0;
                    reprobados++;
                }
            }

            promedio = sumaNotas / 10;

            Console.WriteLine("Promedio: " + promedio.ToString("F2"));
            Console.WriteLine("Aprobados: " + aprobados);
            Console.WriteLine("Reprobados: " + reprobados);
            Console.WriteLine("Presione una tecla...");
            Console.ReadKey();
        }
    }
}