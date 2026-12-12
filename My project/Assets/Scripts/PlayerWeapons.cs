using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class WeaponDefinition
{
    public string  name         = "Weapon";
    public bool    isMelee      = false;
    public float   damage       = 25f;
    public float   range        = 100f;
    public float   fireRate     = 0.12f;   // seconds between shots
    public bool    automatic    = true;
    public int     magazineSize = 30;
    public int     reserveAmmo  = 120;
    public float   reloadTime   = 1.8f;
    public float   spread       = 0.4f;    // degrees
}

public class PlayerWeapons : MonoBehaviour
{
    [Header("References")]
    public ThirdPersonCamera cameraRig;
    public Transform aimOrigin;              // usually the camera transform
    public Transform weaponHolder;           // visual attach point
    public LayerMask hitLayers = ~0;

    [Header("Slots: 0 = Primary (1), 1 = Secondary (2), 2 = Melee (3)")]
    public WeaponDefinition[] slots = new WeaponDefinition[3];

    [Header("Melee")]
    public float meleeRadius = 0.6f;

    // ---- Public state ----
    public int CurrentSlot { get; private set; }
    public bool IsAiming   { get; private set; }
    public bool IsReloading { get; private set; }
    public WeaponDefinition CurrentWeapon =>
        (slots != null && CurrentSlot >= 0 && CurrentSlot < slots.Length) ? slots[CurrentSlot] : null;
    public int CurrentAmmo  => (slots == null || CurrentSlot >= slots.Length) ? 0 : magAmmo[CurrentSlot];
    public int ReserveAmmo  => (slots == null || CurrentSlot >= slots.Length) ? 0 : reserveAmmo[CurrentSlot];

    // ---- Events for UI ----
    public event Action OnAmmoChanged;
    public event Action<int> OnWeaponChanged;

    private int[] magAmmo;
    private int[] reserveAmmo;
    private float nextFireTime;

    void Awake()
    {
        int n = slots != null ? slots.Length : 0;
        magAmmo = new int[n];
        reserveAmmo = new int[n];
        for (int i = 0; i < n; i++)
        {
            if (slots[i] == null) continue;
            magAmmo[i]    = slots[i].magazineSize;
            reserveAmmo[i] = slots[i].reserveAmmo;
        }
        CurrentSlot = -1; // START UNARMED
    }

    void Update()
    {
        bool canControl = Cursor.lockState == CursorLockMode.Locked;

        // ---- 1 / 2 / 3 weapon switching -------------------------------
        if (canControl)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchSlot(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchSlot(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchSlot(2);
        }

        // ---- Right mouse: aim down sights ------------------------------
        bool wantAim = canControl && Input.GetMouseButton(1)
                       && CurrentWeapon != null && !CurrentWeapon.isMelee
                       && !IsReloading;
        IsAiming = wantAim;
        if (cameraRig != null) cameraRig.IsAiming = IsAiming;

        if (!canControl || CurrentWeapon == null) return;

        // ---- R: reload --------------------------------------------------
        if (Input.GetKeyDown(KeyCode.R)) Reload();

        // ---- Left mouse: fire -------------------------------------------
        bool fire = CurrentWeapon.automatic
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (fire && Time.time >= nextFireTime && !IsReloading && !IsAiming || 
            fire && Time.time >= nextFireTime && !IsReloading)
        {
            nextFireTime = Time.time + CurrentWeapon.fireRate;
            TryFire();
        }
    }

    // ------------------------------------------------------------------
    public void SwitchSlot(int index)
    {
        if (slots == null || index < 0 || index >= slots.Length) return;
        if (index == CurrentSlot || slots[index] == null) return;

        StopAllCoroutines();
        IsReloading = false;
        CurrentSlot = index;
        IsAiming = false;
        if (cameraRig != null) cameraRig.IsAiming = false;

        OnWeaponChanged?.Invoke(index);
        OnAmmoChanged?.Invoke();
    }

    void TryFire()
    {
        if (CurrentWeapon.isMelee) { MeleeAttack(); return; }

        if (CurrentAmmo <= 0) { Reload(); return; }

        magAmmo[CurrentSlot]--;
        OnAmmoChanged?.Invoke();

        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Vector3 dir    = aimOrigin != null ? aimOrigin.forward   : transform.forward;

        // spread
        float s = CurrentWeapon.spread * (IsAiming ? 0.35f : 1f);
        dir = Quaternion.Euler(UnityEngine.Random.Range(-s, s),
                               UnityEngine.Random.Range(-s, s), 0f) * dir;

        if (Physics.Raycast(origin, dir, out RaycastHit hit,
                            CurrentWeapon.range, hitLayers, QueryTriggerInteraction.Ignore))
        {
            var dmg = hit.collider.GetComponentInParent<IDamageable>();
            if (dmg != null) dmg.TakeDamage(CurrentWeapon.damage);
        }
    }

    void MeleeAttack()
    {
        Vector3 center = transform.position + Vector3.up * 1.0f + transform.forward * 0.8f;
        Collider[] hits = Physics.OverlapSphere(center, meleeRadius, hitLayers,
                                                QueryTriggerInteraction.Ignore);
        foreach (var c in hits)
        {
            if (c.transform.root == transform.root) continue;
            var dmg = c.GetComponentInParent<IDamageable>();
            if (dmg != null) dmg.TakeDamage(CurrentWeapon.damage);
        }
    }

    public void Reload()
    {
        if (IsReloading || CurrentWeapon == null || CurrentWeapon.isMelee) return;
        if (CurrentAmmo >= CurrentWeapon.magazineSize) return;
        if (ReserveAmmo <= 0) return;
        StartCoroutine(ReloadRoutine(CurrentSlot));
    }

    IEnumerator ReloadRoutine(int slot)
    {
        IsReloading = true;
        yield return new WaitForSeconds(CurrentWeapon.reloadTime);

        int need = slots[slot].magazineSize - magAmmo[slot];
        int take = Mathf.Min(need, reserveAmmo[slot]);
        magAmmo[slot]    += take;
        reserveAmmo[slot] -= take;

        IsReloading = false;
        OnAmmoChanged?.Invoke();
    }
}