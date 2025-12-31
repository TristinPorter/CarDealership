using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Staff")]
public class Staff
{
    [Key]
    public int uid { get; set; }

    [Required]
    [MaxLength(50)]
    public string username { get; set; }

    [Required]
    [StringLength(255)]
    public string hashword { get; set; }

    [Required]
    public string firstname { get; set; }

    [Required]
    public string lastname { get; set; }

    [Required]
    public string position { get; set; }

    [Required]
    public string email { get; set; }
}
