using MauiAppMinhasCompras.Models;
using SQLite;

namespace MauiAppMinhasCompras.Helpers
{
    public class SQLiteDatabaseHelper
    {
        // Conexão assíncrona com o banco
        private readonly SQLiteAsyncConnection _conn;

        // Construtor: cria conexão e garante que a tabela exista
        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);

            // Cria a tabela Produto caso ainda não exista
            _conn.CreateTableAsync<Produto>().Wait();
        }

        // ======
        // INSERT
        // ======
        // Insere um novo produto no banco
        public Task<int> Insert(Produto p)
        {
            return _conn.InsertAsync(p);
        }

        // ======
        // UPDATE
        // ======
        // Atualiza um produto existente
        // Retorna o número de linhas afetadas
        public Task<int> Update(Produto p)
        {
            return _conn.UpdateAsync(p);
        }

        // ======
        // DELETE
        // ======
        // Remove um produto pelo ID
        public Task<int> Delete(int id)
        {
            return _conn.Table<Produto>()
                        .DeleteAsync(i => i.Id == id);
        }

        // =======
        // GET ALL
        // =======
        // Retorna todos os produtos cadastrados
        public Task<List<Produto>> GetAll()
        {
            return _conn.Table<Produto>()
                        .ToListAsync();
        }

        // ======
        // SEARCH
        // ======
        // Busca produtos pela descrição
        // Utiliza Contains para evitar SQL Injection
        public Task<List<Produto>> Search(string q)
        {
            return _conn.Table<Produto>()
                        .Where(p => p.Descricao.Contains(q))
                        .ToListAsync();
        }
    }
}