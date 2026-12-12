using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   // swap for TMPro if you prefer TextMeshPro

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mapPanel;          // M
    public GameObject inventoryPanel;    // I
    public GameObject menuPanel;         // ESC

    [Header("HUD")]
    public Text ammoText;
    public Text weaponNameText;
    public Text interactText;

    [Header("References")]
    public PlayerWeapons weapons;

    private bool mapOpen, invOpen, menuOpen;

    void Start()
    {
        SetPanel(mapPanel, false);
        SetPanel(inventoryPanel, false);
        SetPanel(menuPanel, false);
        RefreshCursor();

        if (weapons != null)
        {
            weapons.OnAmmoChanged   += UpdateAmmo;
            weapons.OnWeaponChanged += _ => UpdateAmmo();
        }
        UpdateAmmo();
        SetInteractPrompt("");
    }

    void OnDestroy()
    {
        if (weapons != null) weapons.OnAmmoChanged -= UpdateAmmo;
    }

    void Update()
    {
        // ESC has priority
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuOpen)                   SetMenu(false);
            else if (mapOpen || invOpen)    CloseAll();
            else                            SetMenu(true);
            return;
        }

        if (menuOpen) return;

        if (Input.GetKeyDown(KeyCode.M)) Toggle(mapPanel, ref mapOpen);
        if (Input.GetKeyDown(KeyCode.I)) Toggle(inventoryPanel, ref invOpen);
    }

    // ------------------------------------------------------------------
    void Toggle(GameObject panel, ref bool state)
    {
        state = !state;
        SetPanel(panel, state);
        if (state) { mapOpen = panel == mapPanel ? true : mapOpen; invOpen = panel == inventoryPanel ? true : invOpen; }
        RefreshCursor();
    }

    void SetMenu(bool open)
    {
        menuOpen = open;
        SetPanel(menuPanel, open);
        RefreshCursor();
    }

    void CloseAll()
    {
        mapOpen = invOpen = menuOpen = false;
        SetPanel(mapPanel, false);
        SetPanel(inventoryPanel, false);
        SetPanel(menuPanel, false);
        RefreshCursor();
    }

    void SetPanel(GameObject panel, bool active)
    {
        if (panel != null) panel.SetActive(active);
    }

    void RefreshCursor()
    {
        bool anyOpen = mapOpen || invOpen || menuOpen;
        Cursor.lockState = anyOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible   = anyOpen;
        Time.timeScale   = menuOpen ? 0f : 1f;
    }

    public void SetInteractPrompt(string text)
    {
        if (interactText != null) interactText.text = text;
    }

  public GameObject crosshairImage; // Add this near the top with your other UI elements

    void UpdateAmmo()
    {
        if (weapons == null) return;

        bool hasGun = weapons.CurrentWeapon != null && !weapons.CurrentWeapon.isMelee;

        if (weaponNameText != null) weaponNameText.gameObject.SetActive(hasGun);
        if (ammoText != null) ammoText.gameObject.SetActive(hasGun);
        
        // NEW: Show/hide crosshair
        if (crosshairImage != null) crosshairImage.SetActive(hasGun);

        if (hasGun)
        {
            weaponNameText.text = weapons.CurrentWeapon.name;
            ammoText.text = $"{weapons.CurrentAmmo} / {weapons.ReserveAmmo}";
        }
    }
}