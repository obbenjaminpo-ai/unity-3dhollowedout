using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class WeaponDefinition
{
    public string  name         = "Weapon";
    public bool    isMelee      = false;
    public float   damage       = 25f;
    public float   range        = 100f;
    public float   fireRate     = 0.12f;   
    public bool    automatic    = true;
    public int     magazineSize = 30;
    public int     reserveAmmo  = 120;
    public float   reloadTime   = 1.8f;
    public float   spread       = 0.4f;    
}

public class PlayerWeapons : MonoBehaviour
{
    [Header("References")]
    public ThirdPersonCamera cameraRig;
    public Transform aimOrigin;              
    public Transform weaponHolder;           
    public LayerMask hitLayers = ~0;

    [Header("Slots: 0 = Primary, 1 = Secondary, 2 = Melee")]
    public WeaponDefinition[] slots = new WeaponDefinition[3];

    [Header("Melee")]
    public float meleeRadius = 0.6f;

    [Header("Visuals")]
    public Transform[] equippedModels = new Transform[3]; 
    public Transform muzzlePoint; 
    public ParticleSystem activeMuzzleFlash; 
    public LineRenderer bulletTracer; 
    
    private float tracerTimer = 0f; 

    // ---- Public state ----
    public int CurrentSlot { get; private set; }
    public bool IsAiming   { get; private set; }
    public bool IsReloading { get; private set; }
    public WeaponDefinition CurrentWeapon =>
        (slots != null && CurrentSlot >= 0 && CurrentSlot < slots.Length) ? slots[CurrentSlot] : null;
    
    public int CurrentAmmo  => (slots == null || CurrentSlot < 0 || CurrentSlot >= slots.Length) ? 0 : magAmmo[CurrentSlot];
    public int ReserveAmmo  => (slots == null || CurrentSlot < 0 || CurrentSlot >= slots.Length) ? 0 : reserveAmmo[CurrentSlot];

    // ---- Events for UI ----
    public event Action OnAmmoChanged;
    public event Action<int> OnWeaponChanged;

    private int[] magAmmo;
    private int[] reserveAmmo;
    private float nextFireTime;
    public bool[] unlockedWeapons = new bool[3];

    void Awake()
    {
        int n = slots != null ? slots.Length : 0;
        magAmmo = new int[n];
        reserveAmmo = new int[n];
        unlockedWeapons = new bool[n]; 

        for (int i = 0; i < n; i++)
        {
            if (slots[i] == null) continue;
            magAmmo[i]    = slots[i].magazineSize;
            reserveAmmo[i] = slots[i].reserveAmmo;
        }
        CurrentSlot = -1; // Start unarmed
    }

    void Update()
    {
        bool canControl = Cursor.lockState == CursorLockMode.Locked;

        if (canControl)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchSlot(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchSlot(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchSlot(2);
            if (Input.GetKeyDown(KeyCode.X))      SwitchSlot(-1); 
        }

        bool wantAim = canControl && Input.GetMouseButton(1)
                       && CurrentWeapon != null && !CurrentWeapon.isMelee
                       && !IsReloading;
        IsAiming = wantAim;
        if (cameraRig != null) cameraRig.IsAiming = IsAiming;

        // --- TIMER FOR TRACER LINE ---
        if (tracerTimer > 0f)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f && bulletTracer != null)
            {
                bulletTracer.enabled = false; // Turn off when time is up
            }
        }

        if (!canControl || CurrentWeapon == null) return;

        if (Input.GetKeyDown(KeyCode.R)) Reload();

        bool fire = CurrentWeapon.automatic
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (fire && Time.time >= nextFireTime && !IsReloading)
        {
            nextFireTime = Time.time + CurrentWeapon.fireRate;
            TryFire();
        }
    }

    void LateUpdate()
    {
        if (weaponHolder != null && aimOrigin != null && CurrentWeapon != null && !CurrentWeapon.isMelee)
        {
            Vector3 aimTarget = aimOrigin.position + aimOrigin.forward * 50f;
            Vector3 lookDir = aimTarget - weaponHolder.position;
            
            Quaternion targetRotation = Quaternion.LookRotation(lookDir, Vector3.up) * Quaternion.Euler(0, 180f, 0);
            
            weaponHolder.rotation = targetRotation;
        }
        else if (weaponHolder != null)
        {
            weaponHolder.localRotation = Quaternion.identity;
        }
    }

    public void SwitchSlot(int index)
    {
        if (index < -1 || index >= slots.Length) return;
        if (index == CurrentSlot) return;
        if (index >= 0 && slots[index] == null) return;
        if (index >= 0 && !unlockedWeapons[index]) return; 

        StopAllCoroutines();
        IsReloading = false;
        CurrentSlot = index;
        IsAiming = false;
        if (cameraRig != null) cameraRig.IsAiming = false;

        for (int i = 0; i < equippedModels.Length; i++)
        {
            if (equippedModels[i] != null)
                equippedModels[i].gameObject.SetActive(i == index);
        }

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

        float s = CurrentWeapon.spread * (IsAiming ? 0.35f : 1f);
        dir = Quaternion.Euler(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), 0f) * dir;

        Vector3 hitPoint = origin + (dir * CurrentWeapon.range);

        if (Physics.Raycast(origin, dir, out RaycastHit hit, CurrentWeapon.range, hitLayers, QueryTriggerInteraction.Ignore))
        {
            hitPoint = hit.point;
            var dmg = hit.collider.GetComponentInParent<IDamageable>();
            if (dmg != null) dmg.TakeDamage(CurrentWeapon.damage);
        }

        if (activeMuzzleFlash != null) activeMuzzleFlash.Play(); 

        if (muzzlePoint != null && bulletTracer != null)
        {
            muzzlePoint.LookAt(hitPoint); 

            bulletTracer.enabled = true;
            bulletTracer.SetPosition(0, muzzlePoint.position);
            bulletTracer.SetPosition(1, hitPoint);
            
            tracerTimer = 0.02f; 
        }
    }

    void MeleeAttack()
    {
        Vector3 center = transform.position + Vector3.up * 1.0f + transform.forward * 0.8f;
        Collider[] hits = Physics.OverlapSphere(center, meleeRadius, hitLayers, QueryTriggerInteraction.Ignore);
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

    public void PickupWeapon(int slotIndex, GameObject visualPrefab, Vector3 posOffset, Vector3 rotOffset)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
        {
            unlockedWeapons[slotIndex] = true;

            if (equippedModels[slotIndex] != null)
            {
                Destroy(equippedModels[slotIndex].gameObject);
            }

            GameObject newModel = Instantiate(visualPrefab, weaponHolder);
            newModel.transform.localPosition = posOffset;
            newModel.transform.localRotation = Quaternion.Euler(rotOffset);

            Transform newMuzzle = newModel.transform.Find("MuzzlePoint");
            if (newMuzzle != null) muzzlePoint = newMuzzle;

            ParticleSystem newFlash = newModel.GetComponentInChildren<ParticleSystem>();
            if (newFlash != null) activeMuzzleFlash = newFlash;

            equippedModels[slotIndex] = newModel.transform;
            SwitchSlot(slotIndex);
        }
    }
}