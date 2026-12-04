using Deforestation.Network;
using System;
using UnityEngine;
namespace Deforestation.Machine.Weapon
{

	public class UpgradeManager : MonoBehaviour
	{
		#region Properties
		public event Action<int> OnMaxAmmoUpgraded;
		public event Action<float> OnReloadSpeedUpgraded;
		public event Action<int> OnHealthRegenUpgraded;
        #endregion

        #region Fields
        bool dictionary = false;

        [Header("Mineral Ammounts")]
		private int _iron;
		private int _tin;
		private int _copper;

		[Header("Reload Upgrades")]
		[SerializeField] private float _baseReloadSpeed;
		private float _newReloadSpeed;
		private int _reloadSpeedUpgrades;

		[Header("Ammo Upgrades")]
		[SerializeField] private int _baseMaxAmmo;
		private int _newMaxAmmo;
		private int _maxAmmoUpgrades;

		[Header("Health Regen Upgrades")]
		[SerializeField] private int _baseHealthRegen;
		private int _newHealthRegen;
		private int _healthRegenUpgrades;
		#endregion

		#region Unity Callbacks
		void Start()
		{

		}

		[System.Obsolete]
		void Update()
		{
			var Dictionary = NetworkGameController.Instance.PlayerInventory.InventoryCount;
			if (Dictionary != null & !dictionary)
			{
                Debug.Log("Dictionary Assigned");
				dictionary = true;
            }

            _tin = Dictionary.TryGetValue(Inventory.RecolectableType.Tin, out int tin) ? tin : 0;
            _copper = Dictionary.TryGetValue(Inventory.RecolectableType.Copper, out int copper) ? copper : 0;
            _iron = Dictionary.TryGetValue(Inventory.RecolectableType.Iron, out int iron) ? iron : 0;

            _reloadSpeedUpgrades = _iron / 10;
            if (_reloadSpeedUpgrades > 0 && _reloadSpeedUpgrades < 10)
                ReloadSpeedUpgrade();

            _maxAmmoUpgrades = _tin / 5;
            if (_maxAmmoUpgrades > 0 && _maxAmmoUpgrades < 20)
                MaxAmmoUpgrade();

            _healthRegenUpgrades = _copper / 10;
            if (_healthRegenUpgrades > 0)
                HealthRegenUpgrade();
        }
        #endregion

        #region Private Methods
        private void MaxAmmoUpgrade()
		{
			_newMaxAmmo = _baseMaxAmmo + _maxAmmoUpgrades;
			Debug.Log("New Max Ammo: " + _newMaxAmmo);
			OnMaxAmmoUpgraded?.Invoke(_newMaxAmmo);
		}

		private void ReloadSpeedUpgrade()
		{
			_newReloadSpeed = _baseReloadSpeed - ((_baseReloadSpeed * 5 * _reloadSpeedUpgrades / 100));
			Debug.Log("new Reload Speed: " + _newReloadSpeed);
            OnReloadSpeedUpgraded?.Invoke(_newReloadSpeed);
		}

		private void HealthRegenUpgrade()
        {
            _newHealthRegen = _baseHealthRegen * _healthRegenUpgrades;
            Debug.Log("Health Regen: " + _newHealthRegen);
            OnHealthRegenUpgraded?.Invoke(_newHealthRegen);
        }
		#endregion
	}
}