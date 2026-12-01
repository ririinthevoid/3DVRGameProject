using Deforestation.Interaction;
using Deforestation.Inventory;
using Deforestation.UI;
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
        [SerializeField] private ThirdPersonController _tpc;
        [SerializeField] private StarterAssetsInputs _inputs;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private GameObject _3dAvatar;
        [SerializeField] private Transform _playerFollow;

        private NetworkGameController _gameController;

        [System.Obsolete]
        private void Start()
        {
            _gameController = FindObjectOfType<NetworkGameController>(true);
            if(photonView.IsMine)
            {
                _gameController.InitializePlayer(_health, _characterController, _inventory, _interaction, _playerFollow, _tpc);
                _3dAvatar.SetActive(false);
            }
            else
            {
                Destroy(_health);
                Destroy(_inventory);
                Destroy(_interaction);
                Destroy(_characterController);
                Destroy(_tpc);
                Destroy(_inputs);
                Destroy(_playerInput);
                _3dAvatar.SetActive(true);
            }
        }
    }
}