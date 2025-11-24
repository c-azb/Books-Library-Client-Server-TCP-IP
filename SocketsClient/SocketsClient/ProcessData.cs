
using LivrosLibrary;

namespace SocketsClient
{
    class ProcessData
    {
        public static OperacaoRes ProcessDBpsw(string psw)
        {
            PswConn_IN pswConn_IN = new PswConn_IN() { psw = psw };
            DataTransfer dataTransfer_OUT = ProcessDataTransfer(pswConn_IN, FunctionID.PSW_DATA_BASE_CONN);
            if (dataTransfer_OUT == null) return null;
            return (OperacaoRes)dataTransfer_OUT.data;
        }

        public static void DisconnectOp()
        {
            DataTransfer dataTransfer = new DataTransfer() { functionType = FunctionID.SAIR, data = null };
            ClientConn.GetConn.SendData(dataTransfer);
            ClientConn.GetConn.CloseConnection();
        }

        public static OperacaoRes CriarLivroOp(string tituloLivro, string nomeAutor,char ed,int ano)
        {
            CriarLivro_IN criarLivro_IN = new CriarLivro_IN(tituloLivro,nomeAutor,ed,ano);
            DataTransfer dataTransfer_OUT = ProcessDataTransfer(criarLivro_IN, FunctionID.CRIAR_LIVRO);
            if (dataTransfer_OUT == null) return null;
            return (OperacaoRes)dataTransfer_OUT.data;
        }

        public static ConsultarPorAutorTitulo_OUT ConsultarAutorTitOp(string tituloLivro, string nomeAutor)
        {
            ConsultarPorAutorTitulo_IN consultar_IN = new ConsultarPorAutorTitulo_IN() { nomeAutor = nomeAutor, tituloLivro = tituloLivro };
            DataTransfer dataTransfer_OUT = ProcessDataTransfer(consultar_IN, FunctionID.CONSULTAR_POR_AUTOR_TITULO);
            if (dataTransfer_OUT == null) return null;
            return (ConsultarPorAutorTitulo_OUT)dataTransfer_OUT.data;
        }

        public static ConsultarPorAnoEdicao_OUT ConsultarAnoEdOp(int ano, char ed)
        {
            ConsultarPorAnoEdicao_IN consultar_IN = new ConsultarPorAnoEdicao_IN() { ano = ano, ed = ed };
            DataTransfer dataTransfer_OUT = ProcessDataTransfer(consultar_IN, FunctionID.CONSULTAR_POR_ANO_EDICAO);
            if (dataTransfer_OUT == null) return null;
            return (ConsultarPorAnoEdicao_OUT)dataTransfer_OUT.data;
        }

        public static OperacaoRes RemoverLivroOp(string titulo)
        {
            RemoverLivro_IN removerLivro_IN = new RemoverLivro_IN() { tituloLivro = titulo };
            DataTransfer dataTransfer_OUT = ProcessDataTransfer(removerLivro_IN, FunctionID.REMOVER_LIVRO);
            if (dataTransfer_OUT == null) return null;
            return (OperacaoRes)dataTransfer_OUT.data;
        }

        public static OperacaoRes AlterarLivro(string tituloLivro, string nomeAutor, string antigoTituloLivro, string antigoNomeAutor,
        char ed,int ano,char edAntigo,int anoAntigo)
        {
            AlterarLivro_IN alterarLivro_IN = new AlterarLivro_IN(antigoTituloLivro,antigoNomeAutor,edAntigo,anoAntigo,tituloLivro,nomeAutor,ed,ano);

            DataTransfer dataTransfer_OUT = ProcessDataTransfer(alterarLivro_IN, FunctionID.ALTERAR_LIVRO);
            if (dataTransfer_OUT == null) return null;
            return (OperacaoRes)dataTransfer_OUT.data;
        }

        private static DataTransfer ProcessDataTransfer(object data,FunctionID functionID)
        {
            DataTransfer dataTransfer_IN = new DataTransfer() { data = data, functionType = functionID};
            ClientConn.GetConn.SendData(dataTransfer_IN);
            DataTransfer dataTransfer_OUT = ClientConn.GetConn.ReceiveData();

            if (dataTransfer_OUT.functionType == functionID)
                return dataTransfer_OUT;

            return null;
        }
    }
}
