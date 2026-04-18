using System.Collections.Generic;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Entities;

namespace Atlas.Contracts.Stores.Repositories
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


