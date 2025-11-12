using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ninject.Modules;
using DataAccessLayer;
using SEM3_PR1_MODEL;

namespace PR1_SEM3_LOGIC
{
    public class SimpleConfigModule: NinjectModule
    {
        /// <summary>
        /// Привязка интерфейса IRepository к конкретной реализации.
        /// </summary>
        public override void Load()
        {
            //EntityRepository
            //Bind<IRepository<PoisonousPlant>>().To<EntityRepository<PoisonousPlant>>().InSingletonScope();

            //DapperRepository
            Bind<IRepository<PoisonousPlant>>().To<DapperRepository<PoisonousPlant>>().InSingletonScope();
        }
    }
}
