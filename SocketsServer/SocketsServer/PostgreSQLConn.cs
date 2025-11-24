using System;
using System.Collections.Generic;
using System.Text;
using LivrosLibrary;
using Npgsql;

namespace SocketsServer
{
    class PostgreSQLConn
    {
        private NpgsqlConnection conn;
        public bool OpenConn(string psw)
        {
            try
            {
                conn = new NpgsqlConnection($"Server=localhost;Port=5432;Uid=postgres;Psw={psw};Database=livros");
                conn.Open();
            }
            catch { return false; }
            return true;
        }

        public bool CloseConn()
        {
            try{ conn.Close(); }
            catch{ return false; }
            return true;
        }

        public OperacaoRes CriarLivro(CriarLivro_IN criarLivro)
        {
            try
            {
                StringBuilder sql = new StringBuilder();

                int codAutor = CheckAutor(criarLivro.nomeAutor);

                int codLivro = CheckLivro(criarLivro.tituloLivro);

                bool insertAutor = codAutor == -1;
                bool insertLivro = codLivro == -1;

                codAutor = insertAutor ? CodeGenerator("autor") : codAutor;

                codLivro = insertLivro ? CodeGenerator("livros") : codLivro;

                int codLivrosTemp = CodeGenerator("livrostemp");

                // sql.Append("begin;");
                if (insertAutor) sql.Append($"insert into autor values ({codAutor},'{criarLivro.nomeAutor}'); ");
                if(insertLivro) sql.Append($"insert into livros values ({codLivro}, '{criarLivro.tituloLivro}'); ");
                sql.Append($"insert into edicao values ({codLivro}, '{criarLivro.ed}', {criarLivro.ano});");
                if(insertAutor || insertLivro) sql.Append($"insert into livroautor values ({codLivro}, {codAutor});");
                sql.Append($"insert into livrostemp values ({codLivrosTemp}, '{criarLivro.tituloLivro}', '{criarLivro.nomeAutor}', '{criarLivro.ed}', {criarLivro.ano});");
                //sql.Append("commit;");

                RunNonQuerry(sql.ToString());

                return new OperacaoRes() { msg = "Livro inserido com sucesso.", success = true };
            }
            catch
            {
                return new OperacaoRes() { msg = "Nao foi possivel inserir o livro.", success = false };
            }
        }

        public OperacaoRes RemoverLivro(RemoverLivro_IN removerLivro_IN)
        {
            try
            {
                string codLivrosSql = "select l.codigo from livros l inner join edicao e on l.codigo = e.codigolivro " +
                "inner join livroautor la on la.codigolivro = l.codigo " +
                "inner join autor a on la.codigoautor = a.codigo and " +
                $"l.titulo = '{removerLivro_IN.tituloLivro}'; ";

                PrintOp(codLivrosSql);

                List<int> codLivros = new List<int>();

                NpgsqlCommand cmd = new NpgsqlCommand(codLivrosSql, conn);
                NpgsqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    codLivros.Add(int.Parse(dr["codigo"].ToString()));
                }

                cmd.Dispose();
                dr.Close();

                foreach (int cod in codLivros)
                {
                    RunNonQuerry($"delete from edicao where codigolivro = {cod};" +
                        $"delete from livroautor where codigolivro = {cod};");
                }

                RunNonQuerry($"delete from livros where titulo = '{removerLivro_IN.tituloLivro}'; " +
                    $"delete from livrostemp where titulo = '{removerLivro_IN.tituloLivro}'; ");

                return new OperacaoRes() { msg = "Livro removido com sucesso!!", success = true };
            }
            catch
            {
                return new OperacaoRes() { msg = "Erro ao remover o livro.", success = false };
            }
        }

        public ConsultarPorAutorTitulo_OUT ConsultarAutorTitulo(ConsultarPorAutorTitulo_IN consultar_IN)
        {
            try
            {
                ConsultarPorAutorTitulo_OUT consultarPorAutorTitulo_OUT = new ConsultarPorAutorTitulo_OUT();

                string sql = "select l.titulo,a.nome,e.numero,e.ano from livros l inner join edicao e on l.codigo = e.codigolivro " +
                    "inner join livroautor la on la.codigolivro = l.codigo inner join autor a on la.codigoautor = a.codigo " +
                    $"and a.nome like '%{consultar_IN.nomeAutor}%' and l.titulo like '%{consultar_IN.tituloLivro}%' " +
                    "order by l.titulo ASC; ";

                //string sql = $"select * from livrostemp where autor like '%{consultar_IN.nomeAutor}%' and titulo like '%{consultar_IN.tituloLivro}%'";

                PrintOp(sql);

                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    consultarPorAutorTitulo_OUT.livros.Add(new CriarLivro_IN(dr["titulo"].ToString(), dr["nome"].ToString(),
                        char.Parse(dr["numero"].ToString()), int.Parse(dr["ano"].ToString())));
                }

                cmd.Dispose();
                dr.Close();

                return consultarPorAutorTitulo_OUT;
            }
            catch { return null; }
        }

        public ConsultarPorAnoEdicao_OUT ConsultarAnoEd(ConsultarPorAnoEdicao_IN consultar_IN)
        {
            try
            {
                ConsultarPorAnoEdicao_OUT consultarPorAnoEdicao_OUT = new ConsultarPorAnoEdicao_OUT();

                string sql = "select l.titulo from livros l inner join edicao e on l.codigo = e.codigolivro " +
                    "inner join livroautor la on la.codigolivro = l.codigo inner join autor a on la.codigoautor = a.codigo and " +
                    $"e.numero = '{consultar_IN.ed}' and e.ano = {consultar_IN.ano} " +
                    "order by l.titulo ASC; ";

                //string sql = $"select * from livrostemp where ano = {consultar_IN.ano} and edicao = '{consultar_IN.ed}'";

                PrintOp(sql);

                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    consultarPorAnoEdicao_OUT.titulosLivros.Add(dr["titulo"].ToString());
                }

                cmd.Dispose();
                dr.Close();

                return consultarPorAnoEdicao_OUT;
            }
            catch { return null; }
        }

        public OperacaoRes AlterarLivro(AlterarLivro_IN alterarLivro_IN)
        {
            try
            {
                string sql = $"update autor set nome = '{alterarLivro_IN.nomeAutor}' where nome = '{alterarLivro_IN.nomeAutorAtual}';" +
                $"update livros set titulo = '{alterarLivro_IN.tituloLivro}' where titulo = '{alterarLivro_IN.tituloLivroAtual}';" +
                $"update edicao set numero = '{alterarLivro_IN.ed}', ano = {alterarLivro_IN.ano} where ano = {alterarLivro_IN.anoAtual} and numero = '{alterarLivro_IN.edAtual}';" +
                $"update livrostemp set titulo = '{alterarLivro_IN.tituloLivro}', autor = '{alterarLivro_IN.nomeAutor}', edicao = '{alterarLivro_IN.ed}', ano = {alterarLivro_IN.ano} " +
                $"where autor = '{alterarLivro_IN.nomeAutorAtual}' and titulo = '{alterarLivro_IN.tituloLivroAtual}' and edicao = '{alterarLivro_IN.edAtual}' and ano = {alterarLivro_IN.anoAtual}; ";

                RunNonQuerry(sql);

                return new OperacaoRes() { msg = "Livro alterado com sucesso!!", success = true };
            }
            catch
            {
                return new OperacaoRes() { msg = "Nao foi possivel alterar o livro.", success = false };
            }
        }

        private void RunNonQuerry(string sql)
        {
            PrintOp(sql);
            NpgsqlCommand cmd = new NpgsqlCommand(sql,conn);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }

/*
insert into pais(nombre, capital) values(@nombre, @capital) RETURNING id

replace id with your primary keyenter code here and use

Object res = query.ExecuteScalar();
long lastID = (long) commandObj.ExecuteScalar ()
Inside res you'll have the PK.
*/

        private int CodeGenerator(string table)
        {
            int code = 0;
            string sql = $"select max(codigo) from {table}";

            PrintOp(sql);

            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            
            if (dr.Read())
            {
                if (dr[0].ToString().Length != 0) code = Convert.ToInt32(dr[0]) + 1;
            }

            cmd.Dispose();
            dr.Close();

            return code;
        }



        private int CheckAutor(string nomeAutor)
        {
            int code = -1;
            string sql = $"select a.codigo from autor a where nome = '{nomeAutor}'";

            PrintOp(sql);

            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                code = int.Parse(dr["codigo"].ToString());
            }

            cmd.Dispose();
            dr.Close();

            return code;
        }
        private int CheckLivro(string tituloLivro)
        {
            int code = -1;
            string sql = $"select l.codigo from livros l where titulo = '{tituloLivro}'";

            PrintOp(sql);

            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                code = int.Parse(dr["codigo"].ToString());
            }

            cmd.Dispose();
            dr.Close();

            return code;
        }

        private void PrintOp(string sql)
        {
            Console.WriteLine($"Executando sql no banco de dados: {sql}");
        }

    }
}
