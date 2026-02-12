using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Scripts.Intro
{
    public class IntroManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private ToggleGroup _difficulteToggleGroup;
        [SerializeField] private Toggle[] toggles;

        private void Start()
        {
            ParametrerDifficulteParDefaut();
            if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
                messageText.text = "Non connecté";
            if (NetworkManager.Singleton == null)
                messageText.text = "Gestionnaire de réseau introuvable";
        }
        public void LoadScene(string s)
        {
            SceneManager.LoadScene(s);
        }

        public void StartServer()
        {
            NetworkManager.Singleton.StartServer();
            LoadScene("Octets");
        }

        public void StartClient()
        {
            NetworkManager.Singleton.StartClient();
            LoadScene("Octets");
        }

        public void ParametrerDifficulte()
        {
            foreach (var toggle in _difficulteToggleGroup.ActiveToggles())
            {
                if (toggle.isOn)
                    PlayerPrefs.SetString("difficulte", toggle.name);
            }
        }

        private void ParametrerDifficulteParDefaut()
        {
            var toggleName = PlayerPrefs.GetString("difficulte", "Normal");
            foreach (var toggle in toggles)
            {
                toggle.isOn = toggle.name == toggleName;
            }
        }
    }
}
