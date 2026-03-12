using UnityEngine;

public class SimpleStaffAimShoot : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform muzzle;

    [Header("Prefabs")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject muzzleVfxPrefab;

    [Header("Settings")]
    [SerializeField] private float projectileLifetime = 5f;
    [SerializeField] private KeyCode aimKey = KeyCode.Mouse1;
    [SerializeField] private KeyCode shootKey = KeyCode.Mouse0;

    [Header("Animation")]
    [SerializeField] private string castTrigger = "Cast";

    private void Update()
    {
        if (animator != null)
            animator.SetBool("IsAiming", Input.GetKey(aimKey));

        if (Input.GetKeyDown(shootKey))
            Shoot();
    }

    private void Shoot()
    {
        if (muzzle == null || projectilePrefab == null)
        {
            Debug.LogWarning("Missing references!");
            return;
        }

        if (animator != null && !string.IsNullOrEmpty(castTrigger))
            animator.SetTrigger(castTrigger);

        Vector3 direction = muzzle.forward;
        Vector3 spawnPos = muzzle.position + muzzle.forward * 0.05f;

        Debug.DrawRay(muzzle.position, muzzle.forward * 3f, Color.red, 2f);
        Debug.Log($"MUZZLE FORWARD = {muzzle.forward}");

        if (muzzleVfxPrefab != null)
        {
            GameObject vfx = Instantiate(muzzleVfxPrefab, muzzle.position, muzzle.rotation);
            Destroy(vfx, 2f);
        }

        GameObject proj = Instantiate(projectilePrefab, spawnPos, muzzle.rotation);

        SimpleProjectile projectile = proj.GetComponent<SimpleProjectile>();
        if (projectile != null)
        {
            projectile.Launch(direction);
        }
        else
        {
            Rigidbody rb = proj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = direction.normalized * 20f;
            }
            else
            {
                Debug.LogWarning("Projectile has no SimpleProjectile and no Rigidbody!");
            }
        }

        Destroy(proj, projectileLifetime);
    }
}