//1. Clase Base: Ave


using System;

namespace ZoologicoProyecto
{
    // Clase principal (Superclase) [4]
    public class Ave
    {
        // Atributo heredable [3]
        public string Nombre { get; set; }

        public Ave(string nombre)
        {
            Nombre = nombre;
        }

        // Métodos 'virtual' permiten que las clases derivadas los modifiquen [2]
        public virtual void Moverse()
        {
            Console.WriteLine($"{Nombre} se mueve de forma genérica.");
        }

        public virtual void EmitirSonido()
        {
            Console.WriteLine($"{Nombre} emite un sonido base.");
        }
    }
}

//2. Clases Polimórficas (Derivadas)

namespace ZoologicoProyecto
{
    // Clase que hereda de Ave [2]
    public class Aguila : Ave
    {
        public Aguila(string nombre) : base(nombre) { }

        // Modificación del método usando 'override' [2]
        public override void Moverse()
        {
            Console.WriteLine($"{Nombre} vuela majestuosamente a gran altura.");
        }

        public override void EmitirSonido()
        {
            Console.WriteLine($"{Nombre} lanza un chillido agudo.");
        }
    }

    public class Pinguino : Ave
    {
        public Pinguino(string nombre) : base(nombre) { }

        // Los pingüinos no vuelan, por lo que modificamos el comportamiento [2]
        public override void Moverse()
        {
            Console.WriteLine($"{Nombre} no vuela, pero nada velozmente en el agua.");
        }

        public override void EmitirSonido()
        {
            Console.WriteLine($"{Nombre} emite un graznido ruidoso.");
        }
    }
}

// 3. Clase Principal y Demostración

namespace ZoologicoProyecto
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creamos una colección de aves (intercambiabilidad) [1]
            Ave[] misAves = new Ave[]
            {
                new Aguila("Águila Real"),
                new Pinguino("Pingüino Emperador")
            };

            Console.WriteLine("--- Demostración de Polimorfismo ---");
            foreach (Ave ave in misAves)
            {
                // Se invoca la versión modificada de cada clase [2]
                ave.Moverse();
                ave.EmitirSonido();
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}