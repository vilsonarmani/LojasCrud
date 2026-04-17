using System.Collections.Generic;
using Lojas.Contracts.Requests;
using Lojas.Domain.Entities;

namespace Lojas.Contracts.Repositories
{
    public interface ILojaRepository
    {
        IList<Loja> ObterTodos(LojaFiltroRequest filtro);
        Loja ObterPorId(int id);
        bool ExisteCodigoLoja(string codigoLoja, int? lojaIdDesconsiderar);
        int Inserir(Loja loja);
        void Atualizar(Loja loja);
        void Excluir(int id);
    }
}
