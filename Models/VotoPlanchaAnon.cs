using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models
{
    [Table("VotosPlanchasAnon", Schema = "voting")]
    public class VotoPlanchaAnon
    {
        [Key]
        public long VotoAnonId { get; set; }

        public long ElectionId { get; set; }

        public int CareerId { get; set; }

        public long PlanchaId { get; set; }

        [Precision(0)]
        public DateTime CreadoUtc { get; set; }
    }
}
