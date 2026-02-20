
// Nombre: Xavier Andres Alcerro Alcerro 
// Numero de cuenta: 20221930056

using System;
using System.Collections.Generic;
using System.Linq;

namespace RegistroX
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public double Nota { get; set; }

        public Alumno(string nombre, string apellido, DateTime fechaNacimiento, double nota)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            Nota = nota;
        }

        public override string ToString()
        {
            return $"Alumno: {Nombre} {Apellido} | Fecha Nacimiento: {FechaNacimiento:dd/MM/yyyy} | Nota: {Nota:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TRABAJO EN CLASE\n");

            List<Alumno> alumnos = new List<Alumno>();

            alumnos.Add(new Alumno("Juan Orlando", "Hernández", new DateTime(1968, 10, 28), 5.5));
            alumnos.Add(new Alumno("Xiomara", "Castro", new DateTime(1959, 9, 30), 1.0));
            alumnos.Add(new Alumno("Salvador", "Nasralla", new DateTime(1953, 1, 30), 7.5));
            alumnos.Add(new Alumno("Elmer", "Canales", new DateTime(1990, 5, 15), 10.0));
            alumnos.Add(new Alumno("David", "Suazo", new DateTime(1979, 11, 5), 9.5));
            alumnos.Add(new Alumno("Carlos", "Pavón", new DateTime(1973, 10, 9), 9.0));
            alumnos.Add(new Alumno("Pepe", "Lobo", new DateTime(1947, 12, 25), 6.0));
            alumnos.Add(new Alumno("Rixi", "Moncada", new DateTime(1970, 4, 12), 7.0));

            Console.WriteLine("=== LISTA COMPLETA DE ALUMNOS HONDUREÑOS ===");
            Console.WriteLine("(Nombres de presidentes, futbolistas y personajes de memes)\n");

            int contador = 1;
            foreach (var alumno in alumnos)
            {
                Console.WriteLine($"{contador}. {alumno.ToString()}");
                contador++;
            }

            string apellidoFiltro = "Hernández";
            var alumnosPorApellido = alumnos.Where(a => a.Apellido.Equals(apellidoFiltro, StringComparison.OrdinalIgnoreCase)).ToList();

            Console.WriteLine($"\n=== FILTRO POR APELLIDO: {apellidoFiltro} ===");
            if (alumnosPorApellido.Count == 0)
            {
                Console.WriteLine($"No se encontraron alumnos con el apellido {apellidoFiltro}");
            }
            else
            {
                foreach (var alumno in alumnosPorApellido)
                {
                    Console.WriteLine($"✓ {alumno.ToString()}");
                }
            }

            DateTime fechaFiltro = new DateTime(1979, 11, 5);
            var alumnosPorFecha = alumnos.Where(a => a.FechaNacimiento.Date == fechaFiltro.Date).ToList();

            Console.WriteLine($"\n=== FILTRO POR FECHA DE NACIMIENTO: {fechaFiltro:dd/MM/yyyy} (Cumpleaños de David Suazo) ===");
            if (alumnosPorFecha.Count == 0)
            {
                Console.WriteLine($"No se encontraron alumnos nacidos el {fechaFiltro:dd/MM/yyyy}");
            }
            else
            {
                foreach (var alumno in alumnosPorFecha)
                {
                    Console.WriteLine($"✓ {alumno.ToString()}");
                }
            }

            double notaFiltro = 10.0;
            var alumnosPorNota = alumnos.Where(a => a.Nota == notaFiltro).ToList();

            Console.WriteLine($"\n=== FILTRO POR NOTA: {notaFiltro} (La nota de Elmer 'Mazinger' Canales) ===");
            if (alumnosPorNota.Count == 0)
            {
                Console.WriteLine($"No se encontraron alumnos con nota {notaFiltro}");
            }
            else
            {
                foreach (var alumno in alumnosPorNota)
                {
                    Console.WriteLine($"✓ {alumno.ToString()} ⭐");
                }
            }

            double promedio = alumnos.Average(a => a.Nota);

            Console.WriteLine($"\n PROMEDIO DE NOTAS DE LA CLASE ");
            Console.WriteLine($"El promedio de notas de toda la clase es: {promedio:F2}");

            Console.WriteLine($"\n ESTADÍSTICAS DE LA CLASE HONDUREÑA ");

            var mejorAlumno = alumnos.OrderByDescending(a => a.Nota).First();
            var peorAlumno = alumnos.OrderBy(a => a.Nota).First();

            Console.WriteLine($" Mejor alumno: {mejorAlumno.Nombre} {mejorAlumno.Apellido} con nota {mejorAlumno.Nota:F2}");
            Console.WriteLine($" Alumno con nota más baja: {peorAlumno.Nombre} {peorAlumno.Apellido} con nota {peorAlumno.Nota:F2}");
            Console.WriteLine($" Nota más alta: {alumnos.Max(a => a.Nota):F2}");
            Console.WriteLine($" Nota más baja: {alumnos.Min(a => a.Nota):F2}");
            Console.WriteLine($" Total de alumnos: {alumnos.Count}");

            Console.WriteLine($"\n=== RANKING DE ALUMNOS (MEJOR A PEOR NOTA) ===");
            var ranking = alumnos.OrderByDescending(a => a.Nota).ToList();

            for (int i = 0; i < ranking.Count; i++)
            {
                string medalla = i == 0 ? "ORO" : i == 1 ? "PLATA" : i == 2 ? "BRONCE" : "  ";
                Console.WriteLine($"{medalla} #{i + 1}: {ranking[i].Nombre} {ranking[i].Apellido} - Nota: {ranking[i].Nota:F2}");
            }

            Console.WriteLine($"\n=== DATOS CURIOSOS ===");
            Console.WriteLine($" El alumno con nombre de expresidente: Juan Orlando Hernández");
            Console.WriteLine($" La alumna presidenta actual: Xiomara Castro");
            Console.WriteLine($" El alumno meme: Elmer 'Mazinger' Canales");
            Console.WriteLine($" Alumnos futbolistas: David Suazo y Carlos Pavón");

            Console.WriteLine("\n¡Esto es Honduras, WEEEEEPAAAAA!");
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
