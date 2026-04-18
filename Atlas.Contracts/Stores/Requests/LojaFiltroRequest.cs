using Atlas.Contracts.Stores.Enums;

namespace Atlas.Contracts.Stores.Requests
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


