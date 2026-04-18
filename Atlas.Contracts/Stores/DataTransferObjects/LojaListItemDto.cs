using System;

namespace Atlas.Contracts.Stores.DataTransferObjects
{
    public class LojaListItemDto
    {
        public int Id { get; set; }
        public string CodigoLoja { get; set; }
        public string NomeFantasia { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Telefone { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}


