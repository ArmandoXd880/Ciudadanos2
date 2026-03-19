using System.Runtime.InteropServices;
using System.Text;

namespace Ciudadanos2
{
    // 1. La estructura exacta que pide la práctica
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public record struct Ciudadano
    {
        public int Id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
        public string Nombre;
        public int Edad;

        public Ciudadano(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public static int Size => Marshal.SizeOf<Ciudadano>();
    }


    public class GestorArchivos
    {
        private readonly string _pathDatos = "datos_ciudadanos.dat";
        private readonly string _pathIndice = "datos_ciudadanos.idx";

        // El índice en memoria (Id -> Posición)
        private Dictionary<int, int> _indice = new Dictionary<int, int>();

        public GestorArchivos()
        {
            CargarIndice();
        }

        // Lee el archivo .idx al iniciar el programa
        private void CargarIndice()
        {
            if (!File.Exists(_pathIndice)) return;
            using var fs = new FileStream(_pathIndice, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs);
            while (fs.Position < fs.Length)
            {
                int id = reader.ReadInt32();
                int posicion = reader.ReadInt32();
                _indice[id] = posicion; // Mapear Id -> Posicion
            }
        }

        public void GuardarCiudadanoAlFinal(Ciudadano c)
        {
            // Escribir en el archivo de datos principal
            using var fs = new FileStream(_pathDatos, FileMode.OpenOrCreate, FileAccess.Write);

            // Calculamos que la nueva posición será al final del archivo
            int nuevaPosicion = (int)(fs.Length / Ciudadano.Size);
            long offset = (long)nuevaPosicion * Ciudadano.Size;
            fs.Seek(offset, SeekOrigin.Begin);

            using var writer = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true);
            writer.Write(c.Id);
            writer.Write(c.Nombre.PadRight(50).ToCharArray());
            writer.Write(c.Edad);

            // TAREA NIVEL 2: Guardar también en el archivo .idx
            _indice[c.Id] = nuevaPosicion; // Actualizar en memoria
            using var fsIdx = new FileStream(_pathIndice, FileMode.Append, FileAccess.Write);
            using var writerIdx = new BinaryWriter(fsIdx);
            writerIdx.Write(c.Id);
            writerIdx.Write(nuevaPosicion);
        }

        // TAREA NIVEL 2: Búsqueda Indexada (Optimizada)
        public Ciudadano? BuscarIndexado(int idBuscado)
        {
            // Consultamos el índice en memoria
            if (!_indice.TryGetValue(idBuscado, out int posicionExacta)) return null;

            using var fs = new FileStream(_pathDatos, FileMode.Open, FileAccess.Read);
            long offset = (long)posicionExacta * Ciudadano.Size;
            fs.Seek(offset, SeekOrigin.Begin); // Salto directo

            using var reader = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true);
            int id = reader.ReadInt32();
            string nombre = new string(reader.ReadChars(50)).TrimEnd();
            int edad = reader.ReadInt32();

            return new Ciudadano(id, nombre, edad);
        }

        // Método viejo (Nivel 1) necesario para comparar tiempos en el reporte
        public Ciudadano? BuscarSecuencial(int idBuscado)
        {
            if (!File.Exists(_pathDatos)) return null;
            using var fs = new FileStream(_pathDatos, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true);

            while (fs.Position < fs.Length)
            {
                int id = reader.ReadInt32();
                string nombre = new string(reader.ReadChars(50)).TrimEnd();
                int edad = reader.ReadInt32();

                if (id == idBuscado) return new Ciudadano(id, nombre, edad);
            }
            return null; // No lo encontró
        }
    }
}
