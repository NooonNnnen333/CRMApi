using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApplication1.Entitys;

public class companies_clients
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("client_id")]
    public int clientId { get; set; }
    public string name { get; set; }
    
    [Range(10,12)]
    public string inn { get; set; } // ИНН компании
    
    public string industry { get; set; } // из какой облсти компания
    
    [ValidateNever]
    public contacts Contacts { get; set; }
    
}