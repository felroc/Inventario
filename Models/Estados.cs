using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Estados
{
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string CodEstado { get; set; } = null!;

    [StringLength(64)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [InverseProperty("CodEstadoNavigation")]
    public virtual ICollection<Dispositivos> Dispositivos { get; set; } = new List<Dispositivos>();
}
