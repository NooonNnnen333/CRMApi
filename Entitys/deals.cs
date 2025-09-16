namespace WebApplication1.Entitys;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


/* Сделки (продления договоров, новые продукты для действующих клиентов) */
[Table("deals")]
public class deals
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("deal_id")]
    public int dealId { get; set; } // уникальный номер сделки

    /* Компания-клиент, к которой относится сделка */
    [ForeignKey("companies_clients")]
    [Column("client_id")]
    public int clientId { get; set; }
    public companies_clients Company { get; set; }

    /* Ответственный менеджер */
    [ForeignKey("users")]
    [Column("user_id")]
    public int userId { get; set; }
    public users User { get; set; }

    /* Название/краткое описание сделки */
    [Column("title")]
    [Required]
    public string title { get; set; }

    /* Стадия воронки (например: Идея, Переговоры, Согласование, Успех, Провал) */
    [Column("stage")]
    public string stage { get; set; }

    /* Сумма сделки в рублях */
    [Column("amount")]
    [Range(0, double.MaxValue)]
    public decimal amount { get; set; }

    /* Статус сделки: open / won / lost */
    [Column("status")]
    public string status { get; set; }

    /* Плановая дата закрытия */
    [Column("close_date_plan")]
    public DateOnly? closeDatePlan { get; set; }

    /* Фактическая дата закрытия */
    [Column("close_date_fact")]
    public DateOnly? closeDateFact { get; set; }
    
    
    
    
}

