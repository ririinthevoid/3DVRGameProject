using Deforestation.Machine;
using Deforestation.Machine.Weapon;
using Photon.Pun;
using UnityEngine;
namespace Deforestation.Network
{
    public class NetworkMachin : MonoBehaviourPun
    {
        [Header("References")]
        [SerializeField] private MachineController _machineController;
        [SerializeField] private HealthSystem _machineHealth;
        [SerializeField] private WeaponController _machineWeapon;
        [SerializeField] private MachineMovement _machineMovement;
        [SerializeField] private GameObject _machineCamera;
        [SerializeField] private Transform _exitPos;
        private NetworkGameController _gameController;

        [System.Obsolete]
        private void Start()
        {
            _gameController = FindObjectOfType<NetworkGameController>(true);
            if(photonView.IsMine)
            {
                _gameController.InitializeMachine(_machineController, _machineCamera, _machineHealth, _machineWeapon, _machineMovement, _exitPos);
                _gameController.gameObject.SetActive(true);
            }
            else
            {

            }
        }
    }
}