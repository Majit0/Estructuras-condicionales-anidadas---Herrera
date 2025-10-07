internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ejercicio 1");

        int num1;
        int num2;
        int num3;
        int mayor;

        Console.WriteLine("Ingrese tres numeros");
        num1 = Convert.ToInt32(Console.ReadLine());
        num2 = Convert.ToInt32(Console.ReadLine());
        num3 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2 && num1 > num3)
        {
            mayor = num1;
        }
        else if (num2 > num1 && num2 > num3)
        {
            mayor = num2;
        }
        else
        {
            mayor = num3;
        }

        Console.WriteLine("El numero mayor es: " + mayor);

        Console.WriteLine("Ejercicio 2");

        int num;

        Console.WriteLine("Ingrese un numero");
        num = Convert.ToInt32(Console.ReadLine());


        if (num > 0)
        {

            Console.WriteLine("El numero " + num + " es positivo");

        }
        else if (num == 0)
        {

            Console.WriteLine("El numero " + num + " es nulo");

        }
        else { Console.WriteLine("El numero " + num + " es negativo"); }

        Console.WriteLine("Ejercicio 3");

        int nume;

        Console.WriteLine("Ingrese un numero entero del 1 al 999");
        nume = Convert.ToInt32(Console.ReadLine());

        if (nume >= 1 && nume <= 9)
        {

            Console.WriteLine(nume + " es un numero de una cifra");

        }
        else if (nume >= 10 && nume <= 99)
        {

            Console.WriteLine(nume + " es un numero de dos cifras");

        }
        else if (nume >= 100 && nume <= 999)
        {

            Console.WriteLine(nume + " es un numero de tres cifras");

        }
        else
        {
            Console.WriteLine("Error: Este numero no tiene mas de tres cifras");
        }

        Console.WriteLine("Ejercicio 4");

        float cantPre;
        float cantCorrec;
        float porc;

        Console.WriteLine("Ingrese la cantidad de preguntas realizadas");
        cantPre = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad de preguntas contestadas correctamente");
        cantCorrec = Convert.ToSingle(Console.ReadLine());

        if (cantPre == 0)
        {

            Console.WriteLine("Error: la cantidad total de preguntas debe ser mayor que 0");

        }

        porc = ((cantCorrec / cantPre) * 100);

        if (porc >= 90)
        {

            Console.WriteLine("Nivel Maximo: " + porc + "%");

        }else if (porc >= 75 && porc < 90)
        {

            Console.WriteLine("Nivel Medio: " + porc + "%");

        }else if (porc >= 50 && porc < 75)
        {

            Console.WriteLine("Nivel Regular: " + porc + "%");

        }
        else
        {
            Console.WriteLine("Fuera de Nivel: " + porc + "%");
        }

    }
}