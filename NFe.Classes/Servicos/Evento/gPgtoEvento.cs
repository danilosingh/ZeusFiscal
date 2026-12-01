using System.Xml.Serialization;

namespace NFe.Classes.Servicos.Evento
{
    /// <summary>
    /// Grupo de informações da transação de pagamento do evento 110300 - Vinculação de Pagamento (NT 2026.006).
    /// </summary>
    public class gPgtoEvento
    {
        /// <summary>
        /// Identificador da transação de pagamento (ex.: txid do Pix dinâmico, linha digitável do boleto).
        /// </summary>
        [XmlAttribute]
        public string idTransacao { get; set; }

        /// <summary>
        /// Meio de pagamento da transação (2 dígitos, tabela da NT 2026.006).
        /// </summary>
        public string tpMeioPgto { get; set; }

        /// <summary>
        /// CNPJ do recebedor do pagamento.
        /// </summary>
        public string CNPJReceb { get; set; }

        /// <summary>
        /// CNPJ base (8 dígitos) da instituição de pagamento.
        /// </summary>
        public string CNPJBasePSP { get; set; }
    }
}
