using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

namespace Deforestation.Network
{

    public class NetworkController : MonoBehaviourPunCallbacks
    {
        [SerializeField] private UINetwork _ui;
        [SerializeField] private List<Transform> _spawnPoints;
        private bool _waitingForSpawn = false;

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
            //Player and Machine Instantiate
            _ui.LoadingComplete();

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
        }

        private void SpawnMe(Vector3 spawnPoint)
        {
            PhotonNetwork.Instantiate("PlayerMultiplayer", spawnPoint, Quaternion.identity);
            PhotonNetwork.Instantiate("MachineMultiplayer", spawnPoint, Quaternion.identity);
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


    }
}