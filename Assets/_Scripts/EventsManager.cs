using UnityEngine;

namespace _Scripts
{
    namespace _Scripts
    {
        public static class EventsManager
        {
            public delegate void DelegateCarteSelectionnee(int idcarte);//idcarte = id de la carte déplacée
            public delegate void DelegateCartesDeplacees();
            public static DelegateCarteSelectionnee evtCarteSelectionnee;
            public static DelegateCartesDeplacees evtCartesDeplacees;
        }
    }
}