using Lojas.Contracts.Enums;

namespace Lojas.Contracts.Requests
{
    public class LojaFiltroRequest
    {
        public LojaFiltroRequest()
        {
            Status = StatusLojaFiltro.Todos;
        }

        public string TextoPesquisa { get; set; }
        public StatusLojaFiltro Status { get; set; }
    }
}
