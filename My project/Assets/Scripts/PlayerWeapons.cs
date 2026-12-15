using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WeaponCategory { Primary, Secondary, Melee }

[Serializable]
public class WeaponDefinition
{
    public string name = "Weapon";
    public WeaponCategory category = WeaponCategory.Primary;
    public bool isMelee = false;
    public float damage = 25f;
    public float range = 100f;
    public float fireRate = 0.12f;
    public bool automatic = true;
    public int magazineSize = 30;
    public int reserveAmmo = 120;
    public float reloadTime = 1.8f;
    public float spread = 0.4f;

    [Header("3D Model & Offsets")]
    public GameObject visualPrefab;
    public Vector3 spawnPosOffset = Vector3.zero;
    public Vector3 spawnRotOffset = Vector3.zero;
    public AudioClip fireSound;
}

public class WeaponInstance
{
    public WeaponDefinition def;
    public int currentAmmo;
    public int currentReserve;

    public WeaponInstance(WeaponDefinition definition)
    {
        def = definition;
        currentAmmo = def.magazineSize;
        currentReserve = def.reserveAmmo;
    }
}

public class PlayerWeapons : MonoBehaviour
{
    [Header("References")]
    public ThirdPersonCamera cameraRig;
    public Transform aimOrigin;
    public Transform weaponHolder;
    public LayerMask hitLayers = ~0;

    [Header("Melee")]
    public float meleeRadius = 0.6f;

    [Header("Audio")]
    public AudioSource weaponAudioSource; // Optional
    public AudioClip gunshotSound;        // Default gunshot sound

    [Header("Visuals")]
    public Transform muzzlePoint;
    public ParticleSystem activeMuzzleFlash;
    public LineRenderer bulletTracer;
    private float tracerTimer = 0f;
    private GameObject activeWeaponVisual;

    [Header("Audio & Animation")]
    public AudioClip reloadSound;
    public Animator animator;

    [Header("Inventory (Runtime)")]
    public List<WeaponInstance> inventory = new List<WeaponInstance>();
    public WeaponInstance CurrentWeaponInstance { get; private set; }

    public event Action OnAmmoChanged;
    public event Action<int> OnWeaponChanged;

    public bool IsAiming { get; private set; }
    public bool IsReloading { get; private set; }
    public bool HasWeapon => CurrentWeaponInstance != null;
    public int CurrentAmmo => CurrentWeaponInstance != null ? CurrentWeaponInstance.currentAmmo : 0;
    public int ReserveAmmo => CurrentWeaponInstance != null ? CurrentWeaponInstance.currentReserve : 0;

    private float nextFireTime;

    void Update()
    {
        bool canControl = Cursor.lockState == CursorLockMode.Locked;

        if (canControl)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchCategory(WeaponCategory.Primary);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchCategory(WeaponCategory.Secondary);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchCategory(WeaponCategory.Melee);
            if (Input.GetKeyDown(KeyCode.X)) Unequip();

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0.1f) CycleWeapon(1);
            else if (scroll < -0.1f) CycleWeapon(-1);
        }

        bool wantAim = canControl && Input.GetMouseButton(1) && HasWeapon && !CurrentWeaponInstance.def.isMelee && !IsReloading;
        IsAiming = wantAim;
        if (cameraRig != null) cameraRig.IsAiming = IsAiming;

        if (tracerTimer > 0f)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f && bulletTracer != null) bulletTracer.enabled = false;
        }

        if (!canControl || !HasWeapon) return;

        if (Input.GetKeyDown(KeyCode.R)) Reload();

        bool fire = CurrentWeaponInstance.def.automatic ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);
        if (fire && Time.time >= nextFireTime && !IsReloading)
        {
            nextFireTime = Time.time + CurrentWeaponInstance.def.fireRate;
            TryFire();
        }
    }

    // --- THIS IS THE ONLY ROTATION CODE IN THIS SCRIPT ---
    /*
     void LateUpdate()
    {
        if (weaponHolder != null && aimOrigin != null && HasWeapon && !CurrentWeaponInstance.def.isMelee)
        {
            weaponHolder.rotation = aimOrigin.rotation;
        }
        else if (weaponHolder != null)
        {
            weaponHolder.localRotation = Quaternion.identity;
        }
    }
    */

    public void AddWeapon(WeaponDefinition def)
    {
        foreach (var inst in inventory)
        {
            if (inst.def == def) { EquipWeapon(inst); return; } 
        }

        WeaponInstance newInstance = new WeaponInstance(def);
        inventory.Add(newInstance);
        EquipWeapon(newInstance);
    }

    public void SwitchCategory(WeaponCategory cat)
    {
        List<WeaponInstance> catWeapons = inventory.FindAll(w => w.def.category == cat);
        if (catWeapons.Count == 0) return;

        if (HasWeapon && CurrentWeaponInstance.def.category == cat)
        {
            int currentIndex = catWeapons.IndexOf(CurrentWeaponInstance);
            int nextIndex = (currentIndex + 1) % catWeapons.Count;
            EquipWeapon(catWeapons[nextIndex]);
        }
        else
        {
            EquipWeapon(catWeapons[0]);
        }
    }

    public void CycleWeapon(int direction)
    {
        if (inventory.Count == 0) return;
        int currentIndex = HasWeapon ? inventory.IndexOf(CurrentWeaponInstance) : -1;
        int nextIndex = currentIndex + direction;

        if (nextIndex >= inventory.Count) nextIndex = 0;
        if (nextIndex < 0) nextIndex = inventory.Count - 1;

        EquipWeapon(inventory[nextIndex]);
    }

    public void Unequip()
    {
        CurrentWeaponInstance = null;
        if (activeWeaponVisual != null) Destroy(activeWeaponVisual);
        OnAmmoChanged?.Invoke();
        OnWeaponChanged?.Invoke(-1);
    }

    private void EquipWeapon(WeaponInstance instance)
    {
        if (CurrentWeaponInstance == instance) return;

        StopAllCoroutines();
        IsReloading = false;
        CurrentWeaponInstance = instance;
        IsAiming = false;
        if (cameraRig != null) cameraRig.IsAiming = false;

        if (activeWeaponVisual != null) Destroy(activeWeaponVisual);
        
        // Reset these to null so we don't hold onto the old gun's references!
        muzzlePoint = null;
        activeMuzzleFlash = null;

        if (instance.def.visualPrefab != null)
        {
            activeWeaponVisual = Instantiate(instance.def.visualPrefab, weaponHolder);
            activeWeaponVisual.transform.localPosition = instance.def.spawnPosOffset;
            activeWeaponVisual.transform.localRotation = Quaternion.Euler(instance.def.spawnRotOffset);

            // Look for the MuzzlePoint
            Transform newMuzzle = activeWeaponVisual.transform.Find("MuzzlePoint");
            if (newMuzzle != null)
            {
                muzzlePoint = newMuzzle;
            }
            else
            {
                // Fallback: If the gun doesn't have a MuzzlePoint, just use the gun's center
                muzzlePoint = activeWeaponVisual.transform; 
            }

            ParticleSystem newFlash = activeWeaponVisual.GetComponentInChildren<ParticleSystem>();
            if (newFlash != null) activeMuzzleFlash = newFlash;
        }

        OnWeaponChanged?.Invoke(inventory.IndexOf(instance));
        OnAmmoChanged?.Invoke();
    }
    
    void TryFire()
    {
        if (CurrentWeaponInstance.def.isMelee) { MeleeAttack(); return; }
        if (CurrentWeaponInstance.currentAmmo <= 0) { Reload(); return; }

        CurrentWeaponInstance.currentAmmo--;
        OnAmmoChanged?.Invoke();

        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Vector3 dir    = aimOrigin != null ? aimOrigin.forward   : transform.forward;

        float s = CurrentWeaponInstance.def.spread * (IsAiming ? 0.35f : 1f);
        dir = Quaternion.Euler(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), 0f) * dir;

        Vector3 hitPoint = origin + (dir * CurrentWeaponInstance.def.range);

        if (Physics.Raycast(origin, dir, out RaycastHit hit, CurrentWeaponInstance.def.range, hitLayers, QueryTriggerInteraction.Ignore))
        {
            hitPoint = hit.point;

            if (BulletImpactManager.Instance != null)
                BulletImpactManager.Instance.SpawnImpact(hit.point, hit.normal);

            var dmg = hit.collider.GetComponentInParent<IDamageable>();
            if (dmg != null && hit.collider.transform.root != transform.root)
            {
                dmg.TakeDamage(CurrentWeaponInstance.def.damage);

                if (HitmarkerUI.Instance != null)
                    HitmarkerUI.Instance.ShowHit();
            }
        }

        if (activeMuzzleFlash != null) activeMuzzleFlash.Play(); 

         AudioClip clipToPlay = (CurrentWeaponInstance != null && CurrentWeaponInstance.def.fireSound != null)
            ? CurrentWeaponInstance.def.fireSound
            : gunshotSound;

        if (clipToPlay != null)
        {
            if (weaponAudioSource != null)
            {
                weaponAudioSource.PlayOneShot(clipToPlay);
            }
            else
            {
                Vector3 soundPos = muzzlePoint != null ? muzzlePoint.position : transform.position;
                AudioSource.PlayClipAtPoint(clipToPlay, soundPos);
            }
        }

        if (muzzlePoint != null && bulletTracer != null)
        {
           // muzzlePoint.LookAt(hitPoint); 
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
            if (dmg != null) dmg.TakeDamage(CurrentWeaponInstance.def.damage);
        }
    }

     public void Reload()
    {
        if (IsReloading || !HasWeapon || CurrentWeaponInstance.def.isMelee) return;
        if (CurrentWeaponInstance.currentAmmo >= CurrentWeaponInstance.def.magazineSize) return;
        if (CurrentWeaponInstance.currentReserve <= 0) return;

        
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.SetTrigger("Reload");

        if (reloadSound != null)
            AudioSource.PlayClipAtPoint(reloadSound, transform.position, 0.8f);
        

        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        yield return new WaitForSeconds(CurrentWeaponInstance.def.reloadTime);

        int need = CurrentWeaponInstance.def.magazineSize - CurrentWeaponInstance.currentAmmo;
        int take = Mathf.Min(need, CurrentWeaponInstance.currentReserve);
        
        CurrentWeaponInstance.currentAmmo += take;
        CurrentWeaponInstance.currentReserve -= take;

        IsReloading = false;
        OnAmmoChanged?.Invoke();
    }
}