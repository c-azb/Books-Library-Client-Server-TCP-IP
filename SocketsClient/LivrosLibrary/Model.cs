using System;
using System.Collections.Generic;

namespace LivrosLibrary
{
    [Serializable]
    public class OperacaoRes
    {
        public bool success;
        public string msg;

        public void Print()
        {
            string status = "Status da operacao: " + (success ? "Sucesso." : "Falha.");
            Console.WriteLine($"\n\n{status}\nResultado: {msg}\n");
        }
    }

    [Serializable]
    public class CriarLivro_IN
    {
        public string tituloLivro;
        public string nomeAutor;
        public char ed;
        public int ano;

        public CriarLivro_IN(string tituloLivro, string nomeAutor, char ed, int ano)
        {
            this.tituloLivro = tituloLivro;
            this.nomeAutor = nomeAutor;
            this.ed = ed;
            this.ano = ano;
        }

        public override string ToString()
        {
            return $"Titulo do livro: {tituloLivro}\nNome do autor: {nomeAutor}\nEdicao: {ed}\nAno: {ano}";
        }
    }

    [Serializable]
    public class ConsultarPorAutorTitulo_IN
    {
        public string tituloLivro;
        public string nomeAutor;
    }

    [Serializable]
    public class ConsultarPorAutorTitulo_OUT
    {
        public List<CriarLivro_IN> livros;

        public ConsultarPorAutorTitulo_OUT()
        {
            livros = new List<CriarLivro_IN>();
        }

        public void Print()
        {
            Console.WriteLine("\n\n Livros encontrados:\n\n");

            if (livros.Count == 0) Console.WriteLine("Nenhum livro encontrado.\n\n");

            for (int i = 0; i < livros.Count; i++)
            {
                Console.WriteLine($"{i + 1}:\n{livros[i]}\n\n");
            }
        }
    }

    [Serializable]
    public class ConsultarPorAnoEdicao_IN
    {
        public char ed;
        public int ano;
    }

    [Serializable]
    public class ConsultarPorAnoEdicao_OUT
    {
        public List<string> titulosLivros;

        public ConsultarPorAnoEdicao_OUT()
        {
            titulosLivros = new List<string>();
        }

        public void Print()
        {
            Console.WriteLine("\n\n Livros encontrados:\n\n");

            if (titulosLivros.Count == 0) Console.WriteLine("Nenhum livro encontrado.\n\n");

            for (int i = 0; i < titulosLivros.Count; i++)
            {
                Console.WriteLine($"{i + 1} : Titulo do livro: {titulosLivros[i]}\n");
            }
        }
    }

    [Serializable]
    public class RemoverLivro_IN
    {
        public string tituloLivro;
    }

    [Serializable]
    public class AlterarLivro_IN
    {
        public string tituloLivroAtual;
        public string nomeAutorAtual;
        public char edAtual;
        public int anoAtual;

        public string tituloLivro;
        public string nomeAutor;
        public char ed;
        public int ano;

        public AlterarLivro_IN(string tituloLivroAtual, string nomeAutorAtual, char edAtual, int anoAtual, string tituloLivro, string nomeAutor, char ed, int ano)
        {
            this.tituloLivroAtual = tituloLivroAtual;
            this.nomeAutorAtual = nomeAutorAtual;
            this.edAtual = edAtual;
            this.anoAtual = anoAtual;
            this.tituloLivro = tituloLivro;
            this.nomeAutor = nomeAutor;
            this.ed = ed;
            this.ano = ano;
        }
    }

    [Serializable]
    public class PswConn_IN
    {
        public string psw;
    }

    [Serializable]
    public class DataTransfer
    {
        public FunctionID functionType;
        public object data;
    }

    public enum FunctionID
    {
        CRIAR_LIVRO,
        CONSULTAR_POR_AUTOR_TITULO,
        CONSULTAR_POR_ANO_EDICAO,
        REMOVER_LIVRO,
        ALTERAR_LIVRO,
        SAIR,
        PSW_DATA_BASE_CONN
    }
}
