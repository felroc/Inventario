using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

[PrimaryKey("AsignacionId","DispositivoId", "EmpleadoId")]
[Index("DispositivoId", Name = "UC_Dispositivo_Activo", IsUnique = true)]
[Index("SerieCargador", Name = "UC_Cargador_Activo", IsUnique = true)]
public partial class Asignaciones
{
    public Asignaciones Clonar() => (Asignaciones)this.MemberwiseClone();

    [Key]
    public int AsignacionId { get; set; }

    [Key]
    [Required(ErrorMessage = "Dispositivo es obligatorio.")]
    [Range(1, 255, ErrorMessage = "Debes seleccionar un dispositivo.")]
    public int DispositivoId { get; set; }

    [Key]
    [Required(ErrorMessage = "Empleado es obligatorio.")]
    [Range(1, 255, ErrorMessage = "Debes seleccionar un empleado.")]
    public int EmpleadoId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "Serie Cargador es obligatorio.")]
    public string SerieCargador { get; set; } = null!;

    [Column(TypeName = "datetime")]
    [Required(ErrorMessage = "Fecha Entrega es obligatorio.")]
    public DateTime FechaEntrega { get; set; } = DateTime.Today;

    [StringLength(128)]
    [Unicode(false)]
    public string? EstadoEntrega { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaDevuelve { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? EstadoDevuelve { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Created { get; set; } = DateTime.Now;

    [StringLength(24)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }


    [Column(TypeName = "datetime")]
    public DateTime? FechaPerdida { get; set; }

    [StringLength(512)]
    [Unicode(false)]
    public string? Comentarios { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaBaja { get; set; }

    [ForeignKey("DispositivoId")]
    [InverseProperty("Asignaciones")]
    public virtual Dispositivos Dispositivo { get; set; } = null!;

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Asignaciones")]
    public virtual Empleados Empleado { get; set; } = null!;
}
