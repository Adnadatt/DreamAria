using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(AmusementPark.Startup))]
namespace AmusementPark
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
