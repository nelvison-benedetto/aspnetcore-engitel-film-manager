using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.DataBase.EntitiesPartial
{
    public partial class Actor
    {
        public bool IsLowerThan10 => ActorId < 10;
    }
    //ma questa pratica di custom entities E ASSOLUTAMENTE SCONSIGLIATO!!aggiunge solo complessita
}