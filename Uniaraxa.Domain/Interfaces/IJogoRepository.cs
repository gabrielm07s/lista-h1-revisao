using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    List<Jogo> ObterTodos();
    Jogo? ObterPorId(int id);
    List<Jogo> ObterPorGenero(string genero);
    List<Jogo> ObterAtivos();
    List<Jogo> ObterPorFaixaDePreco(decimal minimo, decimal maximo);
    bool ExisteTitulo(string titulo, int? ignorarId = null);
    int Adicionar(Jogo jogo);
    bool Atualizar(Jogo jogo);
    bool Excluir(int id);
}
