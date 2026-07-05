using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int bulletDamage = 10;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameState.Playing)
            return;

        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

        Shoot();
    }

    private void Shoot()
    {
        GameObject bullet = ObjectPoolManager.Instance.GetPlayerBullet();

        if (bullet == null)
            return;

        Vector3 startPosition = firePoint != null ? firePoint.position : arCamera.transform.position;
        Vector3 direction = arCamera.transform.forward;

        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Fire(startPosition, direction, bulletDamage, false);

        AudioManager.Instance.PlayPlayerShoot();
    }
}