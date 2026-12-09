using BlazorApp1.Models;
using BlazorBootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using System.Diagnostics;
// dotnet add package BlazorExpress.ChartJS
using BlazorExpress.ChartJS;

namespace BlazorApp1.Components.Pages
{
    public partial class Home
    {
        private List<Empresas> empresas = new();
        private List<Divisiones> todasLasDivisiones = new();
        private int? empresaIdSeleccionada;
        private int? divisionIdSeleccionada;

        // private IEnumerable<Divisiones> divisionesFiltradas => empresaIdSeleccionada.HasValue
        // ? todasLasDivisiones.Where(d => d.EmpresaId == empresaIdSeleccionada.Value)
        // : todasLasDivisiones;

        private DashboardResumenDto resumen = new();
        private bool cargando = true;
        private DoughnutChart doughnutChart = default!;
        private BarChart barChart = default!;
        private bool graficasInicializadas = false;

        protected override async Task OnInitializedAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            empresas = await context.Empresas.AsNoTracking().OrderBy(e => e.Empresa).ToListAsync();
            todasLasDivisiones = await context.Divisiones.AsNoTracking().OrderBy(d => d.Division).ToListAsync();
            await CargarDatosDashboardAsync();
            cargando = false;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!cargando && !graficasInicializadas)
            {
                graficasInicializadas = true;
                await RenderizarGraficasAsync(esActualizacion: false);
            }
        }
        private async Task BarChart(ChangeEventArgs e)
        {
            empresaIdSeleccionada = int.TryParse(e.Value?.ToString(), out var id) ? id : null;
            divisionIdSeleccionada = null;
            await AplicarFiltrosAsync();
        }
        private async Task OnDivisionChanged(ChangeEventArgs e)
        {
            divisionIdSeleccionada = int.TryParse(e.Value?.ToString(), out var id) ? id : null;
            await AplicarFiltrosAsync();
        }
        private async Task LimpiarFiltros()
        {
            empresaIdSeleccionada = null;
            divisionIdSeleccionada = null;
            await AplicarFiltrosAsync();
        }
        private async Task AplicarFiltrosAsync()
        {
            await CargarDatosDashboardAsync();
            if (graficasInicializadas)
            {
                await RenderizarGraficasAsync(esActualizacion: true);
            }
        }
        private async Task CargarDatosDashboardAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            // 1. Consulta de Empleados
            var queryEmpleados = context.Empleados.AsNoTracking().Where(e => e.Activo);
            if (empresaIdSeleccionada.HasValue)
                queryEmpleados = queryEmpleados.Where(e => e.EmpresaId == empresaIdSeleccionada.Value);
            if (divisionIdSeleccionada.HasValue)
                queryEmpleados = queryEmpleados.Where(e => e.DivisionId == divisionIdSeleccionada.Value);
            resumen.EmpleadosActivos = await queryEmpleados.CountAsync();
            resumen.EmpleadosConDispositivo = await queryEmpleados.CountAsync(e => e.Asignaciones.Any(a => a.FechaDevuelve == null));
            resumen.EmpleadosPendientesAsignar = resumen.EmpleadosActivos - resumen.EmpleadosConDispositivo;
            // 2. Consulta de Dispositivos
            var queryDispositivos = context.Dispositivos.AsNoTracking();
            if (empresaIdSeleccionada.HasValue)
            {
                queryDispositivos = queryDispositivos.Where(d =>
                d.Asignaciones.Any(a => a.FechaDevuelve == null && a.Empleado.EmpresaId == empresaIdSeleccionada.Value));
            }
            if (divisionIdSeleccionada.HasValue)
            {
                queryDispositivos = queryDispositivos.Where(d =>
                d.Asignaciones.Any(a => a.FechaDevuelve == null && a.Empleado.DivisionId == divisionIdSeleccionada.Value));
            }
            var conteoPorEstado = await queryDispositivos
            .GroupBy(d => d.CodEstado)
            .Select(g => new { Estado = g.Key, Total = g.Count() })
            .ToListAsync();
            resumen.DispositivosIngresados = conteoPorEstado.Sum(x => x.Total);
            resumen.DispositivosDisponibles = conteoPorEstado.FirstOrDefault(x => x.Estado == "DISPO")?.Total ?? 0;
            resumen.DispositivosAsignados = conteoPorEstado.FirstOrDefault(x => x.Estado == "ASIGNA")?.Total ?? 0;
            resumen.DispositivosDevueltos = conteoPorEstado.FirstOrDefault(x => x.Estado == "DEVUELTO")?.Total ?? 0;
            resumen.DispositivosDeBaja = conteoPorEstado.FirstOrDefault(x => x.Estado == "BAJA")?.Total ?? 0;
            resumen.DispositivosPerdidos = conteoPorEstado.FirstOrDefault(x => x.Estado == "PERDIDO")?.Total ?? 0;
        }

        private async Task RenderizarGraficasAsync(bool esActualizacion)
        {
            // 1. Gráfica de Dona: Cobertura de Empleados
            var doughnutData = new ChartData
            {
                Labels = new List<string> { "Con Dispositivo", "Pendientes de Asignar" },
                Datasets = new List<IChartDataset>
        {
            new DoughnutChartDataset
            {
                Data = new List<double?>
                {
                    resumen.EmpleadosConDispositivo,
                    resumen.EmpleadosPendientesAsignar
                },
                BackgroundColor = new List<string> { "#198754", "#ffc107" }, // Verde y Amarillo
                BorderWidth = new() {1 }
            }
        }
            };

            var doughnutOptions = new DoughnutChartOptions
            {
                Responsive = true,
                Plugins = new()
                {
                    Legend = new() { Position = "bottom" }
                }
            };

            // 2. Gráfica de Barras: Estado del Inventario
            var barData = new ChartData
            {
                Labels = new List<string> { "Ingresados", "Disponibles", "Asignados", "De Baja", "Perdidos" }, // "Devueltos",
                Datasets = new List<IChartDataset>
        {
            new BarChartDataset
            {
                Label = "Dispositivos",
                Data = new List<double?>
                {
                    resumen.DispositivosIngresados,
                    resumen.DispositivosDisponibles,
                    resumen.DispositivosAsignados,
                    //resumen.DispositivosDevueltos,
                    resumen.DispositivosDeBaja,
                    resumen.DispositivosPerdidos
                },
                BackgroundColor = new List<string>
                {
                    "#0d6efd", // Azul (Ingresados)
                    "#198754", // Verde (Disponibles)                    
                    "#0dcaf0", // Índigo (Asignados) 
                    // "#6610f2", // Celeste (Devueltos)
                    "#6c757d", // Gris (De Baja)
                    "#dc3545"  // Rojo (Perdidos)
                },
                BorderRadius = new() {  6,  6,  6,  6 }
            }
        }
            };

            var barOptions = new BarChartOptions
            {
                Responsive = true,
                Plugins = new()
                {
                    Legend = new() { Display = false }
                },
                Scales = new()
                {
                    Y = new() { BeginAtZero = true }
                }
            };

            // Inicializa la primera vez o actualiza al cambiar los filtros
            if (esActualizacion)
            {
                await doughnutChart.UpdateAsync(doughnutData, doughnutOptions);
                await barChart.UpdateAsync(barData, barOptions);
            }
            else
            {
                await doughnutChart.InitializeAsync(doughnutData, doughnutOptions);
                await barChart.InitializeAsync(barData, barOptions);
            }
        }

        private void NavegarConFiltros(string rutaBase, string? paramNombre = null, string? paramValor = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(paramNombre) && !string.IsNullOrEmpty(paramValor))
                queryParams.Add($"{paramNombre}={paramValor}");
            if (empresaIdSeleccionada.HasValue)
                queryParams.Add($"empresaId={empresaIdSeleccionada.Value}");
            if (divisionIdSeleccionada.HasValue)
                queryParams.Add($"divisionId={divisionIdSeleccionada.Value}");
            var url = queryParams.Any() ? $"{rutaBase}?{string.Join("&", queryParams)}" : rutaBase;
            //Nav.NavigateTo(url);
        }
        public class DashboardResumenDto
        {
            public int EmpleadosActivos { get; set; }
            public int EmpleadosConDispositivo { get; set; }
            public int EmpleadosPendientesAsignar { get; set; }
            public int DispositivosIngresados { get; set; }

            public int DispositivosDisponibles { get; set; }
            public int DispositivosAsignados { get; internal set; }
            public int DispositivosDevueltos { get; set; }
            public int DispositivosDeBaja { get; set; }
            public int DispositivosPerdidos { get; set; }
        }
    }
}
