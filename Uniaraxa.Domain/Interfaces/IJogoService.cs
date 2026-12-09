using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoService
{
    List<Jogo> ObterTodos();
    Jogo? ObterPorId(int id);
    List<Jogo> ObterPorGenero(string genero);
    List<Jogo> ObterAtivos();
    List<Jogo> ObterPorFaixaDePreco(decimal minimo, decimal maximo);
    Jogo Adicionar(Jogo jogo);
    bool Atualizar(int id, Jogo jogo);
    bool Excluir(int id);
}
