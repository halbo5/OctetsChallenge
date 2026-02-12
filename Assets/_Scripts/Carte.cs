using UnityEngine;

namespace _Scripts
{
    [CreateAssetMenu(fileName = "Carte", menuName = "Octets Challenge/Carte")]
    public class Carte : ScriptableObject
    {
        public int id;
        public string titre;
        public string description;
        public Sprite image;
        public string octetsXo;
        public string octets;
        [TextArea]
        public string commentaire;
        public bool difficile;
    }
}
