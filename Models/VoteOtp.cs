using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("VoteOtp", Schema = "voting")]
[Index("Token", Name = "UX_VoteOtp_Token", IsUnique = true)]
public partial class VoteOtp
{
    [Key]
    public long OtpId { get; set; }

    public long ElectionId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;

    [StringLength(6)]
    [Unicode(false)]
    public string Token { get; set; } = null!;   

    [Precision(0)]
    public DateTime EmitidoUtc { get; set; } = DateTime.UtcNow;

    [Precision(0)]
    public DateTime ExpiraUtc { get; set; } = DateTime.UtcNow.AddMinutes(10);

    [Precision(0)]
    public DateTime? ConsumidoUtc { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? IpConsumidor { get; set; }

    [ForeignKey("ElectionId")]
    [InverseProperty("VoteOtps")]
    public virtual Eleccione Election { get; set; } = null!;

    [ForeignKey("Matricula")]
    [InverseProperty("VoteOtps")]
    public virtual Estudiante MatriculaNavigation { get; set; } = null!;
}