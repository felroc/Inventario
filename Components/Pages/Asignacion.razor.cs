using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorBootstrap;
using BlazorPagination;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.NativeInterop;
using System.Diagnostics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BlazorApp1.Components.Pages
{
    public partial class Asignacion
    {
        private List<Asignaciones> asignaciones = new List<Asignaciones>();
        private Modal modelAsignacion = default!;
        private string titulo = "Titulo Modal";
        private string cssHeaderModal = string.Empty;
        private Asignaciones ModelAsignacion = new Asignaciones();

        private string? errorMessage;

        private string accion = string.Empty;
        private string btnCaption = "Button";
        private string css_button { get { return accion == "crear" ? "btn btn-success" : "btn btn-info"; } }

        private string msg_text = string.Empty;
        private bool msg_success = true;
        private string msg_tittle = "Mensaje";

        private List<Empleados> empleados = new List<Empleados>();
        private List<Dispositivos> dispositivos = new List<Dispositivos>();
        private List<Divisiones> divisiones = new();
        private List<Ubicaciones> ubicaciones = new();
        private List<Empresas> empresas = new();

        private Asignaciones asignacionAEliminar = new();

        private string textoBusqueda = string.Empty;
        private PagedResult<Asignaciones> paginador = new();
        private int currentPage = 1;
        private int pageSize = 25;

        private InputSelect<int> cboDispositivo = default!;

        private string filtroEstado = string.Empty;
        private int divisionSelected;
        private int ubicacionSelected;
        private int empresaSelected;


        protected override async Task OnInitializedAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
            await CargarEmpleados(context);
            await CargarDispositivos(context);
            await CargarDivisiones(context);
            await CargarUbicaciones(context);
            await CargarEmpresas(context);
        }

        private async Task CargarAsignaciones(AppDbContext context)
        {
            try
            {
                int skipRecords = (currentPage - 1) * pageSize;

                IQueryable<Asignaciones> query = context.Asignaciones
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(a => a.Empleado).ThenInclude(e => e.Division)
                    .Include(a => a.Empleado).ThenInclude(e => e.Ubicacion)
                    .Include(a => a.Empleado).ThenInclude(e => e.Empresa)
                    .Include(a => a.Dispositivo).ThenInclude(d => d.CodEstadoNavigation)
                    .OrderBy(a => a.Empleado.Nombres);

                if (!string.IsNullOrWhiteSpace(filtroEstado))
                {
                    switch (filtroEstado)
                    {
                        case "Asignado":
                            query = query.Where(a => a.FechaDevuelve == null && a.FechaPerdida == null && a.FechaBaja == null);
                            break;
                        case "Baja":
                            query = query.Where(a => a.FechaBaja != null);
                            break;
                        case "Devuelto":  
                            query = query.Where(a => a.FechaDevuelve != null);
                            break;
                        case "Perdido":
                            query = query.Where(a => a.FechaPerdida != null);
                            break;
                        default:
                            await Swal.FireAsync("Cargar Asignaciones", $"Estado no reconocido: {filtroEstado}", SweetAlertIcon.Error);                            
                            break;
                    }
                }

                if (divisionSelected > 0)
                {
                    query = query.Where(a => a.Empleado.DivisionId == divisionSelected);
                }

                if (ubicacionSelected > 0)
                {
                    query = query.Where(a => a.Empleado.UbicacionId == ubicacionSelected);
                }

                if (empresaSelected > 0)
                {
                    query = query.Where(a => a.Empleado.EmpresaId == empresaSelected);
                }

                asignaciones = await query
                    .Skip(skipRecords)
                    .Take(pageSize)
                    .Distinct()
                    .ToListAsync();

                int totalRecords = await query.CountAsync();

                paginador = new PagedResult<Asignaciones>
                {
                    Results = asignaciones.ToArray(),
                    CurrentPage = currentPage,
                    PageSize = pageSize,
                    RowCount = totalRecords,
                    PageCount = (int)Math.Ceiling((double)totalRecords / pageSize) // Total de páginas
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("============================================================================================");
                Console.WriteLine("Error al cargar asignaciones:");
                Console.WriteLine("--------------------------------------------------------------------------------------------");
                Console.WriteLine(ex.Message);
                Console.WriteLine("============================================================================================");
                await Swal.FireAsync("Cargar Asignaciones", $"Error al cargar asignaciones: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        private async Task CambiarPagina(int nuevaPagina)
        {
            currentPage = nuevaPagina;

            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }

        private async Task cboEstados()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }
        private async Task cboDivision()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }
        private async Task cboUbicacion()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }
        private async Task cboEmpresa()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }

        private async Task BuscarDispositivos()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarAsignaciones(context);
        }
        private async Task ManejarKeyUp(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await BuscarDispositivos();
            }
        }


        private async Task CargarEmpleados(AppDbContext context)
        {
            try
            {
                empleados = await context.Empleados                    
                    .Where(e => e.Activo
                    && !e.Asignaciones.Where(a => a.EmpleadoId == e.EmpleadoId 
                    && a.FechaDevuelve == null && a.FechaBaja == null && a.FechaPerdida == null).Any()                    
                    )
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar empleados: {ex.Message}");
            }
        }
        private async Task CargarDispositivos(AppDbContext context)
        {
            try
            {
                dispositivos = await context.Dispositivos
                    .Where(d => d.CodEstado == "DISPO" || d.CodEstado == "DEVUELTO")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar dispositivos: {ex.Message}");
            }
        }

        private async Task CargarDivisiones(AppDbContext context)
        {
            try
            {
                divisiones = await context.Divisiones
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar divisiones: {ex.Message}");
            }
        }
        private async Task CargarUbicaciones(AppDbContext context)
        {
            try
            {
                ubicaciones = await context.Ubicaciones
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar ubicaciones: {ex.Message}");
            }
        }
        private async Task CargarEmpresas(AppDbContext context)
        {
            try
            {
                empresas = await context.Empresas
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar empresas: {ex.Message}");
            }
        }


        private async Task AbrirModalCreacion()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarEmpleados(context);
            await CargarDispositivos(context);
            accion = "crear";
            ModelAsignacion = new Asignaciones();

            titulo = "Registro de nueva asignación";
            btnCaption = "Registrar asignación";
            cssHeaderModal = "bg-success text-white";

            await modelAsignacion.ShowAsync();
        }
        private async Task AbrirModalEditar(Asignaciones asignacion)
        {
            if (asignacion.FechaDevuelve != null && asignacion.FechaPerdida != null)
            {
                await Swal.FireAsync("Error", "La asignación tiene una inconsistencia.", SweetAlertIcon.Error);                
            }
            else if (asignacion.FechaDevuelve != null)
            {
                await Swal.FireAsync("Cargar Asignaciones", "El dispositivo se devolvió no es posible actualizar", SweetAlertIcon.Error);
            }
            else if (asignacion.FechaPerdida != null)
            {
                await Swal.FireAsync("Cargar Asignaciones", "El dispositivo se reportó como perdido no es posible actualizar", SweetAlertIcon.Error);
            }
            else
            {
                accion = "editar";
                ModelAsignacion = asignacion.Clonar();
                titulo = "Actualización de la asignación";
                btnCaption = "Actualizar";
                cssHeaderModal = "bg-info text-white";
                await modelAsignacion.ShowAsync();
            }
        }
        private async Task AbrirModalBaja(Asignaciones asignacion)
        {
            if (asignacion.FechaBaja != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ya ha sido dado de baja.", SweetAlertIcon.Error);
            }
            else if (asignacion.FechaDevuelve != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ha sido devuelto no es posible darlo de baja", SweetAlertIcon.Error);
            }            
            else if (asignacion.FechaPerdida != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ha sido reportado como perdido no es posible darlo de baja", SweetAlertIcon.Error);
            }
            else
            {
                accion = "baja";
                ModelAsignacion = asignacion.Clonar();
                titulo = "Dar de baja dispositivo";
                btnCaption = "Dar de baja";
                cssHeaderModal = "bg-info text-white";
                await modelAsignacion.ShowAsync();
            }
        }
        private async Task AbrirModalDevolver(Asignaciones asignacion)
        {
            if (asignacion.FechaDevuelve != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ya ha sido devuelto.", SweetAlertIcon.Error);
            }
            else if (asignacion.FechaPerdida != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ha sido reportado como perdido no es posible devolverlo", SweetAlertIcon.Error);
            }
            else
            {
                accion = "devolver";
                ModelAsignacion = asignacion.Clonar();
                titulo = "Devolución de dispositivo";
                btnCaption = "Devolver";
                cssHeaderModal = "bg-info text-white";
                await modelAsignacion.ShowAsync();
            }
        }
        private async Task AbrirModalReportePerdida(Asignaciones asignacion)
        {
            if (asignacion.FechaDevuelve != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ha sido devuelto no es posible reportarlo como perdido.", SweetAlertIcon.Error);
            }
            else if (asignacion.FechaPerdida != null)
            {
                await Swal.FireAsync("Error", "El dispositivo ya ha sido reportado como perdido.", SweetAlertIcon.Error );
            }
            else
            {
                accion = "reportar";
                ModelAsignacion = asignacion.Clonar();
                titulo = "Reporte de pérdida";
                btnCaption = "Reportar pérdida";
                cssHeaderModal = "bg-info text-white";
                await modelAsignacion.ShowAsync();
            }
        }
        private async Task CerrarModalAsignacion()
        {
            errorMessage = null;
            await modelAsignacion.HideAsync();
        }


        private async Task<bool> ValidarDispositivoNuevo()
        {
            bool isValid = false;
            errorMessage = string.Empty;
            try
            {
                using var context = await DbFactory.CreateDbContextAsync();

                var empleadoExiste = await context.Asignaciones.AnyAsync(d => d.EmpleadoId == ModelAsignacion.EmpleadoId && d.FechaDevuelve == null);
                var dispositivoExiste = await context.Asignaciones.AnyAsync(d => d.DispositivoId == ModelAsignacion.DispositivoId && d.FechaDevuelve == null);
                var cargadorExiste = await context.Asignaciones.AnyAsync(d => d.SerieCargador == ModelAsignacion.SerieCargador && d.FechaDevuelve == null);

                errorMessage = string.Empty;

                isValid = !(empleadoExiste || dispositivoExiste || cargadorExiste);

                if (!isValid)
                {
                    var empleado = empleados.FirstOrDefault(e => e.EmpleadoId == ModelAsignacion.EmpleadoId);
                    string empleadoNombre = empleado?.Nombres ?? "Error";
                    string empleadoApellido = empleado?.Apellidos ?? "Error";

                    var dispositivo = dispositivos.FirstOrDefault(e => e.DispositivoId == ModelAsignacion.DispositivoId);

                    if (empleadoExiste) errorMessage += $"Ya existe la asignación para el empleado {empleadoNombre} {empleadoApellido}<br/>";
                    if (dispositivoExiste) errorMessage += $"Ya existe la asignación para el dispositivo {dispositivo?.Dispositivo ?? "Error"}<br/>";
                    if (cargadorExiste) errorMessage += $"Ya existe la asignación para el cargador con Serie {ModelAsignacion.SerieCargador}<br/>";
                }

                //if (string.IsNullOrWhiteSpace(ModelAsignacion.EstadoEntrega))
                //{
                //    errorMessage += $"Estado entrega es requerido.<br/>";
                //    isValid = false;
                //}
            }
            catch (Exception ex)
            {
                errorMessage = $"Error al Validar Formulario: {ex.Message}";
                Debug.WriteLine(errorMessage);
            }

            return isValid;
        }
        private async Task<bool> ValidarEditarDispositivo()
        {
            bool isValid = false;
            errorMessage = string.Empty;
            try
            {
                using var context = await DbFactory.CreateDbContextAsync();

                var cargador = await context.Asignaciones.AnyAsync(d => d.SerieCargador == ModelAsignacion.SerieCargador
                && d.EmpleadoId != ModelAsignacion.EmpleadoId
                && d.DispositivoId != ModelAsignacion.DispositivoId);

                errorMessage = string.Empty;

                if (cargador) errorMessage += $"Ya existe la asignación para el cargador con Serie {ModelAsignacion.SerieCargador}<br/>";

                isValid = !cargador;
            }
            catch (Exception ex)
            {
                errorMessage = $"Error al Validar Formulario: {ex.Message}";
                Debug.WriteLine(errorMessage);
            }

            return isValid;
        }
        private async Task<bool> ValidarDevolverDispositivo()
        {
            bool isValid = true;
            errorMessage = string.Empty;
            if (ModelAsignacion.FechaDevuelve == null)
            {
                errorMessage += $"Fecha de devolución es requerida.<br/>";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(ModelAsignacion.EstadoDevuelve))
            {
                errorMessage += $"Estado devolución es requerido.<br/>";
                isValid = false;
            }

            return isValid;
        }
        private async Task<bool> ValidarBajaDispositivo()
        {
            bool isValid = true;
            errorMessage = string.Empty;
            if (ModelAsignacion.FechaBaja == null)
            {
                errorMessage += $"Fecha de baja es requerida.<br/>";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(ModelAsignacion.Comentarios))
            {
                errorMessage += $"Comentarios son requeridos.<br/>";
                isValid = false;
            }

            return isValid;
        }
        private async Task<bool> ValidarFormulario()
        {
            errorMessage = string.Empty;
            switch (accion)
            {
                case "crear":
                    return await ValidarDispositivoNuevo();
                case "editar":
                    return await ValidarEditarDispositivo();
                case "baja":
                    return await ValidarBajaDispositivo();
                case "devolver":
                    return await ValidarDevolverDispositivo();
                case "reportar":
                    return await ValidarBajaDispositivo();
                default:
                    errorMessage = $"Acción no reconocida: {accion}";
                    return false;
            }
        }

        private async Task GuardarAsignacion()
        {
            string msg_success = string.Empty;
            if (await ValidarFormulario())
            {
                using var context = await DbFactory.CreateDbContextAsync();
                using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    if (accion == "crear")
                    {
                        ModelAsignacion.Dispositivo = dispositivos.FirstOrDefault(d => d.DispositivoId == cboDispositivo.Value) ?? new();
                        if (ModelAsignacion.Dispositivo != null)
                        {
                            ModelAsignacion.Dispositivo.CodEstado = "ASIGNA";
                            context.Dispositivos.Update(ModelAsignacion.Dispositivo);
                        }

                        context.Asignaciones.Add(ModelAsignacion);
                        msg_success = $"La asignación se registró correctamente.";
                    }
                    else
                    {
                        var asignacionDb = await context.Asignaciones.FindAsync(
                               ModelAsignacion.AsignacionId,
                               ModelAsignacion.DispositivoId,
                               ModelAsignacion.EmpleadoId);

                        if (asignacionDb == null)
                        {
                            errorMessage = "No se encontró el registro.";
                            return;
                        }

                        if (accion == "editar")
                        {
                            asignacionDb.FechaEntrega = ModelAsignacion.FechaEntrega;
                            asignacionDb.EstadoEntrega = ModelAsignacion.EstadoEntrega;

                            /* ACTUALIZAR ESTADO DEL DISPOSITIVO */
                            if (ModelAsignacion.FechaDevuelve != null)
                            {
                                var dispositivoAsignado = context.Asignaciones
                                    .Any(a => a.DispositivoId != ModelAsignacion.Dispositivo.DispositivoId
                                    && a.Dispositivo.DispositivoId == ModelAsignacion.Dispositivo.DispositivoId
                                    && a.FechaDevuelve == null);

                                if (!dispositivoAsignado)
                                {
                                    ModelAsignacion.Dispositivo.CodEstado = "DEVUELTO";
                                    context.Entry(ModelAsignacion.Dispositivo).State = EntityState.Modified;
                                }
                            }
                            msg_success = $"La asignación se actualizó correctamente.";
                        }
                        else if (accion == "devolver")
                        {
                            asignacionDb.FechaDevuelve = ModelAsignacion.FechaDevuelve;
                            asignacionDb.EstadoDevuelve = ModelAsignacion.EstadoDevuelve;

                            ModelAsignacion.Dispositivo.CodEstado = "DISPO";
                            context.Entry(ModelAsignacion.Dispositivo).State = EntityState.Modified;

                            msg_success = $"El dispositivo se liberó correctamente.";
                        }
                        else if (accion == "reportar")
                        {
                            asignacionDb.FechaPerdida = ModelAsignacion.FechaPerdida;
                            asignacionDb.Comentarios = ModelAsignacion.Comentarios;

                            ModelAsignacion.Dispositivo.CodEstado = "PERDIDO";
                            context.Entry(ModelAsignacion.Dispositivo).State = EntityState.Modified;

                            ModelAsignacion.Empleado.ConteoPerdidas++;
                            context.Entry(ModelAsignacion.Empleado).State = EntityState.Modified;

                            msg_success = $"El dispositivo se reportó como perdido.";
                        }
                        else if (accion == "baja")
                        {
                            asignacionDb.FechaBaja = ModelAsignacion.FechaBaja;
                            asignacionDb.Comentarios = ModelAsignacion.Comentarios;

                            ModelAsignacion.Dispositivo.CodEstado = "BAJA";
                            context.Entry(ModelAsignacion.Dispositivo).State = EntityState.Modified;

                            msg_success = $"El dispositivo se dio de baja.";
                        }

                        context.Entry(asignacionDb).State = EntityState.Modified;                        
                    }
                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    await CargarAsignaciones(context);

                    ModelAsignacion = new();

                    await CerrarModalAsignacion();

                    errorMessage = null;

                    await Swal.FireAsync("Éxito", msg_success, SweetAlertIcon.Success);
                }
                catch (DbUpdateException ex) when (EsErrorClaveDuplicada(ex))
                {
                    await transaction.RollbackAsync();

                    if (ex.InnerException?.Message.IndexOf("UC_Dispositivo_Activo") >= 0) // devuelve -1 si no existe
                    {
                        if (ModelAsignacion.FechaDevuelve == null)
                        {
                            errorMessage = $"No se puede quitar la fecha de devolución porque hay otra asignación para este dispositivo que no tiene fecha de devolución.";
                        }
                        else
                        {
                            errorMessage = $"{ex.Message}";
                        }
                    }
                    else if (ex.InnerException?.Message.IndexOf("UC_Cargador_Activo") >= 0)
                    {
                        errorMessage = $"Ya existe una asignación registrada con Cargador {ModelAsignacion.SerieCargador}";
                    }
                    else
                    {
                        errorMessage = ex.Message;
                        if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;
                    }

                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    errorMessage = ex.Message;
                    if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;

                    Debug.WriteLine($"Error al guardar asignación: {ex.Message}");
                }
            }
        }
        private static bool EsErrorClaveDuplicada(DbUpdateException ex)
        {
            // Códigos de error de SQL Server para clave duplicada: 2601 (índice único) y 2627 (restricción UNIQUE/PK)
            if (ex.InnerException is SqlException sqlEx)
            {
                return sqlEx.Number == 2601 || sqlEx.Number == 2627;
            }
            return false;
        }


        private async Task ConfirmarEliminacion(Asignaciones asignacionSeleccionada)
        {
            SweetAlertResult result = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = $"¿Eliminar la asignación?",
                Text = $"{asignacionSeleccionada.Empleado.Nombres} {asignacionSeleccionada.Empleado.Apellidos} <br/>" +
                $"Dispositivo: {asignacionSeleccionada.Dispositivo.Dispositivo}",
                Icon = SweetAlertIcon.Warning,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, eliminar",
                CancelButtonText = "Cancelar"
            });

            if (result.IsConfirmed)
            {
                try
                {
                    using var context = await DbFactory.CreateDbContextAsync();

                    context.Asignaciones.Remove(asignacionSeleccionada);
                    int rowsAffected = await context.SaveChangesAsync();

                    if (rowsAffected > 0)
                    {
                        asignaciones?.Remove(asignacionSeleccionada);
                        StateHasChanged();
                    }

                    await Swal.FireAsync("Eliminado", $"La asignación fue eliminada.", SweetAlertIcon.Success);

                }
                catch (Exception ex)
                {
                    await Swal.FireAsync("Error", $"Error al eliminar la asignación: {ex.Message}", SweetAlertIcon.Error);
                    return;
                }
            }
        }
       


    }
}

