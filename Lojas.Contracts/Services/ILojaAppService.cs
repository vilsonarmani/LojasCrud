using System.Collections.Generic;
using Lojas.Contracts.DataTransferObjects;
using Lojas.Contracts.Requests;

namespace Lojas.Contracts.Services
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
