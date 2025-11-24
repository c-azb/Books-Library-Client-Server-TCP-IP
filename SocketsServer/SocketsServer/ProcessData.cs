using System;
using System.Collections.Generic;
using System.Text;
using LivrosLibrary;

namespace SocketsServer
{
    class ProcessData
    {
        public static DataTransfer ReadData(DataTransfer dataTransfer,PostgreSQLConn connSQL)
        {
            FunctionID functionID = dataTransfer.functionType;
            switch (functionID)
            {
                case FunctionID.ALTERAR_LIVRO:
                    return CreateDataTransfer(connSQL.AlterarLivro((AlterarLivro_IN)dataTransfer.data), functionID);
                case FunctionID.CONSULTAR_POR_ANO_EDICAO:
                    return CreateDataTransfer(connSQL.ConsultarAnoEd((ConsultarPorAnoEdicao_IN)dataTransfer.data), functionID);
                case FunctionID.CONSULTAR_POR_AUTOR_TITULO:
                    return CreateDataTransfer(connSQL.ConsultarAutorTitulo((ConsultarPorAutorTitulo_IN)dataTransfer.data), functionID);
                case FunctionID.CRIAR_LIVRO:
                    return CreateDataTransfer(connSQL.CriarLivro((CriarLivro_IN)dataTransfer.data), functionID);
                case FunctionID.REMOVER_LIVRO:
                    return CreateDataTransfer(connSQL.RemoverLivro((RemoverLivro_IN)dataTransfer.data), functionID);
            }

            return null;
        }

        private static DataTransfer CreateDataTransfer(object data,FunctionID functionID)
        {
            return new DataTransfer() { data = data, functionType = functionID };
        }

        public static string ReadPswData(DataTransfer dataTransfer)
        {
            if (dataTransfer.functionType == FunctionID.PSW_DATA_BASE_CONN)
            {
                PswConn_IN pswConn_ = (PswConn_IN)dataTransfer.data;
                return pswConn_.psw;
            }
            return string.Empty;
        }

    }
}
