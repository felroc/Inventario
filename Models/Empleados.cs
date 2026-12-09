using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class Empleados 

{
    [Key]
    public int EmpleadoId { get; set; }

    public bool Activo { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    [Required(ErrorMessage = "Nombres es obligatorio.")]
    public string Nombres { get; set; } = null!;

    [StringLength(32)]
    [Unicode(false)]
    [Required(ErrorMessage = "Apellidos es obligatorio.")]
    public string Apellidos { get; set; } = null!;

    [StringLength(128)]
    [Unicode(false)]
    [Required(ErrorMessage = "Correo es obligatorio.")]
    public string Correo { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    [Required(ErrorMessage = "Teléfono es obligatorio.")]
    public string Telefono { get; set; } = null!;

    [Required(ErrorMessage = "Empresa es obligatorio.")]
    public int EmpresaId { get; set; }
    [Required(ErrorMessage = "Ubicación es obligatorio.")]
    public int UbicacionId { get; set; }
    [Required(ErrorMessage = "División es obligatorio.")]
    public int DivisionId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "UsuarioPWST es obligatorio.")]
    public string UsuarioPWST { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    [Required(ErrorMessage = "ClaveConfig es obligatorio.")]
    public string ClaveConfig { get; set; } = null!;
    
    public int ConteoPerdidas { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Created { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [InverseProperty("Empleado")]
    public virtual ICollection<Asignaciones> Asignaciones { get; set; } = new List<Asignaciones>();

    [ForeignKey("DivisionId")]
    [InverseProperty("Empleados")]
    public virtual Divisiones Division { get; set; } = null!;

    [ForeignKey("EmpresaId")]
    [InverseProperty("Empleados")]
    public virtual Empresas Empresa { get; set; } = null!;

    [ForeignKey("UbicacionId")]
    [InverseProperty("Empleados")]
    public virtual Ubicaciones Ubicacion { get; set; } = null!;
}
