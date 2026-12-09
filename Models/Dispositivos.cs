using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

[Index("IMEI_1", Name = "UQ_Dispositivo_IMEI_1", IsUnique = true)]
[Index("IMEI_2", Name = "UQ_Dispositivo_IMEI_2", IsUnique = true)]
[Index("Numero", Name = "UQ_Dispositivo_Numero", IsUnique = true)]
[Index("SIM", Name = "UQ_Dispositivo_SIM", IsUnique = true)]
[Index("Serie", Name = "UQ_Dispositivo_Serie", IsUnique = true)]
public partial class Dispositivos
{
    [Key]
    public int DispositivoId { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string CodEstado { get; set; } = "DISPO";

    [StringLength(32)]
    [Unicode(false)]
    [Required(ErrorMessage = "Dispositivo es obligatorio.")]
    public string Dispositivo { get; set; } = null!;

    [Range(1, 255, ErrorMessage = "Seleccione una Marca.")]
    [Required(ErrorMessage = "Marca es obligatorio.")]
    public int MarcaId { get; set; }

    [Range(1, 255, ErrorMessage = "Seleccione un Modelo.")]
    [Required(ErrorMessage = "Modelo es obligatorio.")]
    public int ModeloId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "Serie es obligatorio.")]
    public string Serie { get; set; } = null!;

    [StringLength(32)]
    [Unicode(false)]
    [Required(ErrorMessage = "Características es obligatorio.")]
    public string Caracteristicas { get; set; } = null!;

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "IMEI 1 es obligatorio.")]
    public string IMEI_1 { get; set; } = null!;

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "IMEI 2 es obligatorio.")]
    public string IMEI_2 { get; set; } = null!;

    [Range(1, 255, ErrorMessage = "Seleccione una Operadora.")]
    [Required(ErrorMessage = "Operadora es obligatorio.")]
    public int OperadoraId { get; set; }

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "SIM es obligatorio.")]
    public string SIM { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    [Required(ErrorMessage = "Número es obligatorio.")]
    public string Numero { get; set; } = null!;

    [StringLength(24)]
    [Unicode(false)]
    [Required(ErrorMessage = "PIN es obligatorio.")]
    public string PIN { get; set; } = null!;

    [StringLength(256)]
    [Unicode(false)]
    public string? Observaciones { get; set; } = null!;

    [StringLength(24)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Created { get; set; }

    [InverseProperty("Dispositivo")]
    public virtual ICollection<Asignaciones> Asignaciones { get; set; } = new List<Asignaciones>();

    [ForeignKey("CodEstado")]
    [InverseProperty("Dispositivos")]
    public virtual Estados CodEstadoNavigation { get; set; } = null!;

    [ForeignKey("ModeloId, MarcaId")]
    [InverseProperty("Dispositivos")]
    public virtual Modelos Modelos { get; set; } = null!;

    [ForeignKey("OperadoraId")]
    [InverseProperty("Dispositivos")]
    public virtual Operadoras Operadora { get; set; } = null!;
}
