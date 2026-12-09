using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService : IJogoService
{
    private readonly IJogoRepository _repository;

    public JogoService(IJogoRepository repository)
    {
        _repository = repository;
    }

    public List<Jogo> ObterTodos() => _repository.ObterTodos();

    public Jogo? ObterPorId(int id) => _repository.ObterPorId(id);

    public List<Jogo> ObterPorGenero(string genero) => _repository.ObterPorGenero(genero.Trim());

    public List<Jogo> ObterAtivos() => _repository.ObterAtivos();

    public List<Jogo> ObterPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        if (minimo < 0 || maximo < 0)
            throw new ArgumentException("Os valores da faixa de preço não podem ser negativos.");

        if (minimo > maximo)
            throw new ArgumentException("O preço mínimo não pode ser maior que o preço máximo.");

        return _repository.ObterPorFaixaDePreco(minimo, maximo);
    }

    public Jogo Adicionar(Jogo jogo)
    {
        Validar(jogo);

        if (_repository.ExisteTitulo(jogo.Titulo))
            throw new InvalidOperationException($"Já existe um jogo com o título '{jogo.Titulo}'.");

        jogo.Id = _repository.Adicionar(jogo);
        return jogo;
    }

    public bool Atualizar(int id, Jogo jogo)
    {
        if (_repository.ObterPorId(id) is null)
            return false;

        jogo.Id = id;
        Validar(jogo);

        if (_repository.ExisteTitulo(jogo.Titulo, id))
            throw new InvalidOperationException($"Já existe um jogo com o título '{jogo.Titulo}'.");

        return _repository.Atualizar(jogo);
    }

    public bool Excluir(int id) => _repository.Excluir(id);

    private static void Validar(Jogo jogo)
    {
        jogo.Titulo = jogo.Titulo?.Trim() ?? string.Empty;
        jogo.Genero = jogo.Genero?.Trim() ?? string.Empty;
        jogo.Desenvolvedora = jogo.Desenvolvedora?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(jogo.Titulo))
            throw new ArgumentException("O título é obrigatório.");

        if (string.IsNullOrEmpty(jogo.Genero))
            throw new ArgumentException("O gênero é obrigatório.");

        if (string.IsNullOrEmpty(jogo.Desenvolvedora))
            throw new ArgumentException("A desenvolvedora é obrigatória.");

        if (jogo.AnoLancamento < 1950 || jogo.AnoLancamento > DateTime.Now.Year + 1)
            throw new ArgumentException("Ano de lançamento inválido.");

        if (jogo.Preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
    }
}
