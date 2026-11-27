using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Deforestation.Network
{

    public class NetworkController : MonoBehaviourPunCallbacks
    {
        [SerializeField] private UINetwork _ui;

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
            PhotonNetwork.Instantiate("PlayerMultiplayer", Vector3.zero, Quaternion.identity);
            _ui.LoadingComplete();
        }
    }
}