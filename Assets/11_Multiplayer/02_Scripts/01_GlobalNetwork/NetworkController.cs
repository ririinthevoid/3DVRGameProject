using Deforestation.Machine;
using Deforestation.UI;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

namespace Deforestation.Network
{

    public class NetworkController : MonoBehaviourPunCallbacks
    {
        [SerializeField] private UINetwork _ui;
        [SerializeField] private UIGameController _uiGame;
        [SerializeField] private GameObject _explosionPrefab;
        [SerializeField] private List<Transform> _spawnPoints;

        private bool _waitingForSpawn = false;
        private GameObject _machine;
        private GameObject _player;

        void Start()
        {
            PhotonNetwork.ConnectUsingSettings();
        }

        public override void OnConnectedToMaster()
        {
            PhotonNetwork.JoinOrCreateRoom("FPSRoom", new RoomOptions { MaxPlayers = 4 }, null);
        }

        public override void OnJoinedRoom()
        {
            //Spawn Points Management
            if(PhotonNetwork.IsMasterClient)
            {
                SpawnMe(_spawnPoints[0].position);
                _spawnPoints.RemoveAt(0);
            }
            else
            {
                _waitingForSpawn = true;
                photonView.RPC("RPC_SpawnPoint", RpcTarget.MasterClient);
            }

            //Player and Machine Instantiate
            _ui.LoadingComplete();
        }

        private void SpawnMe(Vector3 spawnPoint)
        {
            _player = PhotonNetwork.Instantiate("PlayerMultiplayer", spawnPoint, Quaternion.identity);
            _machine = PhotonNetwork.Instantiate("MachineMultiplayer", spawnPoint, Quaternion.identity);

            _player.GetComponent<HealthSystem>().OnDeath += PlayerDie;
            _machine.GetComponent<HealthSystem>().OnDeath += MachineDie;

            _uiGame.enabled = true;
        }

        //RPC
        [PunRPC]
        void RPC_SpawnPoint()
        {
            photonView.RPC("RPC_ReceivePoint", RpcTarget.Others, _spawnPoints[0].position);
            _spawnPoints.RemoveAt(0);
        }
        void RPC_ReceivePoint(Vector3 spawnPos)
        {
            if(_waitingForSpawn)
            {
                _waitingForSpawn = false;
                SpawnMe(spawnPos);
            }
        }

        private void MachineDie()
        {
            if (GameController.Instance.Machine)
            {
                GameController.Instance.MachineMode(false);
                _player.GetComponent<HealthSystem>().OnDamaged(10000);
            }
            SpawnExplosions(_machine.transform.position + Vector3.up * 4, 5, 5);
            DestroyImmediate(_machine);
        }

        public void SpawnExplosions(Vector3 center, int amount = 4, float maxDistance = 5f)
        {
            for(int i = 0; i < amount; i++)
            {
                Vector3 randomDirection = Random.insideUnitSphere;
                Vector3 spawnPosition = center + randomDirection.normalized * Random.Range(0f, maxDistance);
                Instantiate(_explosionPrefab, spawnPosition, Quaternion.identity);
            }
        }

        private void PlayerDie()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _ui.DiePanel.SetActive(true);
        }
    }
}