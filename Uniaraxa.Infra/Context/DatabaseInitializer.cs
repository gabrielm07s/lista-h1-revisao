using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Jogo (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Genero TEXT NOT NULL,
                AnoLancamento INTEGER NOT NULL,
                Desenvolvedora TEXT NOT NULL,
                Preco REAL NOT NULL,
                Ativo INTEGER NOT NULL DEFAULT 1
            );
        ");
    }
}
