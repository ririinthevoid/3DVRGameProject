using UnityEngine;

namespace Deforestation.Network
{
	public class UINetwork : MonoBehaviour
	{
		[SerializeField] private GameObject _loadingPanel;

		void Start()
		{
			_loadingPanel.SetActive(true);
		}

		public void LoadingComplete()
		{
            _loadingPanel.SetActive(false);
        }
    }
}