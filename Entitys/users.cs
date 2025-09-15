using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Entitys;

/* Для работников компании. Сотрудники будут непосредственно работать с клиентами */
[Table("users")]
public class Users
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("user_name")]
    public int userId { get; set; } // уникальный номер для индификации
     
    /* ФИО */
    public string name { get; set; }
    public string family { get; set; }
    public string otchestvo { get; set; }
    
    /* ============================================= */
    public string email { get; set; }
    [Column("date_of_created")]
    public DateOnly dateOfCreted { get; set; }
    
    
}