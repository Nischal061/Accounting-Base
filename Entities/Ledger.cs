using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingBase.Entities
{
    [Table("ledger", Schema = "accounting")]
    public class Ledger : BaseEntity
    {
        public string Name { get; set; }
        public int? CoaId { get; set; }
        public int? ParentId { get; set; }
        public int? SubParentId { get; set; }
        public int Level { get; set; }
    }
}