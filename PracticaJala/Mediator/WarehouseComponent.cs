using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaJala.Mediator
{
    // BASE COMPONENT
    public abstract class WarehouseComponent
    {
        protected IWarehouseMediator mediator;

        public void SetMediator(IWarehouseMediator mediator)
        {
            this.mediator = mediator;
        }
    }
}
