using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApplication1.Entitys;

public class communication
{
    [Column("id_communcation")]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int idCommunication { get; set; }
    
    [ValidateNever]
    public companies_clients company_id { get; set; }
    
    [ValidateNever]
    public deals deal { get; set; }
    
    public enum CommunicationDirection
    {
        Outbound, // Исходящее
        Inbound   // Входящее
    }
    
    

    
}