using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MoviesAPI.Models;

[Table("movies")]
public partial class Movie
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("cim")]
    [StringLength(50)]
    [Unicode(false)]
    public string Cim { get; set; } = null!;

    [Column("mufaj")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Mufaj { get; set; }

    [Column("ev")]
    public int? Ev { get; set; }

    [Column("hossz_perc")]
    public int? HosszPerc { get; set; }

    [Column("ertekeles", TypeName = "decimal(3, 1)")]
    public decimal? Ertekeles { get; set; }
}
