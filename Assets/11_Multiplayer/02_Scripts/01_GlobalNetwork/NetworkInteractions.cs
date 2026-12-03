using Deforestation.Interaction;
using Deforestation.Machine;
using Deforestation.Machine.Weapon;
using UnityEngine;
namespace Deforestation.Network
{
	public class NetworkInteractions : MachineInteraction
	{
		#region Properties
		#endregion

		#region Fields
		#endregion

		#region Unity Callbacks
		void Start()
		{

		}

		void Update()
		{

		}
        #endregion

        #region Public Methods
        [System.Obsolete]
        public override void Interact()
        {
            if (_type == MachineInteractionType.Door)
            {
                transform.position = _target.position;
            }
            if (_type == MachineInteractionType.Stair)
            {
                GameController.Instance.PlayerTeleport(_target.position);
            }
            if (_type == MachineInteractionType.Machine && !GameController.Instance.MachineController.Cooldown)
            {
                MachineController machine = _target.GetComponent<MachineController>();
                GameObject machineFollow = _target.GetComponent<NetworkMachine>()._machineCamera;
                HealthSystem machineHealth = _target.GetComponent<HealthSystem>();
                WeaponController machineWeapon = _target.GetComponent<WeaponController>();
                MachineMovement machineMovement = _target.GetComponent<MachineMovement>();
                Transform exitPos = _target.GetComponent<NetworkMachine>()._exitPos;

                (NetworkGameController.Instance as NetworkGameController).InitializeMachine(machine, machineFollow, machineHealth, machineWeapon, machineMovement, exitPos);

                GameController.Instance.MachineMode(true);
            }
            else
            {
                Debug.LogWarning("Drive is on cooldown");
            }
        }
        #endregion

        #region Private Methods
        #endregion
    }
}