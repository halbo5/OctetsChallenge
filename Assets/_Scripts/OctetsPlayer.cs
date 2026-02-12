using Unity.Netcode;
using UnityEngine;

namespace _Scripts
{
    public class OctetsPlayer : NetworkBehaviour
    {
        private GererCartes _gererCartes;
        public NetworkVariable<int> nbCartesBienPlacees = new NetworkVariable<int>(0);

        private void Start()
        {
            _gererCartes = FindAnyObjectByType<GererCartes>();
        }
        
        public override void OnNetworkSpawn()
        {
            nbCartesBienPlacees.OnValueChanged += OnStateChanged;

            if (IsOwner)
            {
                VerifierCartes();
            }
        }

        public override void OnNetworkDespawn()
        {
            nbCartesBienPlacees.OnValueChanged -= OnStateChanged;
        }
        
        private void OnStateChanged(int previous, int current)
        {
            if (nbCartesBienPlacees.Value != previous)
            {
               _gererCartes.nbCartesBienPlacees  = nbCartesBienPlacees.Value;
            }
        }

        public void VerifierCartes()
        {
            SubmitNbCartesRequestServerRpc();
        }
        
        [Rpc(SendTo.Server)]
        private void SubmitNbCartesRequestServerRpc()
        {
            nbCartesBienPlacees.Value = _gererCartes.nbCartesBienPlacees;
        }
    }
}
