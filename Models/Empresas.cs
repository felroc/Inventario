using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Empresas
{
    [Key]
    public int EmpresaId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    public string Empresa { get; set; } = null!;

    [InverseProperty("Empresa")]
    public virtual ICollection<Empleados> Empleados { get; set; } = new List<Empleados>();
}
