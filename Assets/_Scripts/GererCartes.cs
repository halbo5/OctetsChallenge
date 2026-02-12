using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Scripts._Scripts;
using _Scripts.tutos;
using TMPro;
using Unity.Netcode;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _Scripts
{
    public class GererCartes : MonoBehaviour
    {
        public Carte[] cartes;
        public Message[] messages;
        public Indice[] indices;

        public GameObject prefabCarte;
        public GameObject prefabVueEnsemble;
        [SerializeField] private Color trueColor;
        [SerializeField] private Color falseColor;
        [SerializeField]
        private Button[] boutonsDeplacement;
        [SerializeField] private int deplacement;
        [SerializeField] private GameObject victoirePanel;
        [SerializeField] private GameObject defaitePanel;
        [SerializeField] private GameObject vueEnsemble;
        [SerializeField] private TextMeshProUGUI nbCartesBienPlaceesText;
        [SerializeField] private TextMeshProUGUI tutosText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI indiceText;
        [SerializeField] private TextMeshProUGUI valeurCarteText;
        [SerializeField] private Button indiceButton;
        
        private float _limiteGauche;
        private float _limiteDeplacement;
        private float _positionDeDepart;
        [HideInInspector]
        public GameObject carteSelectionnee;

        private List<Carte> _cartesMelangees;
        private int _nbCartes;
        public int nbCartesBienPlacees;
        public int espacementEntreCartes;
        private int score;
        private int valeurCarte;
        private int nbVerification;
        private int nbSelections;
        private Queue<Indice> _indicesQueue = new Queue<Indice>();
        private Animator _tutoAnimator;
        private string _difficulte;

        private void Awake()
        {
            _difficulte = PlayerPrefs.GetString("difficulte");
            _cartesMelangees = MelangerCartes();
            foreach (var carte in _cartesMelangees)
            {
                var go = Instantiate(prefabCarte, transform);
                go.GetComponent<AffichageCarte>().carte = carte;
                if (_difficulte == "OctetsChallenge")
                {
                    go.GetComponent<AffichageCarte>().savoirPlus.SetActive(false);
                }
            }
        }

        // Start is called before the first frame update
        private void Start()
        {
            _positionDeDepart = transform.localPosition.x;
            _nbCartes = transform.childCount;
            StartCoroutine(nameof(CalculeLimites));
            tutosText.text = messages[0].message;
            EventsManager.evtCarteSelectionnee += MasquerTutos;
            EventsManager.evtCarteSelectionnee += CompterSelections;
            EventsManager.evtCartesDeplacees += MasquerCartesDeplacees;
            valeurCarte = 100;
            foreach (var indice in indices)
            {
                _indicesQueue.Enqueue(indice);
            }

            _tutoAnimator = tutosText.gameObject.GetComponent<Animator>();
            _tutoAnimator.SetTrigger("indice");
        }
        
        /// <summary>
        /// Mélange les cartes au début de la partie
        /// </summary>
        /// <returns></returns>
        private List<Carte> MelangerCartes()
        {
            var cartesMelangees = cartes.ToList();
            if (_difficulte == "Facile")
            {
                for (var i = 0; i < cartesMelangees.Count; i++)
                {
                    if (cartesMelangees[i].difficile) cartesMelangees.Remove(cartesMelangees[i]);
                }
            }
            for (var i = 0; i < cartesMelangees.Count; i++)
            {
                var temp = cartesMelangees[i];
                var randomIndex = Random.Range(i, cartesMelangees.Count);
                cartesMelangees[i] = cartesMelangees[randomIndex];
                cartesMelangees[randomIndex] = temp;
            }
            return cartesMelangees;
        }
        
        /// <summary>
        /// Vérifie si les cartes sont bien placées
        /// </summary>
        public void VerifierCartes()
        {
            var i = 0;
            var victoire = true;
            nbVerification++;
            if (nbVerification > 1)
            {
                valeurCarte -= 5;
            }
            else
            {
                tutosText.text = messages[3].message;
                //AnimerTuto();
            }
            nbCartesBienPlacees = 0;
            foreach (Transform child in transform)
            {
                if (child.GetComponent<AffichageCarte>().carte != cartes[i])
                {
                    OutlineVerificationCartes(child,false);
                    victoire = false;
                }
                else
                {
                    OutlineVerificationCartes(child,true);
                    nbCartesBienPlacees++;
                }
                i++;
                //Affichage du résultat
                scoreText.transform.parent.gameObject.SetActive(false);
                tutosText.transform.parent.gameObject.SetActive(false);
                score = nbCartesBienPlacees * valeurCarte;
                scoreText.text = score+" / 2400";
                if (victoire)
                {
                    victoirePanel.SetActive(true);
                    defaitePanel.SetActive(false);
                }
                else
                {
                    nbCartesBienPlaceesText.text = "Nombre de cartes bien placées : " + nbCartesBienPlacees + " sur " + _nbCartes;
                    valeurCarteText.text = valeurCarte+" points";
                    defaitePanel.SetActive(true);
                    victoirePanel.SetActive(false);
                }
            }
        }
        
        public void AnimerTuto(bool tuto = true)
        {
            if (tuto)
            {
                _tutoAnimator.SetTrigger("indice");
            }
            else if (nbVerification <=1)
            {
                //cas où on vient du bouton "continuer" dans le panel de défaite
                //uniquement la première fois
                _tutoAnimator.SetTrigger("indice");
            }
            
        }
        
        /// <summary>
        /// Entoure les cartes de vert ou de rouge en fonction de la vérification
        /// </summary>
        /// <param name="t">le transform de la carte</param>
        /// <param name="verif">true ou false selon que la carte soit bien placée ou pas</param>
        private void OutlineVerificationCartes(Transform t,bool verif)
        {
            t.GetComponent<Outline>().enabled = true;
            var affichageCarte = t.GetComponent<AffichageCarte>();
            var donneesCachees = affichageCarte.donneesCachees;
            if (verif)
            {
                t.GetComponent<Outline>().effectColor = trueColor;
                affichageCarte.description.gameObject.SetActive(false);
                if (_difficulte == "OctetsChallenge")
                {
                    affichageCarte.savoirPlus.SetActive(true);
                }
                foreach (var g in donneesCachees)
                {
                    g.SetActive(true);
                }
            }
            else
            {
                t.GetComponent<Outline>().effectColor = falseColor;
                affichageCarte.description.gameObject.SetActive(true);
                if (_difficulte == "OctetsChallenge")
                {
                    affichageCarte.savoirPlus.SetActive(false);
                }
                foreach (var g in donneesCachees)
                {
                    g.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Déplace toutes les cartes vers la gauche ou la droite
        /// </summary>
        /// <param name="direction">-& pour déplacer vers la gauche et +1 pour déplacer vers la droite</param>
        public void DeplacerCartes(int direction)
        {
            var vector3 = transform.localPosition;
            vector3.x += deplacement*direction;
            if (vector3.x < _positionDeDepart - _limiteDeplacement || vector3.x > _positionDeDepart + _limiteDeplacement)
            {
                return;
            }
            transform.localPosition = vector3;
        }

        public void DeplacerVersLimites(int direction)
        {
            transform.localPosition = new Vector3(_positionDeDepart + _limiteDeplacement*direction,transform.localPosition.y,transform.localPosition.z);
        }

        /// <summary>
        /// Calcule la position de départ de la première carte et les limites de déplacement
        /// Cette valeur semble ne pas être calculée correctement dans le Start donc on attend la fin du frame
        /// </summary>
        /// <returns></returns>
        private IEnumerator CalculeLimites()
        {
            yield return new WaitForEndOfFrame();
            _limiteGauche = transform.GetChild(0).localPosition.x;
            _limiteDeplacement = _positionDeDepart - _limiteGauche;
            espacementEntreCartes = (int) (transform.GetChild(1).localPosition.x - _limiteGauche);
        }

        public void AfficherIndice()
        {
            valeurCarte -=1;
            var indice = _indicesQueue.Dequeue();
            if (_indicesQueue.Count == 0)
            {
                indiceButton.gameObject.SetActive(false);
            }
            indiceText.text = indice.indice;
            indiceText.gameObject.GetComponent<Animator>().SetTrigger("indice");
        }
        
        #region Evénements
        private void MasquerTutos(int i)
        {
            tutosText.text = messages[1].message;
            AnimerTuto();
            EventsManager.evtCarteSelectionnee -= MasquerTutos;
        }
        private void MasquerCartesDeplacees()
        {
            if (tutosText.text == messages[1].message && nbSelections > 1)
            {
                tutosText.text = messages[2].message;
                AnimerTuto();
                EventsManager.evtCartesDeplacees -= MasquerCartesDeplacees;
            }
        }
        
        private void CompterSelections(int i)
        {
            nbSelections++;
            if (nbSelections == 20)
            {
                tutosText.text = messages[4].message;
                AnimerTuto();
                indiceButton.gameObject.SetActive(true);
            }
        }
        
        public void AfficherVueEnsemble(GameObject lesCartes)
        {
            foreach (Transform c in lesCartes.transform)
            {
                var carte = c.gameObject.GetComponent<AffichageCarte>().carte;
                var go = Instantiate(prefabVueEnsemble,vueEnsemble.transform.GetChild(0));
                go.GetComponent<CarteVueGlobale>().carte = carte;
                //go.GetComponent<AffichageCarte>().savoirPlus.SetActive(false);
                
            }
                
            vueEnsemble.SetActive(true);
        }
        
        public void FermerVueEnsemble()
        {
            foreach (Transform child in vueEnsemble.transform.GetChild(0))
            {
                Destroy(child.gameObject);
            }
            vueEnsemble.SetActive(false);
        }
        #endregion

        #region Network

        public void SubmitNbCartesBienPlacees()
        {
            if (NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsClient)
            {
                foreach (ulong uid in NetworkManager.Singleton.ConnectedClientsIds)
                {
                    var playerObject = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(uid);
                    var player = playerObject.GetComponent<OctetsPlayer>();
                    Debug.Log("Envoi du nombre de cartes bien placées à " + player.OwnerClientId);
                    player.VerifierCartes();
                }
            }
            else if (NetworkManager.Singleton.IsClient)
            {
                var playerObject = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();
                var player = playerObject.GetComponent<OctetsPlayer>();
                player.VerifierCartes();
                Debug.Log("Envoi du nombre de cartes bien placées au serveur");
            }
        }

        #endregion
        
    }
}
