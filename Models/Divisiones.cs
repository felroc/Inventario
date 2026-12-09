using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Divisiones
{
    [Key]
    public int DivisionId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    public string Division { get; set; } = null!;

    [InverseProperty("Division")]
    public virtual ICollection<Empleados> Empleados { get; set; } = new List<Empleados>();
}
