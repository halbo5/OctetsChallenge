using UnityEngine;

namespace _Scripts.tutos
{
    [CreateAssetMenu(fileName = "message", menuName = "Octets Challenge/message")]
    public class Message : ScriptableObject
    {
        public int id;
        public string message;
    }
}
