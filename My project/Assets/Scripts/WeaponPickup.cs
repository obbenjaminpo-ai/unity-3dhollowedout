using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickup : MonoBehaviour, IInteractable
{
    [Header("Weapon Data")]
    public WeaponDefinition weaponToPickup;

    public string Prompt => $"Pick up {weaponToPickup.name}";

    public void Interact(GameObject interactor)
    {
        PlayerWeapons playerWeapons = interactor.GetComponent<PlayerWeapons>();
        
        if (playerWeapons != null && weaponToPickup != null)
        {
            playerWeapons.AddWeapon(weaponToPickup);
            Destroy(gameObject); 
        }
    }
}