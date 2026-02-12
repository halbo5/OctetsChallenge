using _Scripts._Scripts;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts
{
    public class CarteVueGlobale : MonoBehaviour
    {
        public Carte carte;
        public Image image;
        public TextMeshProUGUI titre;
        
        // Start is called before the first frame update
        private void Start()
        {
            image.sprite = carte.image;
            image.preserveAspect = true;
            titre.text = carte.titre;
        }
    }
}
