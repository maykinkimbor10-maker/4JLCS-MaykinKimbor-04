using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLCS_Maykinkimbor_04
{
    abstract class FiguraGeometrica
    {
        public abstract string Descripcion();
        public abstract double Area();
    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;

        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }

        public override string Descripcion()
        {
            return "Figura Geométrica: Cuadrilátero";
        }

        public override double Area()
        {
            return baseCuadrilatero * altura;
        }
    }

    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double altura;

        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }

        public override string Descripcion()
        {
            return "Figura Geométrica: Triángulo";
        }

        public override double Area()
        {
            return (baseTriangulo * altura) / 2;
        }
    }

    class Circulo : FiguraGeometrica
    {
        private double radio;

        public Circulo(double radio)
        {
            this.radio = radio;
        }

        public override string Descripcion()
        {
            return "Figura Geométrica: Círculo";
        }

        public override double Area()
        {
            return (radio * radio) * Math.PI;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione una Figura Geometrica");
            Console.WriteLine("1. Cuadrilátero");
            Console.WriteLine("2. Triángulo");
            Console.WriteLine("3. Círculo");
            Console.WriteLine("Ingrese un número entero del 1 al 3:");

            string input = Console.ReadLine();
            int opcion;

            if (!int.TryParse(input, out opcion))
            {
                Console.WriteLine("Error: Debes ingresar un número entero.");
                return;
            }

            FiguraGeometrica figura = null;

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingresa la base del Cuadrilátero:");
                    if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                    {
                        Console.WriteLine("Error: Entrada inválida para la base.");
                        return;
                    }

                    Console.WriteLine("Ingresa la altura del Cuadrilátero:");
                    if (!double.TryParse(Console.ReadLine(), out double altura))
                    {
                        Console.WriteLine("Error: Entrada inválida para la altura.");
                        return;
                    }

                    figura = new Cuadrilatero(baseCuadrilatero, altura);
                    break;

                case 2:
                    Console.WriteLine("Ingresa la base del Triángulo:");
                    if (!double.TryParse(Console.ReadLine(), out double baseTri))
                    {
                        Console.WriteLine("Error: Entrada inválida para la base.");
                        return;
                    }

                    Console.WriteLine("Ingresa la altura del Triángulo:");
                    if (!double.TryParse(Console.ReadLine(), out double alturaTri))
                    {
                        Console.WriteLine("Error: Entrada inválida para la altura.");
                        return;
                    }

                    figura = new Triangulo(baseTri, alturaTri);
                    break;

                case 3:
                    Console.WriteLine("Ingresa el radio del Círculo:");
                    if (!double.TryParse(Console.ReadLine(), out double radio))
                    {
                        Console.WriteLine("Error: Entrada inválida para el radio.");
                        return;
                    }

                    figura = new Circulo(radio);
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }

            Console.WriteLine(figura.Descripcion());
            Console.WriteLine($"El área es: {figura.Area():F2}");

            Console.ReadKey();
        }
    }
}
