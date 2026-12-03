using Deforestation.Machine;
using Deforestation.Machine.Weapon;
using Photon.Pun;
using System;
using UnityEngine;
namespace Deforestation.Network
{
    public class NetworkMachine : MonoBehaviourPun
    {
        [Header("References")]
        [SerializeField] private MachineController _machineController;
        [SerializeField] private HealthSystem _machineHealth;
        [SerializeField] private WeaponController _machineWeapon;
        [SerializeField] private MachineMovement _machineMovement;
        public GameObject _machineCamera;
        public Transform _exitPos;
        private NetworkGameController _gameController;

        [System.Obsolete]
        private void Start()
        {
            _machineHealth.OnHealthChanged += SyncHealth;

            _gameController = FindObjectOfType<NetworkGameController>(true);
            if(photonView.IsMine)
            {
                _gameController.InitializeMachine(_machineController, _machineCamera, _machineHealth, _machineWeapon, _machineMovement, _exitPos);
                _gameController.gameObject.SetActive(true);
                _machineMovement.enabled = true;
                _machineController.enabled = true;
                _machineWeapon.enabled = true;

                _machineHealth.OnHealthChanged += SyncHealth;
                _machineWeapon.OnWeaponShot += SyncShoot;
            }
            else
            {

            }
        }

        //RPC
        void SyncHealth(float health)
        {
            photonView.RPC("RefereshHealth", RpcTarget.Others, health);
        }
        [PunRPC]
        private void RefereshHealth(float health)
        {
            _machineHealth.SetHealth(health);
        }

        [System.Obsolete]
        void SyncShoot(int obj)
        {
            Ray ray = GameController.Instance.MachineCamera.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Physics.Raycast(ray, out hit);

            photonView.RPC("OtherShoot", RpcTarget.Others, hit.point);
        }
        [PunRPC]
        private void OtherShoot(Vector3 shootPoint)
        {
            _machineWeapon.Shoot(shootPoint);
        }

    }
}