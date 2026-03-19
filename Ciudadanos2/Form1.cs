using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Ciudadanos2
{
    public partial class Form1 : Form
    {
        private GestorArchivos _gestor;

        public Form1()
        {
            InitializeComponent();
            _gestor = new GestorArchivos(); // Iniciamos el gestor al abrir el programa
        }

        // Botón Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);

            Ciudadano nuevoCiudadano = new Ciudadano(id, nombre, edad);
            _gestor.GuardarCiudadanoAlFinal(nuevoCiudadano);

            MessageBox.Show("¡Ciudadano guardado en datos y en índice!");
            txtId.Clear(); txtNombre.Clear(); txtEdad.Clear();
        }

        // Botón Buscar Secuencial (El lento)
        private void btnBuscarSecuencial_Click(object sender, EventArgs e)
        {
            int idBuscar = int.Parse(txtBuscarId.Text);

            Stopwatch reloj = Stopwatch.StartNew(); // Inicia cronómetro
            Ciudadano? encontrado = _gestor.BuscarSecuencial(idBuscar);
            reloj.Stop(); // Detiene cronómetro

            MostrarResultado("Secuencial", encontrado, reloj.ElapsedTicks);
        }

        // Botón Buscar Indexado (El rápido - Nivel 2)
        private void btnBuscarIndexado_Click(object sender, EventArgs e)
        {
            int idBuscar = int.Parse(txtBuscarId.Text);

            Stopwatch reloj = Stopwatch.StartNew();
            Ciudadano? encontrado = _gestor.BuscarIndexado(idBuscar);
            reloj.Stop();

            MostrarResultado("Indexado", encontrado, reloj.ElapsedTicks);
        }

        // Método auxiliar para no repetir código en los labels
        private void MostrarResultado(string metodo, Ciudadano? c, long ticks)
        {
            if (c != null)
            {
                lblResultado.Text = $"Método {metodo}:\nEncontrado: {c.Value.Nombre} (Edad: {c.Value.Edad})\nTiempo: {ticks} ticks";
            }
            else
            {
                lblResultado.Text = $"Método {metodo}: Ciudadano no encontrado.\nTiempo: {ticks} ticks";
            }
        }
        // Agrega esto arriba con las otras variables de tu Form1
        // Si tu SQL Server tiene contraseña, la cadena cambia, pero esta es la típica para SQLEXPRESS local.
        private string _cadenaConexion = @"Server=192.168.100.72\SQLEXPRESS;Database=proyecto;User Id=sa;Password=0987;Trusted_Connection=True;TrustServerCertificate=True;";
        private string _pathDatos = "datos_ciudadanos.dat";

        // Doble clic en btnMigrar
        private async void btnMigrar_Click(object sender, EventArgs e)
        {
            btnMigrar.Enabled = false; // Bloqueamos el botón mientras carga

            MigradorSql migrador = new MigradorSql(_cadenaConexion);
            await migrador.MigrarDesdeArchivo(_pathDatos);

            MessageBox.Show("¡Migración a SQL Server completada con éxito!");
            btnMigrar.Enabled = true;
        }

private async void btnCargarSQL_Click(object sender, EventArgs e)
    {
        MigradorSql migrador = new MigradorSql(_cadenaConexion);
        List<Ciudadano> datosBD = await migrador.ObtenerDatosDesdeSQL();

        // TRUCO DEFINITIVO: Convertimos la lista a un objeto genérico muy simple
        // que el DataGridView sí sabe dibujar automáticamente.
        var datosParaTabla = datosBD.Select(c => new {
            Identificador = c.Id,
            NombreCompleto = c.Nombre,
            Edad = c.Edad
        }).ToList();

        dgvDatosSQL.DataSource = null;
        dgvDatosSQL.AutoGenerateColumns = true;

        // Le pasamos la lista "traducida"
        dgvDatosSQL.DataSource = datosParaTabla;

        MessageBox.Show($"Se encontraron {datosBD.Count} registros en SQL.");
    }

}




}
