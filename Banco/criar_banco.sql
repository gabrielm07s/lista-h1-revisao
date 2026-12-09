CREATE TABLE IF NOT EXISTS Jogo (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Genero TEXT NOT NULL,
    AnoLancamento INTEGER NOT NULL,
    Desenvolvedora TEXT NOT NULL,
    Preco REAL NOT NULL,
    Ativo INTEGER NOT NULL DEFAULT 1
);

INSERT OR IGNORE INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo) VALUES
    ('Gran Turismo 7', 'Corrida', 2022, 'Polyphony Digital', 249.90, 1),
    ('Minecraft', 'Aventura', 2011, 'Mojang', 99.90, 1),
    ('God of War Ragnarök', 'Ação', 2022, 'Santa Monica Studio', 299.90, 1),
    ('Rocket League', 'Esporte', 2015, 'Psyonix', 0.00, 1);
