using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Marcas
{
    [Key]
    public int MarcaId { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string Marca { get; set; } = null!;

    [InverseProperty("Marca")]
    public virtual ICollection<Modelos> Modelos { get; set; } = new List<Modelos>();
}
