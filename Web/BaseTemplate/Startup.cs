using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(BaseTemplate.Startup))]
namespace BaseTemplate
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
           
            ConfigureAuth(app);
          //  app.MapSignalR();
        }
    }
}
