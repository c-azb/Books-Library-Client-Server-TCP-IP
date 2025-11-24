using System;
using LivrosLibrary;

namespace SocketsClient
{
    class Menu
    {
        public static bool PswMenu()
        {
            Console.WriteLine("Digite a senha do banco de dados: ");
            OperacaoRes operacaoRes = ProcessData.ProcessDBpsw(Console.ReadLine());
            if (operacaoRes == null) { Console.WriteLine("Fail to connect to the database"); return false; }
            else Console.WriteLine(operacaoRes.msg);
            return operacaoRes.success;
        }

        public static bool PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("1- Criar livro.");
            Console.WriteLine("2- Consultar livros por autor e titulo.");
            Console.WriteLine("3- Consultar livros por ano e edicao.");
            Console.WriteLine("4- Remover livro.");
            Console.WriteLine("5- Alterar livro.");
            Console.WriteLine("6- Sair.");
            Console.WriteLine("Digite uma opcao: ");
            return SubMenu(ReadInt());
        }

        private static bool SubMenu(int option)
        {
            Console.Clear();

            if (option == 1) Op1SubMenu();
            else if (option == 2) Op2SubMenu();
            else if (option == 3) Op3SubMenu();
            else if (option == 4) Op4SubMenu();
            else if (option == 5) Op5SubMenu();
            else if (option == 6) { Op6SubMenu();  return false; }
            else Console.WriteLine("Opcao invalida...");

            RequestEnter();

            return true;
        }

        private static void Op1SubMenu()
        {
            string tituloLivro, nomeAutor;
            char ed;
            int ano;

            Console.WriteLine("Digite o titulo do livro: ");
            tituloLivro = Console.ReadLine();
            Console.WriteLine("Digite o nome do autor: ");
            nomeAutor = Console.ReadLine();
            Console.WriteLine("Digite o ano do livro: ");
            ano = ReadInt();
            Console.WriteLine("Digite a edicao do livro: ");
            ed = ReadChar();

            PrintResult(ProcessData.CriarLivroOp(tituloLivro, nomeAutor, ed, ano));
        }

        private static void Op2SubMenu()
        {
            string tituloLivro, nomeAutor;

            Console.WriteLine("Digite o titulo do livro: ");
            tituloLivro = Console.ReadLine();
            Console.WriteLine("Digite o nome do autor: ");
            nomeAutor = Console.ReadLine();

            PrintResult(ProcessData.ConsultarAutorTitOp(tituloLivro, nomeAutor));
        }

        private static void Op3SubMenu()
        {
            char ed;
            int ano;

            Console.WriteLine("Digite o ano do livro: ");
            ano = ReadInt();
            Console.WriteLine("Digite a edicao do livro: ");
            ed = ReadChar();

            PrintResult(ProcessData.ConsultarAnoEdOp(ano, ed));
        }

        private static void Op4SubMenu()
        {
            string tituloLivro;
            Console.WriteLine("Digite o titulo do livro: ");
            tituloLivro = Console.ReadLine();

            PrintResult(ProcessData.RemoverLivroOp(tituloLivro));
        }

        private static void Op5SubMenu()
        {
            string tituloLivro, nomeAutor, antigoTituloLivro, antigoNomeAutor;
            char ed, edAntigo;
            int ano, anoAntigo;

            Console.WriteLine("Digite o titulo do livro: ");
            antigoTituloLivro = Console.ReadLine();
            Console.WriteLine("Digite o nome do autor: ");
            antigoNomeAutor = Console.ReadLine();
            Console.WriteLine("Digite a edicao do livro: ");
            edAntigo = ReadChar();
            Console.WriteLine("Digite o ano do livro: ");
            anoAntigo = ReadInt();

            Console.WriteLine("Digite o novo titulo do livro: ");
            tituloLivro = Console.ReadLine();
            Console.WriteLine("Digite o novo nome do autor: ");
            nomeAutor = Console.ReadLine();
            Console.WriteLine("Digite o novo ano do livro: ");
            ano = ReadInt();
            Console.WriteLine("Digite a nova edicao do livro: ");
            ed = ReadChar();

            PrintResult(ProcessData.AlterarLivro(tituloLivro, nomeAutor, antigoTituloLivro, antigoNomeAutor, ed, ano, edAntigo, anoAntigo));
        }

        private static void Op6SubMenu()
        {
            ProcessData.DisconnectOp();
            Console.WriteLine("Cliente desconectado");
        }

        private static int ReadInt()
        {
            do
            {
                try
                {
                    return int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Numero em formato incorreto, digite novamente...");
                }
            } while (true);
        }

        private static char ReadChar()
        {
            do
            {
                try
                {
                    return char.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Caractere em formato incorreto, digite novamente...");
                }
            } while (true);
        }

        private static void RequestEnter()
        {
            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }

        private static void PrintResult(object result)
        {
            if(result is OperacaoRes)
            {
                OperacaoRes op = (OperacaoRes)result;
                op.Print();
            }
            else if(result is ConsultarPorAnoEdicao_OUT)
            {
                ConsultarPorAnoEdicao_OUT op = (ConsultarPorAnoEdicao_OUT)result;
                op.Print();
            }
            else if(result is ConsultarPorAutorTitulo_OUT)
            {
                ConsultarPorAutorTitulo_OUT op = (ConsultarPorAutorTitulo_OUT)result;
                op.Print();
            }
            else
            {
                Console.WriteLine("Resultado desconhecido");
            }
        }
    }
}
