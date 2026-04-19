using daw_back.Models.Entities;
using daw_back.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Data.Seed
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, CancellationToken cancellationToken = default)
        {
            await context.Database.MigrateAsync(cancellationToken);

            var idiomaEs = await AsegurarIdiomaAsync(context, "es", "Español", cancellationToken);
            var idiomaEn = await AsegurarIdiomaAsync(context, "en", "English", cancellationToken);

            await AsegurarUsuarioAdminAsync(context, cancellationToken);
            await AsegurarZonasBaseAsync(context, idiomaEs.Id, idiomaEn.Id, cancellationToken);
            await AsegurarReglasAperturaBaseAsync(context, cancellationToken);
            await AsegurarCatalogoAsync(context, idiomaEs.Id, idiomaEn.Id, cancellationToken);
        }

        private static async Task<Idioma> AsegurarIdiomaAsync(AppDbContext context, string codigo, string nombre, CancellationToken cancellationToken)
        {
            var idioma = await context.Idiomas.FirstOrDefaultAsync(x => x.Codigo == codigo, cancellationToken);
            if (idioma is not null)
            {
                return idioma;
            }

            idioma = new Idioma
            {
                Id = Guid.NewGuid(),
                Codigo = codigo,
                Nombre = nombre,
                EstaActivo = true
            };

            context.Idiomas.Add(idioma);
            await context.SaveChangesAsync(cancellationToken);
            return idioma;
        }

        private static async Task AsegurarUsuarioAdminAsync(AppDbContext context, CancellationToken cancellationToken)
        {
            var existe = await context.UsuariosAdmin.AnyAsync(x => x.Email == "admin@restaurante.com", cancellationToken);
            if (existe)
            {
                return;
            }

            var admin = new UsuarioAdmin
            {
                Id = Guid.NewGuid(),
                Nombre = "Admin",
                Email = "admin@restaurante.com",
                Rol = AdminUsuarioRol.Admin,
                EstaActivo = true,
                CreadoEl = DateTime.UtcNow,
                ModificadoEl = DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<UsuarioAdmin>();
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin123*");

            context.UsuariosAdmin.Add(admin);
            await context.SaveChangesAsync(cancellationToken);
        }

        private static async Task AsegurarZonasBaseAsync(AppDbContext context, Guid idiomaEsId, Guid idiomaEnId, CancellationToken cancellationToken)
        {
            var zonas = new[]
            {
                new { Codigo = "CALLE", Capacidad = 20, Orden = 1, NombreEs = "Calle", NombreEn = "Street", DescripcionEs = "Zona exterior en calle", DescripcionEn = "Outdoor street area" },
                new { Codigo = "SALON", Capacidad = 40, Orden = 2, NombreEs = "Salón", NombreEn = "Main room", DescripcionEs = "Salón principal", DescripcionEn = "Main dining room" },
                new { Codigo = "TERRAZA_INTERIOR", Capacidad = 30, Orden = 3, NombreEs = "Terraza interior", NombreEn = "Indoor terrace", DescripcionEs = "Zona interior tipo terraza", DescripcionEn = "Indoor terrace-like area" }
            };

            foreach (var zonaBase in zonas)
            {
                var zona = await context.Zonas
                    .Include(x => x.Traducciones)
                    .FirstOrDefaultAsync(x => x.Codigo == zonaBase.Codigo, cancellationToken);

                if (zona is null)
                {
                    zona = new Zona
                    {
                        Id = Guid.NewGuid(),
                        Codigo = zonaBase.Codigo,
                        Capacidad = zonaBase.Capacidad,
                        NumOrdenacion = zonaBase.Orden,
                        EstaActivo = true,
                        CreadoEl = DateTime.UtcNow,
                        ModificadoEl = DateTime.UtcNow,
                        Traducciones =
                        [
                            new ZonaTraduccion
                            {
                                Id = Guid.NewGuid(),
                                IdiomaId = idiomaEsId,
                                Nombre = zonaBase.NombreEs,
                                Descripcion = zonaBase.DescripcionEs
                            },
                            new ZonaTraduccion
                            {
                                Id = Guid.NewGuid(),
                                IdiomaId = idiomaEnId,
                                Nombre = zonaBase.NombreEn,
                                Descripcion = zonaBase.DescripcionEn
                            }
                        ]
                    };

                    context.Zonas.Add(zona);
                    await context.SaveChangesAsync(cancellationToken);
                }
            }
        }

        private static async Task AsegurarReglasAperturaBaseAsync(AppDbContext context, CancellationToken cancellationToken)
        {
            if (await context.ReglasApertura.AnyAsync(cancellationToken))
            {
                return;
            }

            var reglas = new List<ReglasApertura>();
            foreach (var dia in Enum.GetValues<DayOfWeek>())
            {
                reglas.Add(new ReglasApertura
                {
                    Id = Guid.NewGuid(),
                    DiaSemana = dia,
                    TipoServicio = TipoReserva.Comida,
                    HorarioApertura = new TimeOnly(13, 0),
                    HorarioCierre = new TimeOnly(16, 0),
                    EstaActivo = true,
                    CreadoEl = DateTime.UtcNow,
                    ModificadoEl = DateTime.UtcNow
                });

                reglas.Add(new ReglasApertura
                {
                    Id = Guid.NewGuid(),
                    DiaSemana = dia,
                    TipoServicio = TipoReserva.Cena,
                    HorarioApertura = new TimeOnly(20, 0),
                    HorarioCierre = new TimeOnly(23, 0),
                    EstaActivo = true,
                    CreadoEl = DateTime.UtcNow,
                    ModificadoEl = DateTime.UtcNow
                });
            }

            context.ReglasApertura.AddRange(reglas);
            await context.SaveChangesAsync(cancellationToken);
        }

        private static async Task AsegurarCatalogoAsync(AppDbContext context, Guid idiomaEsId, Guid idiomaEnId, CancellationToken cancellationToken)
        {
            if (await context.Categorias.AnyAsync(cancellationToken))
            {
                return;
            }

            var alergenosBase = new[]
            {
                new { Codigo = "GLUTEN", NombreEs = "Gluten", NombreEn = "Gluten" },
                new { Codigo = "LACTEOS", NombreEs = "Lácteos", NombreEn = "Dairy" },
                new { Codigo = "HUEVO", NombreEs = "Huevo", NombreEn = "Egg" },
                new { Codigo = "PESCADO", NombreEs = "Pescado", NombreEn = "Fish" },
                new { Codigo = "MARISCO", NombreEs = "Marisco", NombreEn = "Seafood" },
                new { Codigo = "FRUTOS_SECOS", NombreEs = "Frutos secos", NombreEn = "Nuts" },
                new { Codigo = "SOJA", NombreEs = "Soja", NombreEn = "Soy" },
                new { Codigo = "SULFITOS", NombreEs = "Sulfitos", NombreEn = "Sulfites" }
            };

            var alergenos = new Dictionary<string, Alergeno>();

            foreach (var a in alergenosBase)
            {
                var alergeno = new Alergeno
                {
                    Id = Guid.NewGuid(),
                    Codigo = a.Codigo,
                    NombreEs = a.NombreEs,
                    NombreEn = a.NombreEn,
                    OrdenMostrado = alergenos.Count + 1,
                    EstaActivo = true
                };

                context.Alergenos.Add(alergeno);
                alergenos[a.Codigo] = alergeno;
            }

            await context.SaveChangesAsync(cancellationToken);

            Categoria CrearCategoria(string nombreEs, string nombreEn, int orden)
            {
                var categoria = new Categoria
                {
                    Id = Guid.NewGuid(),
                    NumOrdenacion = orden,
                    EstaActivo = true,
                    CreadoEl = DateTime.UtcNow,
                    ModificadoEl = DateTime.UtcNow,
                    Traducciones =
                    [
                        new CategoriaTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEsId, Nombre = nombreEs },
                        new CategoriaTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEnId, Nombre = nombreEn }
                    ]
                };

                context.Categorias.Add(categoria);
                return categoria;
            }

            var entrantes = CrearCategoria("Entrantes", "Starters", 1);
            var ensaladas = CrearCategoria("Ensaladas", "Salads", 2);
            var pasta = CrearCategoria("Pasta", "Pasta", 3);
            var pizzas = CrearCategoria("Pizzas", "Pizzas", 4);
            var carnes = CrearCategoria("Carnes", "Meats", 5);

            await context.SaveChangesAsync(cancellationToken);

            Subcategoria CrearSub(Categoria categoria, string nombreEs, string nombreEn, int orden)
            {
                var sub = new Subcategoria
                {
                    Id = Guid.NewGuid(),
                    CategoriaId = categoria.Id,
                    NumOrdenacion = orden,
                    EstaActivo = true,
                    CreadoEl = DateTime.UtcNow,
                    ModificadoEl = DateTime.UtcNow,
                    Traducciones =
                    [
                        new SubcategoriaTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEsId, Nombre = nombreEs },
                        new SubcategoriaTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEnId, Nombre = nombreEn }
                    ]
                };

                context.Subcategorias.Add(sub);
                return sub;
            }

            var subEntrantes = CrearSub(entrantes, "General", "General", 1);
            var subEnsaladas = CrearSub(ensaladas, "General", "General", 1);
            var pastaSeca = CrearSub(pasta, "Pasta seca", "Dry pasta", 1);
            var pastaRellena = CrearSub(pasta, "Pasta rellena", "Stuffed pasta", 2);
            var subPizzas = CrearSub(pizzas, "General", "General", 1);
            var subCarnes = CrearSub(carnes, "General", "General", 1);

            await context.SaveChangesAsync(cancellationToken);

            void CrearPlato(
                string nombreEs,
                string nombreEn,
                string descripcionEs,
                string descripcionEn,
                decimal precio,
                Categoria categoria,
                Subcategoria subcategoria,
                params string[] codigosAlergenos)
            {
                var plato = new Plato
                {
                    Id = Guid.NewGuid(),
                    CategoriaId = categoria.Id,
                    SubcategoriaId = subcategoria.Id,
                    Precio = precio,
                    EstaActivo = true,
                    ImageUrl = null,
                    CreadoEl = DateTime.UtcNow,
                    ModificadoEl = DateTime.UtcNow,
                    Traducciones =
                    [
                        new PlatoTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEsId, Nombre = nombreEs, Descripcion = descripcionEs },
                        new PlatoTraduccion { Id = Guid.NewGuid(), IdiomaId = idiomaEnId, Nombre = nombreEn, Descripcion = descripcionEn }
                    ]
                };

                context.Platos.Add(plato);

                foreach (var cod in codigosAlergenos)
                {
                    context.AlergenosPlatos.Add(new AlergenoPlato
                    {
                        PlatoId = plato.Id,
                        AlergenoId = alergenos[cod].Id
                    });
                }
            }

            CrearPlato("Patatas Diábola", "Spicy Potatoes", "Patatas con salsa picante y queso", "Potatoes with spicy sauce and cheese", 10m, entrantes, subEntrantes, "LACTEOS", "GLUTEN");
            CrearPlato("Tabla de quesos", "Cheese board", "Selección de quesos", "Cheese selection", 12.5m, entrantes, subEntrantes, "LACTEOS");
            CrearPlato("Ensalada César", "Caesar Salad", "Lechuga, pollo y salsa césar", "Lettuce, chicken and caesar sauce", 10.5m, ensaladas, subEnsaladas, "GLUTEN");
            CrearPlato("Carbonara", "Carbonara", "Bacon, nata y huevo", "Bacon, cream and egg", 9.5m, pasta, pastaSeca, "GLUTEN", "LACTEOS", "HUEVO");
            CrearPlato("Ravioli de foie", "Foie Ravioli", "Pasta rellena de foie", "Foie stuffed pasta", 17m, pasta, pastaRellena, "GLUTEN", "LACTEOS");
            CrearPlato("Margherita", "Margherita Pizza", "Tomate y mozzarella", "Tomato and mozzarella", 8m, pizzas, subPizzas, "GLUTEN", "LACTEOS");
            CrearPlato("Pizza Carbonara", "Carbonara Pizza", "Bacon, huevo y nata", "Bacon, egg and cream", 10.25m, pizzas, subPizzas, "GLUTEN", "LACTEOS", "HUEVO");
            CrearPlato("Entrecot al Pepe", "Pepper Steak", "Carne con salsa pimienta", "Steak with pepper sauce", 18m, carnes, subCarnes, "GLUTEN");

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
