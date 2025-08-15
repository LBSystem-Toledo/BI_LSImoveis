using Microsoft.Data.SqlClient;

namespace BI_LSImoveis.Context
{
    public class TConexao : IDisposable
    {
        public SqlConnection? _conexao { get; private set; }
        public TConexao(string? strConexao)
        {
            _conexao = new SqlConnection(strConexao);
        }

        public bool OpenConnection()
        {
            try
            {
                if (_conexao == null)
                    return false;
                else
                {
                    _conexao.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao abrir conexão: " + ex.Message, ex);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_conexao == null)
                    return;
                if (_conexao.State == System.Data.ConnectionState.Open)
                    _conexao.Close();
                _conexao = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
