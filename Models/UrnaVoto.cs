using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("UrnaVotos", Schema = "voting")]
[Index("ElectionId", Name = "IX_UrnaVotos_Election")]
[Index("SobreId", Name = "UQ__UrnaVoto__D28DA01BD171A7F7", IsUnique = true)]
public partial class UrnaVoto
{
    [Key]
    public long VotoId { get; set; }

    public long ElectionId { get; set; }

    public Guid SobreId { get; set; }

    [Precision(0)]
    public DateTime CreadoUtc { get; set; }

    [MaxLength(16)]
    public byte[]? CipherNonce { get; set; }

    [MaxLength(16)]
    public byte[]? CipherTag { get; set; }

    public byte[]? CipherText { get; set; }

    [ForeignKey("ElectionId")]
    [InverseProperty("UrnaVotos")]
    public virtual Eleccione Election { get; set; } = null!;

    [ForeignKey("SobreId")]
    [InverseProperty("UrnaVoto")]
    public virtual SobreVoto Sobre { get; set; } = null!;

}