using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

[PrimaryKey("ModeloId", "MarcaId")]
public partial class Modelos
{
    [Key]
    public int MarcaId { get; set; }

    [Key]
    public int ModeloId { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string Modelo { get; set; } = null!;

    [InverseProperty("Modelos")]
    public virtual ICollection<Dispositivos> Dispositivos { get; set; } = new List<Dispositivos>();

    [ForeignKey("MarcaId")]
    [InverseProperty("Modelos")]
    public virtual Marcas Marca { get; set; } = null!;
}
