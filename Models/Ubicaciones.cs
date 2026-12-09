using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Ubicaciones
{
    [Key]
    public int UbicacionId { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string Ubicacion { get; set; } = null!;

    [InverseProperty("Ubicacion")]
    public virtual ICollection<Empleados> Empleados { get; set; } = new List<Empleados>();
}
