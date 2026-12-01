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
            PhotonNetwork.Instantiate("PlayerMultiplayer", new Vector3(2977.20361f, 282.960083f, 2173.00659f), Quaternion.identity);
            PhotonNetwork.Instantiate("MachineMultiplayer", new Vector3(2877.20361f, 282.960083f, 2173.00659f), Quaternion.identity);
            _ui.LoadingComplete();
        }
    }
}