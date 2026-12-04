using Deforestation.Interaction;
using Deforestation.Inventory;
using Deforestation.Machine;
using Deforestation.Machine.Weapon;
using Deforestation.UI;
using StarterAssets;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
namespace Deforestation
{

    public class GameController : Singleton<GameController>
    {
        #region Properties
        public GameObject MachineCamera => _machineCamera;
        public MachineController MachineController => _machineController;
        public WeaponController WeaponController => _weaponController;
        public PlayerInventory PlayerInventory => _playerInventory;
        public InteractionSystem InteractionSystem => _interactionSystem;
        public TerrainManager TerrainManager => _terrainManager;
        public UIGameController UIGameController => _uiGameController;

        public bool Machine;
        #endregion

        #region Fields
        [Header("Player")]
        [SerializeField] protected CharacterController _playerCharacterController;
        [SerializeField] protected HealthSystem _playerHealth;
        [SerializeField] protected GameObject _playerCamera;
        [SerializeField] protected Transform _playerFollow;
        [SerializeField] protected CinemachineInputAxisController _cameraPanAxis;
        [SerializeField] protected PlayerInventory _playerInventory;
        [SerializeField] protected InteractionSystem _interactionSystem;
        [SerializeField] protected ThirdPersonController _thirdPersonController;


        [Header("Machine")]
        [SerializeField] protected MachineController _machineController;
        [SerializeField] protected HealthSystem _machineHealth;
        [SerializeField] protected GameObject _machineCamera;
        [SerializeField] protected WeaponController _weaponController;
        [SerializeField] protected Transform _exitPosition;
        [SerializeField] protected UpgradeManager _upgradeManager;
        [SerializeField] protected MachineMovement _machineMovement;


        [Header("Terrain")]
        [SerializeField] protected TerrainManager _terrainManager;
        [SerializeField] protected Water _water;


        [Header("UI")]
        [SerializeField] protected UIGameController _uiGameController;
        #endregion

        #region Unity Callbacks
        public virtual void Start()
        {
            _playerHealth.OnHealthChanged += _uiGameController.UpdatePlayerHealth;
            _machineHealth.OnHealthChanged += _uiGameController.UpdateMachineHealth;

            _weaponController.OnAmmoReloaded += _uiGameController.AmmoReloaded;
            _weaponController.OnWeaponShot += _uiGameController.AmmoReloaded;

            _upgradeManager.OnMaxAmmoUpgraded += _weaponController.MaxAmmoUpgraded;
            _upgradeManager.OnMaxAmmoUpgraded += _uiGameController.MaxAmmoUpgraded;
            _upgradeManager.OnHealthRegenUpgraded += _machineController.HealthRegenUpdated;

            _upgradeManager.OnReloadSpeedUpgraded += _weaponController.ReloadSpeedUpgraded;

            _water.PlayerDrown += PlayerDrowned;

            _machineHealth.OnDeath += _uiGameController.GameOver;
            _playerHealth.OnDeath += _uiGameController.GameOver;
        }

        void Update()
        {
            //Movement Controller Activations
            if(_uiGameController.IsPaused || _uiGameController.IsGameOver)
            {
                _cameraPanAxis.enabled = false;
                _thirdPersonController.enabled = false;
            }
            if(!_uiGameController.IsPaused && !_uiGameController.IsGameOver)
            {
                _cameraPanAxis.enabled = true;
                _thirdPersonController.enabled = true;
            }
        }
        #endregion

        #region Public Methods
        public void Suscriptions()
        {
            _playerHealth.OnHealthChanged += _uiGameController.UpdatePlayerHealth;
            _machineHealth.OnHealthChanged += _uiGameController.UpdateMachineHealth;

            _weaponController.OnAmmoReloaded += _uiGameController.AmmoReloaded;
            _weaponController.OnWeaponShot += _uiGameController.AmmoReloaded;

            _upgradeManager.OnMaxAmmoUpgraded += _weaponController.MaxAmmoUpgraded;
            _upgradeManager.OnMaxAmmoUpgraded += _uiGameController.MaxAmmoUpgraded;
            _upgradeManager.OnHealthRegenUpgraded += _machineController.HealthRegenUpdated;

            _upgradeManager.OnReloadSpeedUpgraded += _weaponController.ReloadSpeedUpgraded;

            _water.PlayerDrown += PlayerDrowned;

            _machineHealth.OnDeath += _uiGameController.GameOver;
            _playerHealth.OnDeath += _uiGameController.GameOver;
        }

        public void PlayerTeleport(Vector3 target)
        {
            _playerCharacterController.enabled = false;
            _playerCharacterController.transform.position = target;
            _playerCharacterController.enabled = true;
        }

        public void MachineMode(bool machine)
        {
            if(!machine)
            {
                _playerCharacterController.gameObject.transform.position = _exitPosition.position;
                StartCoroutine(MachineWindDown());

                _machineController.enabled = false;
                _machineMovement.enabled = false;
                _weaponController.enabled = false;
            }
            else if (machine)
            {
                Machine = true;
                MachineCamera.gameObject.SetActive(true);

                _playerCharacterController.gameObject.SetActive(false);
                _playerCamera.gameObject.SetActive(false);

                _machineController.StartDriving(true);
                _uiGameController.HideInteraction();

                _machineController.enabled = true;
                _machineMovement.enabled = true;
                _weaponController.enabled = true;
            }
        }
        #endregion

        #region Private Methods
        private IEnumerator MachineWindDown()
        {
            yield return new WaitForSeconds(6.5f);

            Machine = false;
            MachineCamera.gameObject.SetActive(false);

            _playerCharacterController.gameObject.SetActive(true);
            _playerCamera.gameObject.SetActive(true);

            _machineController.StartDriving(false);
            _uiGameController.HideInteraction();
        }

        private void PlayerDrowned()
        {
            _playerHealth.OnDamaged(250);
        }
        #endregion
    }
}
