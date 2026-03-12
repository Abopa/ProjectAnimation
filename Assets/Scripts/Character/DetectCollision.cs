using UnityEngine;

public class DetectCollision : MonoBehaviour
{
    NetworkPlayer networkPlayer;

    void Awake()
    {
        networkPlayer = GetComponentInParent<NetworkPlayer>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Если уже ragdoll — ничего не делаем
        if (!networkPlayer.IsActiveRagdoll)
            return;

        // Проверяем что объект наносит урон
        if (!collision.collider.CompareTag("CauseDamage"))
            return;

        // Игнорируем столкновения с самим собой
        if (collision.collider.transform.root == networkPlayer.transform)
            return;

        // Переводим персонажа в ragdoll
        networkPlayer.OnPlayerBodyPartHit();
    }
}