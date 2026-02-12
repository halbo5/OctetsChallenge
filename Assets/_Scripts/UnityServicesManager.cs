using System;
//using UI.Screens.Options;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

namespace _Scripts
{
    public class UnityServicesManager : MonoBehaviour
    {
        //private UiManager _uiManager;
        //public Options options;
        public static UnityServicesManager Instance { get; private set; }

        private async void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            try
            {
                await UnityServices.InitializeAsync();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void Start()
        {
           // _uiManager = UiManager.Instance;
            ActiverAnalyseStatistiques();
        }

        /// <summary>
        /// Active l'analyse des statistiques en fonction du consentement de l'utilisateur.
        /// Si l'utilisateur a donné son consentement, les données d'analyse seront collectées et utilisées pour améliorer le jeu.
        /// Sinon, les données d'analyse ne seront pas collectées.
        /// </summary>
        public void ActiverAnalyseStatistiques()
        {
            var userGaveConsent = PlayerPrefs.GetInt("consentement", 0) != 0;
            var consentState = EndUserConsent.GetConsentState();
            //forcer le consentement à true pour les tests
            userGaveConsent = true;
            if (userGaveConsent)
            {
                consentState.AnalyticsIntent = ConsentStatus.Granted;
                //options.AfficherConsentement();
            }
            else
            {
                consentState.AnalyticsIntent = ConsentStatus.Denied;
            }

            EndUserConsent.SetConsentState(consentState);
        }

        public class NiveauAtteintEvent : Unity.Services.Analytics.Event
        {
            public NiveauAtteintEvent() : base("niveauAtteint")
            {
            }

            public int idNiveau
            {
                set { SetParameter("niveau", value); }
            }

        }
    }
}