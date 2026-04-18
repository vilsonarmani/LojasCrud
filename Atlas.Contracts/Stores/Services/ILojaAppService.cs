using System.Collections.Generic;
using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Stores.Requests;

namespace Atlas.Contracts.Stores.Services
{
    public interface ILojaAppService
    {
        void Inicializar();
        IList<LojaListItemDto> Listar(LojaFiltroRequest filtro);
        LojaDto ObterPorId(int id);
        int Salvar(SalvarLojaRequest request);
        void Excluir(int id);
    }
}


