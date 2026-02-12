using _Scripts._Scripts;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts
{
    public class AffichageCarte : MonoBehaviour
    {
        public Carte carte;

        public Image image;
        public TextMeshProUGUI titre;
        public TextMeshProUGUI description;
        public TextMeshProUGUI octetsXo;
        public TextMeshProUGUI octets;
        public TextMeshProUGUI commentaire;
        public GameObject savoirPlus;
        [SerializeField] Color couleurSelected;
        public Button[] moveButtons;
        public GameObject[] donneesCachees;
        private GererCartes _gererCartes;
        private GameObject _canvas;
        private int _espacementEntreCartes;
        

        private Carte _carteSelectionnee;
        // Start is called before the first frame update
        private void Start()
        {
            image.sprite = carte.image;
            image.preserveAspect = true;
            titre.text = carte.titre;
            description.text = carte.description;
            octetsXo.text = carte.octetsXo;
            octets.text = "("+carte.octets+" octets)";
            commentaire.text = carte.commentaire;
            _gererCartes = transform.parent.gameObject.GetComponent<GererCartes>();
            _canvas = transform.parent.parent.gameObject;
            foreach (var b in moveButtons)
            {
                b.gameObject.SetActive(false);
            }
        }

        public void SelectionnerCarte()
        {
            //si une carte est sélectionné, alors on désélectionne toutes les autres cartes
            if (_gererCartes.carteSelectionnee != null)
            {
                _gererCartes.carteSelectionnee.GetComponent<Outline>().enabled = false;
                foreach (var mb in _gererCartes.carteSelectionnee.GetComponent<AffichageCarte>().moveButtons)
                {
                    mb.gameObject.SetActive(false);
                }
            }
            gameObject.GetComponent<Outline>().enabled = true;
            gameObject.GetComponent<Outline>().effectColor = couleurSelected;
            _gererCartes.carteSelectionnee = gameObject;
            
            var diff = 0;
            transform.parent.position = new Vector3(transform.parent.position.x + diff, transform.parent.position.y, transform.parent.position.z);
            foreach (var mb in moveButtons)
            {
                mb.gameObject.SetActive(true);
            }
            //Envoie un événement "carte sélectionnée" avec l'id de la carte sélectionnée
            EventsManager.evtCarteSelectionnee?.Invoke(_gererCartes.carteSelectionnee.GetComponent<AffichageCarte>().carte.id);
        }

        //une carte qui change d'index se déplace, mais pour avoir l'effet immobile et les autres cartes qui bougent, on déplace le parent
        private void DeplacerCartes(int direction)
        {
            _espacementEntreCartes = _gererCartes.espacementEntreCartes;
            transform.parent.localPosition = new Vector3(transform.parent.localPosition.x - _espacementEntreCartes*direction, transform.parent.position.y, transform.parent.position.z);
        }

        public void DeplacerDroite()
        {
            var index = transform.GetSiblingIndex();
            if (index < transform.parent.childCount - 1)
            {
                transform.SetSiblingIndex(index + 1);
            }
            DeplacerCartes(1);
        }

        public void DeplacerGauche()
        {
            var index = transform.GetSiblingIndex();
            if (index > 0)
            {
                transform.SetSiblingIndex(index - 1);
            }
            DeplacerCartes(-1);
        }

        public void DeplacerLimiteDroite()
        {
            transform.SetAsLastSibling();
            _gererCartes.DeplacerVersLimites(-1);
        }
        
        public void DeplacerLimiteGauche()
        {
            transform.SetAsFirstSibling();
            _gererCartes.DeplacerVersLimites(1);
        }
    }
}
