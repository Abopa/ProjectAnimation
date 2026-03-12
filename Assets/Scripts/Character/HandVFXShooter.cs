using UnityEngine;

public class HandVFXShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Animator animator;

    [Header("Prefabs")]
    [SerializeField] private GameObject muzzleVfxPrefab;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Shoot Settings")]
    [SerializeField] private float projectileSpeed = 20f;
    [SerializeField] private float projectileLifetime = 5f;
    [SerializeField] private KeyCode shootKey = KeyCode.Mouse0;

    [Header("Animation")]
    [SerializeField] private string castTrigger = "Cast";

    private void Update()
    {
        if (Input.GetKeyDown(shootKey))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        NetworkPlayer player = GetComponent<NetworkPlayer>();
        if (player != null && !player.IsActiveRagdoll)
            return;

        if (muzzle == null || playerCamera == null)
        {
            Debug.LogWarning("Muzzle or Camera not assigned!");
            return;
        }

        // анимация
        if (animator != null)
        {
            animator.SetTrigger(castTrigger);
        }

        // направление выстрела
        Vector3 direction = playerCamera.transform.forward;

        // spawn позиция немного впереди
        Vector3 spawnPos = muzzle.position + direction * 0.2f;

        // VFX на руке
        if (muzzleVfxPrefab != null)
        {
            GameObject vfx = Instantiate(muzzleVfxPrefab, muzzle.position, muzzle.rotation);
            Destroy(vfx, 2f);
        }

        // projectile
        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));

            Rigidbody rb = proj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = direction * projectileSpeed;
            }
            else
            {
                Debug.LogWarning("Projectile has no Rigidbody!");
            }

            Destroy(proj, projectileLifetime);
        }
        else
        {
            Debug.LogWarning("Projectile Prefab is not assigned!");
        }
    }
}