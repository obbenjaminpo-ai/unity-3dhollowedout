using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickup : MonoBehaviour, IInteractable
{
    public string promptMessage = "Pick up Weapon";
    public int slotIndex = 0; 
    public string weaponName = "Rifle";
    
    [Tooltip("Drag the specific 3D model of this gun here")]
    public GameObject weaponVisualPrefab; 

    [Header("Fix Gun Direction")]
    public Vector3 spawnPositionOffset = Vector3.zero;
    public Vector3 spawnRotationOffset = Vector3.zero;

    public string Prompt => promptMessage;

    public void Interact(GameObject interactor)
    {
        PlayerWeapons playerWeapons = interactor.GetComponent<PlayerWeapons>();
        
        if (playerWeapons != null && weaponVisualPrefab != null)
        {
            // Pass the offsets to the player script
            playerWeapons.PickupWeapon(slotIndex, weaponVisualPrefab, spawnPositionOffset, spawnRotationOffset);
            Destroy(gameObject); 
        }
    }
}