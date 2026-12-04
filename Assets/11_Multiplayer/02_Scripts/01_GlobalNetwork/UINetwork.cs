using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Deforestation.Network
{
	public class UINetwork : MonoBehaviour
	{
		[SerializeField] private GameObject _loadingPanel;
		public GameObject DiePanel;
		[SerializeField] private Button _retryButtno;
		[SerializeField] private Button _exitButton;

		void Start()
		{
			_loadingPanel.SetActive(true);
		}

		public void LoadingComplete()
		{
            _loadingPanel.SetActive(false);
        }

        private void Retry()
        {
			SceneManager.LoadScene("Multiplayer.Game.Scene");
        }

        public void ExitGame()
        {
            Application.Quit();
        }
    }
}