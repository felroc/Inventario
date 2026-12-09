using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorBootstrap;
using BlazorPagination;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Identity.Client.NativeInterop;
using System.Diagnostics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BlazorApp1.Components.Pages
{
    public partial class Empleado
    {
        private List<Empleados>? empleados;
        private Modal modalEmpleado = default!;
        private string titulo = "Titulo Modal";
        private string classDispositivo = string.Empty;
        private Empleados ModelEmpleado = new();

        private string textoBusqueda = string.Empty;
        private PagedResult<Empleados> paginador = new();
        private int currentPage = 1;
        private int pageSize = 25;

        private string? errorMessage;

        private string accion = string.Empty;
        private string btnCaption = "Button";
        private string css_button { get { return accion == "crear" ? "btn btn-success" : "btn btn-info"; } }

        private Modal modalMensaje = default!;
        private string msg_text = string.Empty;
        private bool msg_success = true;
        private string msg_tittle = "Mensaje";

        private int divisionSelected = 0;
        private int ubicacionSelected = 0;
        private int empresaSelected = 0;

        private List<Empresas> empresas = new List<Empresas>();
        private List<Ubicaciones> ubicaciones = new List<Ubicaciones>();
        private List<Divisiones> divisiones = new List<Divisiones>();

        private InputSelect<int> cboEmpresas = default!;
        private InputSelect<int> cboUbicacion = default!;
        private InputSelect<int> cboDivision = default!;

        private Modal modalConfirmaEliminar = default!;
        private Empleados empleadoAEliminar = new();


        protected override async Task OnInitializedAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();

            await CargarEmpleados(context);
            await CargarEmpresas(context);
            await CargarUbicaciones(context);
            await CargarDivisiones(context);
        }

        private async Task CargarEmpleados(AppDbContext context)
        {
            try
            {
                IQueryable<Empleados> query = context.Empleados
                    .Include(e => e.Ubicacion)
                    .Include(e => e.Division)
                    .Include(e => e.Empresa)
                    .Include(e => e.Asignaciones);                    

                // Filtros
                if (divisionSelected > 0)
                {
                    query = query.Where(d => d.DivisionId == divisionSelected);
                }
                if (ubicacionSelected > 0)
                {
                    query = query.Where(d => d.UbicacionId == ubicacionSelected);
                }
                if (empresaSelected > 0)
                {
                    query = query.Where(d => d.EmpresaId == empresaSelected);
                }

                // Buscar Empleado por Teléfono, Apellido, Correo
                if (!string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    if (textoBusqueda.Replace("-", "").Replace(" ", "").All(char.IsDigit)) // Teléfono
                    {
                        query = query.Where(d => d.Telefono.Contains(textoBusqueda));
                    }
                    else
                    {
                        query = query.Where(d => d.Apellidos.Contains(textoBusqueda) || d.Correo.Contains(textoBusqueda));
                    }
                }

                int skipRecords = (currentPage - 1) * pageSize;

                empleados = await query
                    .Skip(skipRecords)
                    .Take(pageSize)
                    //.Distinct()
                    .ToListAsync();

                int totalRecords = await query.CountAsync();

                paginador = new PagedResult<Empleados>
                {
                    Results = empleados.ToArray(),
                    CurrentPage = currentPage,
                    PageSize = pageSize,
                    RowCount = totalRecords,
                    PageCount = (int)Math.Ceiling((double)totalRecords / pageSize) // Total de páginas
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar empleados: {ex.Message}");
            }
        }

        private async Task CambiarPagina(int nuevaPagina)
        {
            currentPage = nuevaPagina;

            using var context = await DbFactory.CreateDbContextAsync();
            await CargarEmpleados(context);
        }

        private async Task BuscarEmpleados()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();            
            await CargarEmpleados(context);
        }
        private async Task ManejarKeyUp(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await BuscarEmpleados();
            }
        }

        private async Task LimpiarBusqueda()
        {
            textoBusqueda = string.Empty;
            currentPage = 1;
            await BuscarEmpleados();
        }


        private async Task CargarEmpresas(AppDbContext context)
        {
            try
            {
                empresas = await context.Empresas.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar empresas: {ex.Message}");
            }
        }
        private async Task CargarUbicaciones(AppDbContext context)
        {
            try
            {
                ubicaciones = await context.Ubicaciones.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar ubicaciones: {ex.Message}");
            }
        }
        private async Task CargarDivisiones(AppDbContext context)
        {
            try
            {
                divisiones = await context.Divisiones.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar divisiones: {ex.Message}");
            }
        }

        private async Task AbrirModalMensaje(string p_mensaje, bool p_success, string p_titulo)
        {
            msg_text = p_mensaje;
            msg_success = p_success;
            msg_tittle = p_titulo;
            await modalMensaje.ShowAsync();
        }

        private async Task CerrarModalMensaje()
        {
            await modalMensaje.HideAsync();
        }



        private async Task AbrirModalCreacion()
        {
            accion = "crear";
            ModelEmpleado = new Empleados();
            ModelEmpleado.Activo = true;

            titulo = "Registro de nuevo empleado";
            btnCaption = "Registrar empleado";
            classDispositivo = "bg-success text-white";

            await modalEmpleado.ShowAsync();
        }
        private async Task AbrirModalEditar(Empleados empleado)
        {
            accion = "editar";
            ModelEmpleado = empleado;
            titulo = "Actualización del empleado";
            btnCaption = "Actualizar empleado";
            classDispositivo = "bg-info text-white";
            await modalEmpleado.ShowAsync();
        }
        private async Task CerrarModalEmpleado()
        {
            errorMessage = null;
            await modalEmpleado.HideAsync();
        }


        private async Task<bool> ValidarDispositivoNuevo()
        {
            bool isValid = false;

            try
            {
                using var context = await DbFactory.CreateDbContextAsync();

                var correo = await context.Empleados.AnyAsync(d => d.Correo == ModelEmpleado.Correo);
                var telefono = await context.Empleados.AnyAsync(d => d.Telefono == ModelEmpleado.Telefono);
                var usuarioPWST = await context.Empleados.AnyAsync(d => d.UsuarioPWST == ModelEmpleado.UsuarioPWST);

                errorMessage = string.Empty;

                if (correo) errorMessage += $"Ya existe un empleado registrado con el correo {ModelEmpleado.Correo}<br/>";
                if (telefono) errorMessage += $"Ya existe un empleado registrado con el teléfono {ModelEmpleado.Telefono}<br/>";
                if (usuarioPWST) errorMessage += $"Ya existe un empleado registrado con UsuarioPWST {ModelEmpleado.UsuarioPWST}<br/>";

                isValid = !(correo || telefono || usuarioPWST);
            }
            catch (Exception ex)
            {
                errorMessage = $"Error al Validar Formulario: {ex.Message}";
                Debug.WriteLine(errorMessage);
            }

            return isValid;
        }
        private async Task<bool> ValidarEditarDispositivo(int empleadoId)
        {
            bool isValid = false;

            try
            {
                using var context = await DbFactory.CreateDbContextAsync();

                var correo = await context.Empleados.AnyAsync(d => d.Correo == ModelEmpleado.Correo && d.EmpleadoId != empleadoId);
                var telefono = await context.Empleados.AnyAsync(d => d.Telefono == ModelEmpleado.Telefono && d.EmpleadoId != empleadoId);
                var usuarioPWST = await context.Empleados.AnyAsync(d => d.UsuarioPWST == ModelEmpleado.UsuarioPWST && d.EmpleadoId != empleadoId);

                errorMessage = string.Empty;

                if (correo) errorMessage += $"Ya existe un empleado registrado con el correo {ModelEmpleado.Correo}<br/>";
                if (telefono) errorMessage += $"Ya existe un empleado registrado con el teléfono {ModelEmpleado.Telefono}<br/>";
                if (usuarioPWST) errorMessage += $"Ya existe un empleado registrado con UsuarioPWST {ModelEmpleado.UsuarioPWST}<br/>";

                isValid = !(correo || telefono || usuarioPWST);
            }
            catch (Exception ex)
            {
                errorMessage = $"Error al Validar Formulario: {ex.Message}";
                Debug.WriteLine(errorMessage);
            }

            return isValid;
        }
        private async Task<bool> ValidarFormulario()
        {
            if (accion == "crear")
            {
                return await ValidarDispositivoNuevo();
            }
            else if (accion == "editar")
            {
                return await ValidarEditarDispositivo(ModelEmpleado.EmpleadoId);
            }
            return false;
        }
        private async Task GuardarEmpleado()
        {
            if (await ValidarFormulario())
            {
                using var context = await DbFactory.CreateDbContextAsync();
                //using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    if (accion == "crear")
                    {
                        context.Empleados.Add(ModelEmpleado);
                    }
                    else if (accion == "editar")
                    {
                        //context.Empleados.Update(ModelEmpleado);
                        context.Entry(ModelEmpleado).State = EntityState.Modified;
                    }

                    await context.SaveChangesAsync();
                    //await transaction.CommitAsync();

                    await CargarEmpleados(context);

                    ModelEmpleado = new();

                    await CerrarModalEmpleado();

                    errorMessage = null;

                    await AbrirModalMensaje($"El empleado se " + (accion == "crear" ? "creó" : "actualizó") + " correctamente.", true, "Empleado");
                }
                catch (DbUpdateException ex) when (EsErrorClaveDuplicada(ex))
                {
                    //await transaction.RollbackAsync();

                    if (ex.InnerException?.Message.IndexOf("Correo") >= 0)
                    {
                        errorMessage = $"Ya existe un empleado registrado con Correo {ModelEmpleado.Correo}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("Telefono") >= 0)
                    {
                        errorMessage = $"Ya existe un empleado registrado con Dispositivo {ModelEmpleado.Telefono}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("UsuarioPWST") >= 0)
                    {
                        errorMessage = $"Ya existe un empleado registrado con UsuarioPWST {ModelEmpleado.UsuarioPWST}";
                    }
                    else
                    {
                        errorMessage = ex.Message;
                        if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;
                    }
                }
                catch (Exception ex)
                {
                    //await transaction.RollbackAsync();

                    errorMessage = ex.Message;
                    if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;

                    Debug.WriteLine($"Error al guardar el dispositivo: {ex.Message}");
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



        private async Task AbrirModalConfirmarEliminacion(Empleados empleado)
        {
            empleadoAEliminar = empleado;
            await modalConfirmaEliminar.ShowAsync();
        }
        private async Task ConfirmarEliminacion()
        {
            using var context = await DbFactory.CreateDbContextAsync();

            var asignaciones = await context.Asignaciones.AnyAsync(a => a.EmpleadoId == empleadoAEliminar.EmpleadoId);
            if (asignaciones)
            {
                await CancelarEliminacion();
                await AbrirModalMensaje("No se puede eliminar el empleado porque tiene asignaciones asociadas.<br/><br/>Para darle de baja al usuario debe desacativarlo.", false, "Eliminar");
                return;
            }

            try
            {

                context.Empleados.Remove(empleadoAEliminar);
                await context.SaveChangesAsync();
                await CargarEmpleados(context);
                await AbrirModalMensaje("Se eliminó el empleado correctamente.", true, "Eliminar");
                await modalConfirmaEliminar.HideAsync();
            }
            catch (Exception ex)
            {
                await CancelarEliminacion();
                errorMessage = ex.Message;
                if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;
                await AbrirModalMensaje("Error al eliminar el empleado: " + errorMessage, false, "Eliminar");
                Debug.WriteLine($"Error al eliminar el empleado: {errorMessage}");
                errorMessage = null;
            }
        }


        private async Task CancelarEliminacion()
        {
            await modalConfirmaEliminar.HideAsync();
        }



        private async Task FiltrarEmpleados()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarEmpleados(context);
        }


    }
}
