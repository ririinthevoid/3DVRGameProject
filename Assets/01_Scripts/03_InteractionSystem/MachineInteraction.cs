using UnityEngine;

namespace Deforestation.Interaction
{
    public enum MachineInteractionType
    {
    	Stair,
    	Door,
        Machine
    }

    public class MachineInteraction : MonoBehaviour, IInteractable
    {
    	#region Properties
    	#endregion

    	#region Fields
    	[SerializeField] protected MachineInteractionType _type;
    	[SerializeField] protected Transform _target;

        [SerializeField] protected InteractableInfo _interactableInfo;

        public InteractableInfo GetInfo()
        {
            _interactableInfo.Type = _type.ToString();
            return _interactableInfo;
        }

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
        public virtual void Interact()
        {
            if(_type == MachineInteractionType.Door)
            {
                transform.position = _target.position;
            }
            if(_type == MachineInteractionType.Stair)
            {
                GameController.Instance.PlayerTeleport(_target.position);
            }
            if (_type == MachineInteractionType.Machine && !GameController.Instance.MachineController.Cooldown)
            {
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