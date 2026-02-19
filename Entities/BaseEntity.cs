using System.ComponentModel.DataAnnotations;
using AccountingBase.Enums;

namespace AccountingBase.Entities;

public class BaseEntity
{
    [Key] public int Id { get; set; }
    public int Status { get; set; } = (int)StatusEnum.Active;
    public DateTime RecDate { get; set; } = DateTime.Now.ToUniversalTime();
    public char RecStatus { get; set; } = (char)RecStatusEnum.Active;
    public int RecById { get; set; } = -1;
}