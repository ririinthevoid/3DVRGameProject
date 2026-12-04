using Deforestation.Interaction;
using Deforestation.Inventory;
using Photon.Pun;
using StarterAssets;
using Unity.Cinemachine;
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
        [SerializeField] private CinemachineCamera _camera;
        private bool _cameraOn = false;
        private Animator _anim;

        //Unity Callbacks
        private NetworkGameController _gameController;
        private void Awake()
        {
            _anim = _3dAvatar.GetComponent<Animator>();
        }

        [System.Obsolete]
        private void Start()
        {
            _cameraOn = false;

            _gameController = FindObjectOfType<NetworkGameController>(true);
            if(photonView.IsMine)
            {
                _gameController.InitializePlayer(_health, _characterController, _inventory, _interaction, _playerFollow, _tpc);
                _health.OnHealthChanged += HealthChanged;
                _health.OnDeath += Death;

                _health.enabled = true;
                _inventory.enabled = true;
                _interaction.enabled = true;
                _tpc.enabled = true;
                _characterController.enabled = true;

                
            }
            else
            {
                DisconnecPlayer();
            }
        }

        private void Update()
        {
            if (_camera == null)
                _camera = FindAnyObjectByType<CinemachineCamera>();

            if (!_cameraOn && _camera != null)
            {
                _camera.Target.TrackingTarget = _playerFollow;
                _cameraOn = true;
            }

            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                _anim.SetBool("Run", true);
            }
            else
            {
                _anim.SetBool("Run", false);
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                _anim.SetTrigger("Jump");
            }
        }

        //Private
        private void DisconnecPlayer()
        {
            Destroy(_health);
            Destroy(_inventory);
            Destroy(_interaction);
            Destroy(_characterController);
            Destroy(_tpc);
            Destroy(_inputs);
            Destroy(_playerInput);
        }
        
        private void HealthChanged(float amount)
        {
            _anim.SetTrigger("Hit");
        }
        private void Death()
        {
            _anim.SetTrigger("Die");
            DisconnecPlayer();
            this.enabled = false;
        }
    }
}