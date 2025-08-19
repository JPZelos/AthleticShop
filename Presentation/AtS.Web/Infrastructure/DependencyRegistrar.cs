using AtS.Core.Infrastructure;
using AtS.Core.Infrastructure.DependencyManagement;
using AtS.Services.Orders;
using AtS.Web.Factories;
using Autofac;

namespace AtS.Web.Infrastructure
{
    public class DependencyRegistrar : IDependencyRegistrar
    {
        #region Implementation of IDependencyRegistrar

        public void Register(ContainerBuilder builder, ITypeFinder typeFinder) {

            //Factories
            builder.RegisterType<ShoppingCartModelFactory>().As<IShoppingCartModelFactory>().InstancePerLifetimeScope();
        }

        public int Order => 1;

        #endregion
    }
}