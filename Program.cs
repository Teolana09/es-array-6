using System.Security.Cryptography;

namespace es_array_casa
{
    internal class Program
    {
        static void Main(string[] args)
        {//primo esercizio con array
            int[] num = { 1, 2, 3, 4, 5 };

            for (int i = num.Length - 1; i >= 0; i--)
            {

                Console.WriteLine($"[{i}]");
            }
            Console.WriteLine("--------------");
            //secondo esercizio con array
            int[] num2 = { 1, 2, 3, 4, 5, };

            for (int i = 0; i < num2.Length; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(num2[i]);
                }

            }
            Console.WriteLine("--------------");
            //terzo esercizio con array
            int[] num3 = { 1, 2, 3, 4, 5, };

            for (int i = 0; i < num3.Length; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine(num3[i]);
                }

            }
            Console.WriteLine("--------------");
            //quarto esercizio con array con input utente
            int n = 5;
            int[] numeri;
            numeri = new int[n];
            int contP = 0;
            int contD = 0;
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("inserisci un numero");
                numeri[i] = Convert.ToInt32(Console.ReadLine());
                if (i % 2 == 0)
                {
                    contP++;
                }
                if (i % 2 != 0)
                {
                    contD++;
                }
            }
            Console.WriteLine("numeri in posizione pari: " + contP);
            Console.WriteLine("numeri in posizione dispari: " + contD);
            Console.WriteLine("--------------");
            //quinto esercizio con array con input utente
            int n1 = 5;
            int[] num4;
            num4 = new int[n1];
            int contMax = 0, contMin = 100000, media;

            for (int i = 0; i < n1; i++)
            {
                Console.WriteLine("inserisci un numero");
                num4[i] = Convert.ToInt32(Console.ReadLine());
                if (num4[i] > contMax)
                {
                    contMax = num4[i];
                }
                if (num4[i] < contMin)
                {
                    contMin = num4[i];
                }

            }
            media = (contMax + contMin) / 2;
            Console.WriteLine("il numero massimo è: " + contMax);
            Console.WriteLine("il numero minimo è: " + contMin);
            Console.WriteLine("la media tra massimo e minimo è: " + media);
            Console.WriteLine("--------------");
            //sesto esercizio con array con input utente

            int[] num6 = { 1, 2, 3, 4, 5 };
            int contm = 0, contmin = 0;

            //creazione array per numeri maggiori e minori di x


            Console.WriteLine("inserisci un numero che sta per x ");
            int x = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < num6.Length; i++)
            {
                //conteggio numeri maggiori e minori di x
                if (num6[i] >= x)
                {

                    contm++;
                }
                else if (num6[i] < x)
                {
                    contmin++;

                }
            }
            int[] num6m = new int[contm];
            int[] num6min = new int[contmin];
            int indexm = 0;
            int indexmin = 0;
            for (int i = 0; i < num6.Length; i++)
            {
                if (num6[i] >= x)
                {
                    num6m[indexm] = num6[i];
                    indexm++;
                }
                else if (num6[i] < x)
                {
                    num6min[indexmin] = num6[i];
                    indexmin++;
                }
            }
            for (int i = 0; i <= num6m.Length; i++)
            {
                Console.WriteLine("i numeri maggiori o uguali a x sono: " + num6m[i]);

            }
            for (int i = 0; i <= num6min.Length; i++)
            {
                Console.WriteLine("i numeri minori di x sono: " + num6min[i]);

            }
            
        }
    }
}
