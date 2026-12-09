using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository : IJogoRepository
{
    private const string Colunas = "Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo";

    private readonly DbContext _context;

    public JogoRepository(DbContext context)
    {
        _context = context;
    }

    public List<Jogo> ObterTodos()
    {
        using var conexao = _context.CreateConnection();
        return conexao.Query<Jogo>($"SELECT {Colunas} FROM Jogo ORDER BY Titulo").ToList();
    }

    public Jogo? ObterPorId(int id)
    {
        using var conexao = _context.CreateConnection();
        return conexao.QueryFirstOrDefault<Jogo>($"SELECT {Colunas} FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public List<Jogo> ObterPorGenero(string genero)
    {
        using var conexao = _context.CreateConnection();
        const string sql = $"SELECT {Colunas} FROM Jogo WHERE Genero = @Genero COLLATE NOCASE ORDER BY Titulo";
        return conexao.Query<Jogo>(sql, new { Genero = genero }).ToList();
    }

    public List<Jogo> ObterAtivos()
    {
        using var conexao = _context.CreateConnection();
        return conexao.Query<Jogo>($"SELECT {Colunas} FROM Jogo WHERE Ativo = 1 ORDER BY Titulo").ToList();
    }

    public List<Jogo> ObterPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        using var conexao = _context.CreateConnection();
        const string sql = $"SELECT {Colunas} FROM Jogo WHERE Preco BETWEEN @Minimo AND @Maximo ORDER BY Preco, Titulo";
        return conexao.Query<Jogo>(sql, new { Minimo = minimo, Maximo = maximo }).ToList();
    }

    public bool ExisteTitulo(string titulo, int? ignorarId = null)
    {
        using var conexao = _context.CreateConnection();
        const string sql = @"SELECT COUNT(1) FROM Jogo
                             WHERE Titulo = @Titulo COLLATE NOCASE
                               AND (@IgnorarId IS NULL OR Id <> @IgnorarId)";
        return conexao.ExecuteScalar<int>(sql, new { Titulo = titulo, IgnorarId = ignorarId }) > 0;
    }

    public int Adicionar(Jogo jogo)
    {
        using var conexao = _context.CreateConnection();
        const string sql = @"INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
                             VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
                             SELECT last_insert_rowid();";
        return conexao.ExecuteScalar<int>(sql, jogo);
    }

    public bool Atualizar(Jogo jogo)
    {
        using var conexao = _context.CreateConnection();
        const string sql = @"UPDATE Jogo
                             SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                                 Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo
                             WHERE Id = @Id";
        return conexao.Execute(sql, jogo) > 0;
    }

    public bool Excluir(int id)
    {
        using var conexao = _context.CreateConnection();
        return conexao.Execute("DELETE FROM Jogo WHERE Id = @Id", new { Id = id }) > 0;
    }
}
