
using Deforestation.Machine;
using Deforestation.Interaction;
using Deforestation.Inventory;
using StarterAssets;
using UnityEngine;
using Deforestation.Machine.Weapon;
namespace Deforestation.Network
{
	public class NetworkGameController : GameController
	{
		private bool _started;
		private bool _player;
		private bool _machine;
		private bool _events;

        public override void Start()
        {
			_events = false;
			_started = true;
        }

        private void Update()
        {
            if(_started &&  _player && _machine && !_events)
			{
                Suscriptions();
                _events = false;
            }
        }

        public void InitializePlayer(HealthSystem health, CharacterController player, PlayerInventory inventory, InteractionSystem interaction, Transform playerFollow, ThirdPersonController tpc)
		{
			_playerHealth = health;
			_playerCharacterController = player;
			_playerInventory = inventory;
			_interactionSystem = interaction;
			_playerFollow = playerFollow;
			_thirdPersonController = tpc;

			_player = true;
        }

		public void InitializeMachine(MachineController machine, GameObject machineFollow, HealthSystem machineHealth, WeaponController machineWeapon, MachineMovement machineMovement, Transform exitPos)
		{
			if(_machineController != null)
			{
                _machineHealth.OnHealthChanged -= _uiGameController.UpdateMachineHealth;
            }

            _machineController = machine;
            _machineCamera = machineFollow;
			_machineHealth = machineHealth;
			_weaponController = machineWeapon;
            _machineMovement = machineMovement;
			_exitPosition = exitPos;

            _machineHealth.OnHealthChanged += _uiGameController.UpdateMachineHealth;
			_machineHealth.OnDamaged(1);
			_machineHealth.OnHealed(1);

			_machine = true;
        }
    }
}