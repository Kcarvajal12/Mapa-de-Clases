using System;
using System.Collections.Generic;
using System.Linq;

namespace ComunidadEducativaPOO
{
    // ==========================
    //  BASE
    // ==========================
    public abstract class MiembroDeLaComunidad
    {
        public int Id { get; }
        public string Nombre { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;

        public abstract string Rol { get; }

        protected MiembroDeLaComunidad(int id, string nombre, string email)
        {
            if (id <= 0) throw new ArgumentException("El Id debe ser mayor que 0.");
            Id = id;

            SetNombre(nombre);
            SetEmail(email);
        }

        public void SetNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");
            Nombre = nombre.Trim();
        }

        public void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Email inválido.");
            Email = email.Trim();
        }

        public virtual string MostrarInfo()
            => $"[{Rol}] Id: {Id} | Nombre: {Nombre} | Email: {Email}";
    }

    // ==========================
    //  HIJOS DIRECTOS
    // ==========================
    public class Estudiante : MiembroDeLaComunidad
    {
        public override string Rol => "Estudiante";

        public string Matricula { get; private set; } = string.Empty;
        public string Carrera { get; private set; } = string.Empty;

        public Estudiante(int id, string nombre, string email, string matricula, string carrera)
            : base(id, nombre, email)
        {
            SetMatricula(matricula);
            SetCarrera(carrera);
        }

        public void SetMatricula(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new ArgumentException("La matrícula no puede estar vacía.");
            Matricula = matricula.Trim().ToUpper();
        }

        public void SetCarrera(string carrera)
        {
            if (string.IsNullOrWhiteSpace(carrera))
                throw new ArgumentException("La carrera no puede estar vacía.");
            Carrera = carrera.Trim();
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Matrícula: {Matricula} | Carrera: {Carrera}";
    }

    public class ExAlumno : MiembroDeLaComunidad
    {
        public override string Rol => "ExAlumno";

        public int AnioGraduacion { get; private set; }
        public string Carrera { get; private set; } = string.Empty;

        public ExAlumno(int id, string nombre, string email, int anioGraduacion, string carrera)
            : base(id, nombre, email)
        {
            SetAnioGraduacion(anioGraduacion);
            SetCarrera(carrera);
        }

        public void SetAnioGraduacion(int anio)
        {
            int actual = DateTime.Now.Year;
            if (anio < 1900 || anio > actual)
                throw new ArgumentException("Año de graduación inválido.");
            AnioGraduacion = anio;
        }

        public void SetCarrera(string carrera)
        {
            if (string.IsNullOrWhiteSpace(carrera))
                throw new ArgumentException("La carrera no puede estar vacía.");
            Carrera = carrera.Trim();
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Graduación: {AnioGraduacion} | Carrera: {Carrera}";
    }

    public class Empleado : MiembroDeLaComunidad
    {
        public override string Rol => "Empleado";

        public string Departamento { get; private set; } = string.Empty;
        public decimal SalarioMensual { get; private set; }
        public DateTime FechaIngreso { get; private set; }

        public Empleado(int id, string nombre, string email, string departamento, decimal salarioMensual, DateTime fechaIngreso)
            : base(id, nombre, email)
        {
            SetDepartamento(departamento);
            SetSalarioMensual(salarioMensual);
            SetFechaIngreso(fechaIngreso);
        }

        public void SetDepartamento(string departamento)
        {
            if (string.IsNullOrWhiteSpace(departamento))
                throw new ArgumentException("El departamento no puede estar vacío.");
            Departamento = departamento.Trim();
        }

        public void SetSalarioMensual(decimal salario)
        {
            if (salario <= 0)
                throw new ArgumentException("El salario debe ser mayor que 0.");
            SalarioMensual = salario;
        }

        public void SetFechaIngreso(DateTime fecha)
        {
            if (fecha > DateTime.Now)
                throw new ArgumentException("La fecha de ingreso no puede ser futura.");
            FechaIngreso = fecha.Date;
        }

        public override string MostrarInfo()
            => base.MostrarInfo() +
               $" | Depto: {Departamento} | Salario: {SalarioMensual:C} | Ingreso: {FechaIngreso:yyyy-MM-dd}";
    }

    // ==========================
    //  SUBTIPOS DE EMPLEADO
    // ==========================
    public class Administrativo : Empleado
    {
        public override string Rol => "Administrativo";

        public string Puesto { get; private set; } = string.Empty;

        public Administrativo(int id, string nombre, string email, string departamento, decimal salarioMensual, DateTime fechaIngreso, string puesto)
            : base(id, nombre, email, departamento, salarioMensual, fechaIngreso)
        {
            SetPuesto(puesto);
        }

        public void SetPuesto(string puesto)
        {
            if (string.IsNullOrWhiteSpace(puesto))
                throw new ArgumentException("El puesto no puede estar vacío.");
            Puesto = puesto.Trim();
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Puesto: {Puesto}";
    }

    public class Docente : Empleado
    {
        public override string Rol => "Docente";

        public string Area { get; private set; } = string.Empty;
        public int HorasClaseSemanales { get; private set; }

        public Docente(int id, string nombre, string email, string departamento, decimal salarioMensual, DateTime fechaIngreso,
                       string area, int horasClaseSemanales)
            : base(id, nombre, email, departamento, salarioMensual, fechaIngreso)
        {
            SetArea(area);
            SetHorasClaseSemanales(horasClaseSemanales);
        }

        public void SetArea(string area)
        {
            if (string.IsNullOrWhiteSpace(area))
                throw new ArgumentException("El área no puede estar vacía.");
            Area = area.Trim();
        }

        public void SetHorasClaseSemanales(int horas)
        {
            if (horas < 0 || horas > 60)
                throw new ArgumentException("Horas semanales inválidas.");
            HorasClaseSemanales = horas;
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Área: {Area} | Horas/Sem: {HorasClaseSemanales}";
    }

    // ==========================
    //  SUBTIPOS DE DOCENTE
    // ==========================
    public class Administrador : Docente
    {
        public override string Rol => "Administrador (Docente)";

        public string Cargo { get; private set; } = string.Empty;

        public Administrador(int id, string nombre, string email, string departamento, decimal salarioMensual, DateTime fechaIngreso,
                             string area, int horasClaseSemanales, string cargo)
            : base(id, nombre, email, departamento, salarioMensual, fechaIngreso, area, horasClaseSemanales)
        {
            SetCargo(cargo);
        }

        public void SetCargo(string cargo)
        {
            if (string.IsNullOrWhiteSpace(cargo))
                throw new ArgumentException("El cargo no puede estar vacío.");
            Cargo = cargo.Trim();
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Cargo: {Cargo}";
    }

    public class Maestro : Docente
    {
        public override string Rol => "Maestro";

        public string Nivel { get; private set; } = string.Empty; // Primaria/Secundaria/Técnico

        public Maestro(int id, string nombre, string email, string departamento, decimal salarioMensual, DateTime fechaIngreso,
                       string area, int horasClaseSemanales, string nivel)
            : base(id, nombre, email, departamento, salarioMensual, fechaIngreso, area, horasClaseSemanales)
        {
            SetNivel(nivel);
        }

        public void SetNivel(string nivel)
        {
            if (string.IsNullOrWhiteSpace(nivel))
                throw new ArgumentException("El nivel no puede estar vacío.");
            Nivel = nivel.Trim();
        }

        public override string MostrarInfo()
            => base.MostrarInfo() + $" | Nivel: {Nivel}";
    }

    // ==========================
    //  APP (CRUD)
    // ==========================
    internal class Program
    {
        static readonly List<MiembroDeLaComunidad> _miembros = new();

        static void Main()
        {
            Console.Title = "CRUD - Comunidad Educativa (POO)";
            Seed();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== COMUNIDAD EDUCATIVA (CRUD) =====");
                Console.WriteLine("1) Registrar miembro");
                Console.WriteLine("2) Listar miembros");
                Console.WriteLine("3) Buscar por Id");
                Console.WriteLine("4) Editar miembro");
                Console.WriteLine("5) Eliminar miembro");
                Console.WriteLine("6) Listar por tipo");
                Console.WriteLine("0) Salir");
                Console.Write("Opción: ");

                string op = Console.ReadLine() ?? "";

                try
                {
                    switch (op)
                    {
                        case "1": Registrar(); break;
                        case "2": Listar(_miembros); Pause(); break;
                        case "3": Buscar(); break;
                        case "4": Editar(); break;
                        case "5": Eliminar(); break;
                        case "6": ListarPorTipo(); break;
                        case "0": return;
                        default:
                            Console.WriteLine("Opción inválida.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nERROR: {ex.Message}");
                    Pause();
                }
            }
        }

        static void Seed()
        {
            _miembros.Add(new Estudiante(1, "Kendra Carvajal", "kendra@gmail.com", "2026-001", "Software"));
            _miembros.Add(new ExAlumno(2, "Luis Pérez", "luis@gmail.com", 2022, "Redes"));
            _miembros.Add(new Administrativo(3, "Ana Gómez", "ana@gmail.com", "Administración", 35000m, new DateTime(2021, 5, 10), "Asistente"));
            _miembros.Add(new Maestro(4, "Carlos Díaz", "carlos@gmail.com", "Docencia", 50000m, new DateTime(2020, 2, 1), "Programación", 20, "Técnico"));
            _miembros.Add(new Administrador(5, "María López", "maria@gmail.com", "Docencia", 65000m, new DateTime(2019, 1, 15), "Gestión Académica", 10, "Coordinadora"));
        }

        static void Registrar()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR ===");
            Console.WriteLine("Tipos:");
            Console.WriteLine("1) Estudiante");
            Console.WriteLine("2) ExAlumno");
            Console.WriteLine("3) Administrativo");
            Console.WriteLine("4) Maestro");
            Console.WriteLine("5) Administrador (Docente)");
            Console.Write("Elige tipo: ");
            string tipo = Console.ReadLine() ?? "";

            int id = ReadInt("Id: ");
            if (_miembros.Any(m => m.Id == id)) throw new Exception("Ya existe un miembro con ese Id.");

            string nombre = ReadString("Nombre: ");
            string email = ReadString("Email: ");

            MiembroDeLaComunidad nuevo = tipo switch
            {
                "1" => new Estudiante(
                    id, nombre, email,
                    ReadString("Matrícula: "),
                    ReadString("Carrera: ")
                ),
                "2" => new ExAlumno(
                    id, nombre, email,
                    ReadInt("Año graduación: "),
                    ReadString("Carrera: ")
                ),
                "3" => new Administrativo(
                    id, nombre, email,
                    ReadString("Departamento: "),
                    ReadDecimal("Salario mensual: "),
                    ReadDate("Fecha ingreso (yyyy-mm-dd): "),
                    ReadString("Puesto: ")
                ),
                "4" => new Maestro(
                    id, nombre, email,
                    ReadString("Departamento: "),
                    ReadDecimal("Salario mensual: "),
                    ReadDate("Fecha ingreso (yyyy-mm-dd): "),
                    ReadString("Área: "),
                    ReadInt("Horas clase semanales: "),
                    ReadString("Nivel (Primaria/Secundaria/Técnico): ")
                ),
                "5" => new Administrador(
                    id, nombre, email,
                    ReadString("Departamento: "),
                    ReadDecimal("Salario mensual: "),
                    ReadDate("Fecha ingreso (yyyy-mm-dd): "),
                    ReadString("Área: "),
                    ReadInt("Horas clase semanales: "),
                    ReadString("Cargo: ")
                ),
                _ => throw new Exception("Tipo inválido.")
            };

            _miembros.Add(nuevo);
            Console.WriteLine("\nRegistrado ✅");
            Pause();
        }

        static void Listar(List<MiembroDeLaComunidad> lista)
        {
            Console.Clear();
            Console.WriteLine("=== LISTA ===\n");

            if (!lista.Any())
            {
                Console.WriteLine("No hay registros.");
                return;
            }

            foreach (var m in lista.OrderBy(x => x.Id))
                Console.WriteLine(m.MostrarInfo());
        }

        static void Buscar()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR POR ID ===");
            int id = ReadInt("Id: ");

            var m = _miembros.FirstOrDefault(x => x.Id == id);
            Console.WriteLine();

            if (m is null) Console.WriteLine("No encontrado.");
            else Console.WriteLine(m.MostrarInfo());

            Pause();
        }

        static void Editar()
        {
            Console.Clear();
            Console.WriteLine("=== EDITAR ===");
            int id = ReadInt("Id: ");

            var m = _miembros.FirstOrDefault(x => x.Id == id);
            if (m is null) { Console.WriteLine("No encontrado."); Pause(); return; }

            Console.WriteLine("\nActual: " + m.MostrarInfo());
            Console.WriteLine("\n(Deja vacío para no cambiar)");

            string nombre = ReadStringAllowEmpty("Nuevo nombre: ");
            if (!string.IsNullOrWhiteSpace(nombre)) m.SetNombre(nombre);

            string email = ReadStringAllowEmpty("Nuevo email: ");
            if (!string.IsNullOrWhiteSpace(email)) m.SetEmail(email);

            switch (m)
            {
                case Estudiante e:
                    string mat = ReadStringAllowEmpty("Nueva matrícula: ");
                    if (!string.IsNullOrWhiteSpace(mat)) e.SetMatricula(mat);

                    string carr = ReadStringAllowEmpty("Nueva carrera: ");
                    if (!string.IsNullOrWhiteSpace(carr)) e.SetCarrera(carr);
                    break;

                case ExAlumno x:
                    string anioTxt = ReadStringAllowEmpty("Nuevo año graduación: ");
                    if (!string.IsNullOrWhiteSpace(anioTxt))
                    {
                        if (!int.TryParse(anioTxt, out int anio)) throw new Exception("Año inválido.");
                        x.SetAnioGraduacion(anio);
                    }

                    string carr2 = ReadStringAllowEmpty("Nueva carrera: ");
                    if (!string.IsNullOrWhiteSpace(carr2)) x.SetCarrera(carr2);
                    break;

                case Administrativo a:
                    string puesto = ReadStringAllowEmpty("Nuevo puesto: ");
                    if (!string.IsNullOrWhiteSpace(puesto)) a.SetPuesto(puesto);
                    EditarCamposEmpleado(a);
                    break;

                case Maestro ma:
                    string nivel = ReadStringAllowEmpty("Nuevo nivel: ");
                    if (!string.IsNullOrWhiteSpace(nivel)) ma.SetNivel(nivel);
                    EditarCamposDocente(ma);
                    break;

                case Administrador ad:
                    string cargo = ReadStringAllowEmpty("Nuevo cargo: ");
                    if (!string.IsNullOrWhiteSpace(cargo)) ad.SetCargo(cargo);
                    EditarCamposDocente(ad);
                    break;

                case Docente d:
                    EditarCamposDocente(d);
                    break;

                case Empleado emp:
                    EditarCamposEmpleado(emp);
                    break;
            }

            Console.WriteLine("\nActualizado ✅");
            Pause();
        }

        static void EditarCamposEmpleado(Empleado emp)
        {
            string dep = ReadStringAllowEmpty("Nuevo departamento: ");
            if (!string.IsNullOrWhiteSpace(dep)) emp.SetDepartamento(dep);

            string salTxt = ReadStringAllowEmpty("Nuevo salario mensual: ");
            if (!string.IsNullOrWhiteSpace(salTxt))
            {
                if (!decimal.TryParse(salTxt, out decimal sal)) throw new Exception("Salario inválido.");
                emp.SetSalarioMensual(sal);
            }

            string fechaTxt = ReadStringAllowEmpty("Nueva fecha ingreso (yyyy-mm-dd): ");
            if (!string.IsNullOrWhiteSpace(fechaTxt))
            {
                if (!DateTime.TryParse(fechaTxt, out DateTime fecha)) throw new Exception("Fecha inválida.");
                emp.SetFechaIngreso(fecha);
            }
        }

        static void EditarCamposDocente(Docente d)
        {
            EditarCamposEmpleado(d);

            string area = ReadStringAllowEmpty("Nueva área: ");
            if (!string.IsNullOrWhiteSpace(area)) d.SetArea(area);

            string horasTxt = ReadStringAllowEmpty("Nuevas horas/semana: ");
            if (!string.IsNullOrWhiteSpace(horasTxt))
            {
                if (!int.TryParse(horasTxt, out int horas)) throw new Exception("Horas inválidas.");
                d.SetHorasClaseSemanales(horas);
            }
        }

        static void Eliminar()
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR ===");
            int id = ReadInt("Id: ");

            var m = _miembros.FirstOrDefault(x => x.Id == id);
            if (m is null) { Console.WriteLine("No encontrado."); Pause(); return; }

            Console.WriteLine("\n" + m.MostrarInfo());
            Console.Write("¿Seguro que deseas eliminar? (S/N): ");
            string r = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (r == "S")
            {
                _miembros.Remove(m);
                Console.WriteLine("Eliminado ✅");
            }
            else
            {
                Console.WriteLine("Cancelado.");
            }

            Pause();
        }

        static void ListarPorTipo()
        {
            Console.Clear();
            Console.WriteLine("=== LISTAR POR TIPO ===");
            Console.WriteLine("1) Estudiante");
            Console.WriteLine("2) ExAlumno");
            Console.WriteLine("3) Empleados (todos)");
            Console.WriteLine("4) Administrativo");
            Console.WriteLine("5) Docentes (todos)");
            Console.WriteLine("6) Maestro");
            Console.WriteLine("7) Administrador (Docente)");
            Console.Write("Opción: ");

            string op = Console.ReadLine() ?? "";

            List<MiembroDeLaComunidad> filtro = op switch
            {
                "1" => _miembros.Where(m => m is Estudiante).ToList(),
                "2" => _miembros.Where(m => m is ExAlumno).ToList(),
                "3" => _miembros.Where(m => m is Empleado).ToList(),
                "4" => _miembros.Where(m => m is Administrativo).ToList(),
                "5" => _miembros.Where(m => m is Docente).ToList(),
                "6" => _miembros.Where(m => m is Maestro).ToList(),
                "7" => _miembros.Where(m => m is Administrador).ToList(),
                _ => throw new Exception("Opción inválida.")
            };

            Listar(filtro);
            Pause();
        }

        // ==========================
        //  HELPERS
        // ==========================
        static void Pause()
        {
            Console.WriteLine("\nPresiona una tecla para continuar...");
            Console.ReadKey();
        }

        static string ReadString(string label)
        {
            while (true)
            {
                Console.Write(label);
                string s = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("No puede estar vacío.\n");
            }
        }

        static string ReadStringAllowEmpty(string label)
        {
            Console.Write(label);
            return (Console.ReadLine() ?? "").Trim();
        }

        static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write(label);
                if (int.TryParse(Console.ReadLine(), out int value)) return value;
                Console.WriteLine("Número inválido.\n");
            }
        }

        static decimal ReadDecimal(string label)
        {
            while (true)
            {
                Console.Write(label);
                if (decimal.TryParse(Console.ReadLine(), out decimal value)) return value;
                Console.WriteLine("Decimal inválido. Ej: 35000\n");
            }
        }

        static DateTime ReadDate(string label)
        {
            while (true)
            {
                Console.Write(label);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime d)) return d.Date;
                Console.WriteLine("Fecha inválida. Ej: 2024-06-15\n");
            }
        }
    }
}
