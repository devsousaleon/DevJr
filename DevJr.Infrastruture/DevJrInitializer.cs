using DevJr.Entity;
using System.Data.Entity;
using System.Linq;

namespace DevJr.Infrastruture
{
    public class DevJrInitializer : CreateDatabaseIfNotExists<DevJrContext>
    {
        protected override void Seed(DevJrContext context)
        {
            InsertUsuario(context);
            InsertEstado(context);
            InsertCidade(context);           

            base.Seed(context);
        }


        private void InsertUsuario(DevJrContext context)
        {
            if (context.Usuario.Count<Usuario>() == 0)
            {
                context.Usuario.Add(new Usuario
                {
                    NomeUsuario = "Admin",
                    SenhaUsuario = "$2a$11$Xm2oX6HlyIUfSiZFt1GdOO5Kc7uy1r8NrtqfnhXCUhkAxJ.Z4e82O"
                });
            }
            context.SaveChanges();
        }

        private void InsertEstado(DevJrContext context)
        {
            if (context.Estado.Count<Estado>() == 0)
            {
                context.Estado.Add(new Estado
                {
                    Nome = "Minas Gerais",
                    UF = "MG"
                });
                context.Estado.Add(new Estado
                {
                    Nome = "São Paulo",
                    UF = "SP"
                });
                context.Estado.Add(new Estado
                {
                    Nome = "Rio de Janeiro",
                    UF = "RJ"
                });
                context.Estado.Add(new Estado
                {
                    Nome = "Bahia",
                    UF = "BA"
                });
            }

            context.SaveChanges();
        }

        private void InsertCidade(DevJrContext context)
        {
            if (context.Cidade.Count<Cidade>() == 0)
            {
                context.Cidade.Add(new Cidade
                {
                    Nome = "Divinópolis",
                    IdEstado = 1
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Nova Serrana",
                    IdEstado = 1
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Tarumirim",
                    IdEstado = 1
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Santa Luzia",
                    IdEstado = 1
                });

                context.Cidade.Add(new Cidade
                {
                    Nome = "São Paulo",
                    IdEstado = 2
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Campinas",
                    IdEstado = 2
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Sorocaba",
                    IdEstado = 2
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Guarulhos",
                    IdEstado = 2
                });


                context.Cidade.Add(new Cidade
                {
                    Nome = "Rio de Janeiro",
                    IdEstado = 3
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Nova Iguaçu",
                    IdEstado = 3
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Guapimirim",
                    IdEstado = 3
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Duque de Caxias",
                    IdEstado = 3
                });
                
                
                context.Cidade.Add(new Cidade
                {
                    Nome = "Caetité",
                    IdEstado = 4
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Lençois",
                    IdEstado = 4
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Itarantim",
                    IdEstado = 4
                });
                context.Cidade.Add(new Cidade
                {
                    Nome = "Juazeiro",
                    IdEstado = 4
                });
            }
            context.SaveChanges();
        }
    }
}