using BlazorApp1.Models;
using BlazorBootstrap;
using BlazorPagination;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BlazorApp1.Components.Pages
{
    public partial class Dispositivo
    {
        private List<Dispositivos>? dispositivos;
        private Modal modalDispositivo = default!;
        private string titulo = "Titulo Modal";
        private string classDispositivo = string.Empty;
        private Dispositivos ModelDispositivo = new();

        private List<Marcas> marcas = new();
        private List<Modelos> modelos = new();
        private List<Modelos>? modelosByMarca;
        private List<Operadoras> operadoras = new();
        private List<Estados> estados = new();

        private InputSelect<int> cboMarca = default!;
        private InputSelect<int> cboModelo = default!;


        private string? errorMessage;

        private string accion = string.Empty;
        private string caption = "Button";
        private string css_button { get { return accion == "crear" ? "btn btn-success" : "btn btn-info"; } }

        private Modal modalConfirmaEliminar = default!;
        private Dispositivos dispositivoAEliminar = new();

        private Modal modalMensaje = default!;
        private string msg_text = string.Empty;
        private bool msg_success = true;
        private string msg_tittle = "Mensaje";

        private string textoBusqueda = string.Empty;
        private PagedResult<Dispositivos> paginador = new();
        private int currentPage = 1;
        private int pageSize = 25;

        private int operadoraSelected = 0;
        private string estadoSelected = string.Empty;


        protected override async Task OnInitializedAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarDispositivos(context);
            await CargarMarcas(context);
            await CargarModelos(context);
            await CargarOperadoras(context);
            await CargarEstados(context);
        }

        private async Task CargarDispositivos(AppDbContext context)
        {
            try
            {
                IQueryable<Dispositivos> query = context.Dispositivos
                    .Include(d => d.Modelos.Marca).ThenInclude(m => m.Modelos)
                    .Include(d => d.Operadora)
                    .Include(d => d.CodEstadoNavigation)
                    .Include(d => d.Asignaciones);

                // Filtros
                if (operadoraSelected > 0)
                {
                    query = query.Where(d => d.OperadoraId == operadoraSelected);
                }
                if (!string.IsNullOrWhiteSpace(estadoSelected))
                {
                    query = query.Where(d => d.CodEstado == estadoSelected);
                }

                // Buscar Empleado por Numero, Serie, IMEI_1, IMEI_2, SIM
                if (!string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    query = query.Where(d => d.Serie.Contains(textoBusqueda)
                    || d.IMEI_1.Contains(textoBusqueda)
                    || d.IMEI_2.Contains(textoBusqueda)
                    || d.SIM.Contains(textoBusqueda)
                    || d.Numero.Contains(textoBusqueda)
                    || d.Numero.Contains(textoBusqueda)
                    );
                }

                int skipRecords = (currentPage - 1) * pageSize;

                dispositivos = await query
                    .Skip(skipRecords)
                    .Take(pageSize)
                .ToListAsync();


                int totalRecords = await query.CountAsync();

                paginador = new PagedResult<Dispositivos>
                {
                    Results = dispositivos.ToArray(),
                    CurrentPage = currentPage,
                    PageSize = pageSize,
                    RowCount = totalRecords,
                    PageCount = (int)Math.Ceiling((double)totalRecords / pageSize) // Total de páginas
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar dispositivos: {ex.Message}");
            }
        }

        private async Task CambiarPagina(int nuevaPagina)
        {
            currentPage = nuevaPagina;

            using var context = await DbFactory.CreateDbContextAsync();
            await CargarDispositivos(context);
        }

        private async Task FiltrarDispositivos()
        {
            using var context = await DbFactory.CreateDbContextAsync();
            paginador.Results = null;
            currentPage = 1;
            await CargarDispositivos(context);
        }

        private async Task BuscarDispositivos()
        {
            paginador.Results = null;
            currentPage = 1;
            using var context = await DbFactory.CreateDbContextAsync();
            await CargarDispositivos(context);
        }
        private async Task ManejarKeyUp(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await BuscarDispositivos();
            }
        }

        private async Task LimpiarBusqueda()
        {
            textoBusqueda = string.Empty;
            currentPage = 1;
            await BuscarDispositivos();
        }

        private async Task CargarMarcas(AppDbContext context)
        {
            try
            {
                marcas = await context.Marcas.OrderBy(m => m.Marca).ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar marcas: {ex.Message}");
            }
        }
        private async Task CargarModelos(AppDbContext context)
        {
            try
            {
                modelos = await context.Modelos.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar modelos: {ex.Message}");
            }
        }
        private async Task CargarOperadoras(AppDbContext context)
        {
            try
            {
                operadoras = await context.Operadoras.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar operadoras: {ex.Message}");
            }
        }
        private async Task CargarEstados(AppDbContext context)
        {
            try
            {
                estados = await context.Estados.ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar Estados: {ex.Message}");
            }
        }

        private async Task AbrirModalCrearDispositivo()
        {
            accion = "crear";
            ModelDispositivo = new Dispositivos();
            ModelDispositivo.CodEstado = "DISPO"; // Disponible

            titulo = "Creación de nuevo dispositivo";
            caption = "Crear dispositivo";
            classDispositivo = "bg-success text-white";
            await modalDispositivo.ShowAsync();
        }
        private async Task AbrirModalEditarDispositivo(Dispositivos dispositivo)
        {
            accion = "editar";
            ModelDispositivo = dispositivo;
            modelosByMarca = modelos.Where(m => m.MarcaId == dispositivo.MarcaId).OrderBy(m => m.Modelo).ToList();
            titulo = "Actualización del dispositivo";
            caption = "Actualizar dispositivo";
            classDispositivo = "bg-info text-white";
            await modalDispositivo.ShowAsync();
        }
        private async Task CerrarModalDispositivo()
        {
            modelosByMarca = null;
            errorMessage = null;
            await modalDispositivo.HideAsync();
        }

        private void SetDispositivo()
        {
            try
            {
                string? marca = marcas.Where(m => m.MarcaId == cboMarca.Value).Select(m => m.Marca).FirstOrDefault();
                string? modelo = modelosByMarca?.Where(m => m.ModeloId == cboModelo.Value).Select(m => m.Modelo).FirstOrDefault();
                ModelDispositivo.Dispositivo = $"{marca} {modelo}";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cambiar marca: {ex.Message}");
            }
        }
        private void CambiarMarca()
        {
            modelosByMarca = modelos.Where(m => m.MarcaId == cboMarca.Value).OrderBy(m => m.Modelo).ToList();
            ModelDispositivo.ModeloId = 0;
            SetDispositivo();
        }

        private void CambiarModelo()
        {
            SetDispositivo();
        }


        private void FormularioInvalido(EditContext context)
        {
            //var errores = context.GetValidationMessages();
            //errorMessage = string.Join(", ", errores);
            //Debug.WriteLine("Errores: " + errorMessage);
        }

        private async Task<bool> ValidarDispositivoNuevo()
        {
            bool isValid = false;
            errorMessage = string.Empty;

            if (ModelDispositivo.MarcaId == 0) errorMessage += "Debe seleccionar una Marca";
            if (ModelDispositivo.ModeloId == 0) errorMessage += "Debe seleccionar un Modelo";
            if (ModelDispositivo.OperadoraId == 0) errorMessage += "Debe seleccionar una Operadora";

            try
            {
                using var context = await DbFactory.CreateDbContextAsync();

                var serie = await context.Dispositivos.AnyAsync(d => d.Serie == ModelDispositivo.Serie);
                var imei_1 = await context.Dispositivos.AnyAsync(d => d.IMEI_1 == ModelDispositivo.IMEI_1);
                var imei_2 = await context.Dispositivos.AnyAsync(d => d.IMEI_2 == ModelDispositivo.IMEI_2);
                var sim = await context.Dispositivos.AnyAsync(d => d.SIM == ModelDispositivo.SIM);
                var numero = await context.Dispositivos.AnyAsync(d => d.Numero == ModelDispositivo.Numero);

                if (serie) errorMessage += $"Ya existe un dispositivo registrado con número de Serie {ModelDispositivo.Serie}<br/>";
                if (imei_1) errorMessage += $"Ya existe un dispositivo registrado con IMEI_1 {ModelDispositivo.IMEI_1}<br/>";
                if (imei_2) errorMessage += $"Ya existe un dispositivo registrado con IMEI_2 {ModelDispositivo.IMEI_2}<br/>";
                if (sim) errorMessage += $"Ya existe un dispositivo registrado con SIM {ModelDispositivo.SIM}<br/>";
                if (numero) errorMessage += $"Ya existe un dispositivo registrado con Número telefónico {ModelDispositivo.Numero}<br/>";

                isValid = !(serie || imei_1 || imei_2 || sim || numero);
            }
            catch (Exception ex)
            {
                errorMessage = $"Error al Validar Formulario: {ex.Message}";
                Debug.WriteLine(errorMessage);
            }

            return isValid;
        }
        private async Task<bool> ValidarEditarDispositivo(int dispositivoId)
        {
            bool isValid = false;

            try
            {
                // Creamos una instancia corta del contexto para evitar problemas de concurrencia en Blazor
                using var context = await DbFactory.CreateDbContextAsync();

                var serie = await context.Dispositivos.AnyAsync(d => d.Serie == ModelDispositivo.Serie && d.DispositivoId != dispositivoId);
                var imei_1 = await context.Dispositivos.AnyAsync(d => d.IMEI_1 == ModelDispositivo.IMEI_1 && d.DispositivoId != dispositivoId);
                var imei_2 = await context.Dispositivos.AnyAsync(d => d.IMEI_2 == ModelDispositivo.IMEI_2 && d.DispositivoId != dispositivoId);
                var sim = await context.Dispositivos.AnyAsync(d => d.SIM == ModelDispositivo.SIM && d.DispositivoId != dispositivoId);
                var numero = await context.Dispositivos.AnyAsync(d => d.Numero == ModelDispositivo.Numero && d.DispositivoId != dispositivoId);

                errorMessage = string.Empty;

                if (serie) errorMessage += $"Ya existe un dispositivo registrado con número de Serie {ModelDispositivo.Serie}<br/>";
                if (imei_1) errorMessage += $"Ya existe un dispositivo registrado con IMEI_1 {ModelDispositivo.IMEI_1}<br/>";
                if (imei_2) errorMessage += $"Ya existe un dispositivo registrado con IMEI_2 {ModelDispositivo.IMEI_2}<br/>";
                if (sim) errorMessage += $"Ya existe un dispositivo registrado con SIM {ModelDispositivo.SIM}<br/>";
                if (numero) errorMessage += $"Ya existe un dispositivo registrado con Número telefónico {ModelDispositivo.Numero}<br/>";

                isValid = !(serie || imei_1 || imei_2 || sim || numero);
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
                return await ValidarEditarDispositivo(ModelDispositivo.DispositivoId);
            }
            return false;
        }

        private async Task GuardarDispositivo()
        {
            if (await ValidarFormulario())
            {
                using var context = await DbFactory.CreateDbContextAsync();
                // using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    if (accion == "crear")
                    {
                        ModelDispositivo.Created = DateTime.Now;
                        context.Dispositivos.Add(ModelDispositivo);
                    }
                    else if (accion == "editar")
                    {
                        //context.Dispositivos.Update(ModelDispositivo);
                        context.Entry(ModelDispositivo).State = EntityState.Modified;
                    }

                    await context.SaveChangesAsync();
                    // await transaction.CommitAsync();

                    await CargarDispositivos(context);

                    ModelDispositivo = new();

                    await CerrarModalDispositivo();

                    errorMessage = null;

                    await AbrirModalMensaje($"El dispositivo se " + (accion == "crear" ? "creó" : "actualizó") + " correctamente.", true, "Dispositivo");
                }
                catch (DbUpdateException ex) when (EsErrorClaveDuplicada(ex))
                {
                    // await transaction.RollbackAsync();

                    if (ex.InnerException?.Message.IndexOf("Serie") >= 0)
                    {
                        errorMessage = $"Ya existe un dispositivo registrado con número de Serie {ModelDispositivo.Serie}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("IMEI_1") >= 0)
                    {
                        errorMessage = $"Ya existe un dispositivo registrado con IMEI_1 {ModelDispositivo.IMEI_1}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("IMEI_2") >= 0)
                    {
                        errorMessage = $"Ya existe un dispositivo registrado con IMEI_2 {ModelDispositivo.IMEI_2}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("SIM") >= 0)
                    {
                        errorMessage = $"Ya existe un dispositivo registrado con SIM {ModelDispositivo.SIM}";
                    }
                    else if (ex.InnerException?.Message.IndexOf("Numero") >= 0)
                    {
                        errorMessage = $"Ya existe un dispositivo registrado con Número telefónico {ModelDispositivo.Numero}";
                    }
                    else
                    {
                        errorMessage = ex.Message;
                        if (ex.InnerException?.Message != null) errorMessage += ex.InnerException.Message;
                    }
                }
                catch (Exception ex)
                {
                    // await transaction.RollbackAsync();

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


        private async Task AbrirModalConfirmarEliminacion(Dispositivos dispositivo)
        {
            dispositivoAEliminar = dispositivo;
            await modalConfirmaEliminar.ShowAsync();
        }
        private async Task ConfirmarEliminacion()
        {
            try
            {
                using var context = await DbFactory.CreateDbContextAsync();
                context.Dispositivos.Remove(dispositivoAEliminar);
                await context.SaveChangesAsync();
                await CargarDispositivos(context);
                await AbrirModalMensaje("Se eliminó el dispositivo correctamente.", true, "Eliminar");
                await modalConfirmaEliminar.HideAsync();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                Debug.WriteLine($"Error al eliminar el dispositivo: {ex.Message}");
            }
        }
        private async Task CancelarEliminacion()
        {
            await modalConfirmaEliminar.HideAsync();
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
    }
}
