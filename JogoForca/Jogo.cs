using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace JogoForca
{
    //      Nosso próximo desafio é desenvolver um jogo de forca.O computador escolherá, de maneira aleatória,
    //      uma palavra entre várias possibilidades*, e o jogador deve chutar, letra por letra, até adivinhá-la.
    //      Se o jogador chutar 5 letras erradas, ele perde.
    //      Para iniciar o jogo, a palavra deve ser selecionada de forma aleatória dentre estas opções abaixo:

    internal class Jogo
    {

        static string escolhePalavra(string[] listaPalavras)
        {
            Random rdn = new Random();
            return listaPalavras[rdn.Next(listaPalavras.Length)];
        }
        static char[] passaPalavraChar(string palavra)
        {
            return palavra.ToCharArray();
        }

        static void imprimeForca(int erros)
        {
            switch (erros)
            {
                case 0:
                    imprimeForcaUm();
                    break;

                case 1:
                    imprimeForcaDois();
                    break;

                case 2:
                    imprimeForcaTres();
                    break;

                case 3:
                    imprimeForcaQuatro();
                    break;

                case 4:
                    imprimeForcaCinco();
                    break;

                case 5:
                    imprimeForcaSeis();
                    break;

                case 7:
                    imprimeForcaSete();
                    break;

                default:
                    imprimeForcaSete();
                    break;

            }
        }
        static void imprimeForcaUm()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaDois()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaTres()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " |       x\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaQuatro()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " |      /x\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaCinco()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " |      /x\\\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaSeis()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " |      /x\\\n" +
                " |      /\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }
        static void imprimeForcaSete()
        {
            Console.WriteLine("" +
                " ---------\n" +
                " |/      |\n" +
                " |       O\n" +
                " |      /x\\\n" +
                " |      / \\\n" +
                " | \n" +
                " | \n" +
                " | \n" +
                "_|_____ \n\n");
        }

        static char[] inicializaChar(int tamanho)
        {
            char[] vetorChar = new char[tamanho];

            for (int i = 0; i < tamanho; i++)
            {
                vetorChar[i] = '_';
            }
            return vetorChar;
        }
        static void imprimeLetrasCertas(char[] chars)
        {
            foreach (char c in chars)
            {
                Console.Write(c);
            }
        }

        static bool verificaVetores(char[] v1, char[] v2)
        {
            int cont = 0;
            for (int i = 0; i < v1.Length; i++)
            {
                if (v1[i] == v2[i])
                {
                    cont++;
                }
            }

            if (cont == v1.Length)
            {
                return true;
            } else
            {
                return false;
            }
        }

        static void Main(string[] args)
        {
            int contador = 0;
            int erros = 0;
            bool isPlaying = true;
            string[] listaPalavras = 
                ["ABACATE", "ABACAXI", "ACEROLA", "AÇAÍ", "ARAÇA", "ABACATE", "BACABA", "BACURI", "BANANA", "CAJÁ",
                "CAJÚ", "CARAMBOLA", "CUPUAÇU", "GRAVIOLA", "GOIABA", "JABUTICABA", "JENIPAPO", "MAÇÃ", "MANGABA",
                "MANGA", "MARACUJÁ", "MURICI", "PEQUI", "PITANGA", "PITAYA", "SAPOTI", "TANGERINA", "UMBU", "UVA", "UVAIA"];

            char[] letrasTentadas = new char[26];

            string palavra = escolhePalavra(listaPalavras);

            char[] vetorPalavra = passaPalavraChar(palavra);

            char[] letrasAcertadas = inicializaChar(palavra.Length);


            while (isPlaying)
            {
                bool pular = false;

                imprimeForca(erros);

                imprimeLetrasCertas(letrasAcertadas);
                Console.WriteLine("\n\nDigite uma letra ");
                char input = char.ToUpper(Convert.ToChar(Console.ReadLine()));

                foreach (char c in letrasTentadas)
                {
                    if (c == input)
                    {
                        Console.Clear();
                        Console.WriteLine("Você já tentou essa letra! \n\n");
                        pular = true;
                    }
                }
                if (pular) { continue; }


                for (int i = 0; i < vetorPalavra.Length; i++)
                {
                    if (vetorPalavra[i] == input)
                    {
                        letrasAcertadas[i] = input;
                        letrasTentadas[contador] = input;
                        contador++;
                        pular = true;
                        Console.Clear();
                    }
                }
                if (verificaVetores(vetorPalavra, letrasAcertadas))
                {
                    Console.WriteLine("Parabéns, você ganhou! ");
                    isPlaying = false;
                }
                if (pular) { continue; }


                if (!pular)
                {
                    letrasTentadas[contador] = input;
                    contador++;
                    erros++;
                }
                

                Console.Clear();

                if (erros > 5)
                {
                    Console.WriteLine("Fim de jogo! ");

                    imprimeForca(erros);

                    isPlaying = false;
                }
            }

        }
    }
}
