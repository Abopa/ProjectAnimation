using UnityEngine;
using PixPlays.ElementalVFX;

public class MagicVfxShooter : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float shootDistance = 25f;
    [SerializeField] private float vfxDuration = 3f;
    [SerializeField] private float vfxRadius = 0f;
    [SerializeField] private LayerMask hitMask = ~0;

    private NetworkPlayer player;

    private void Awake()
    {
        player = GetComponent<NetworkPlayer>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
            Shoot();
    }

    private void Shoot()
    {
        if (player != null && !player.IsActiveRagdoll)
            return;

        if (playerCamera == null || muzzle == null || projectilePrefab == null)
        {
            Debug.LogWarning("Missing references!");
            return;
        }

        Vector3 source = muzzle.position;
        Vector3 target = GetAimPoint();

        Debug.Log($"Shoot from {source} to {target}");

        GameObject obj = Instantiate(projectilePrefab, source, Quaternion.identity);

        var projectile = obj.GetComponent<ProjectileVfx>();
        if (projectile == null)
        {
            Debug.LogWarning("ProjectileVfx component not found on prefab!");
            return;
        }

        projectile.Play(new VfxData(source, target, vfxDuration, vfxRadius));
    }

    private Vector3 GetAimPoint()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, shootDistance, hitMask))
        {
            Debug.Log("Raycast hit: " + hit.collider.name);
            return hit.point;
        }

        return ray.origin + ray.direction * shootDistance;
    }
}