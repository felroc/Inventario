using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Operadoras
{
    [Key]
    public int OperadoraId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    public string? Operadora { get; set; }

    [InverseProperty("Operadora")]
    public virtual ICollection<Dispositivos> Dispositivos { get; set; } = new List<Dispositivos>();
}
