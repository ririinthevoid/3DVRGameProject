using Deforestation.Interaction;
using Deforestation.Inventory;
using Photon.Pun;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Deforestation.Network
{
    public class NetworkPlayer : MonoBehaviourPun
    {
        [Header("References")]
        [SerializeField] private HealthSystem _health;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private InteractionSystem _interaction;
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private ThirdPersonController _fps;
        [SerializeField] private StarterAssetsInputs _inputs;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private GameObject _3dAvatar;

        private GameController _gameController;

        [System.Obsolete]
        private void Start()
        {
            _gameController = FindObjectOfType<GameController>(true);
            if(photonView.IsMine)
            {
                _3dAvatar.SetActive(false);
            }
            else
            {
                Destroy(_health);
                Destroy(_inventory);
                Destroy(_interaction);
                Destroy(_characterController);
                Destroy(_fps);
                Destroy(_inputs);
                Destroy(_playerInput);
                _3dAvatar.SetActive(true);
            }
        }
    }
}