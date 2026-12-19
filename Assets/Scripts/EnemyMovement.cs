using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;
    private int currentWaypointIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentWaypointIndex < waypoints.Length)
        {
            Transform targetWaypoint = waypoints[currentWaypointIndex];

            // Двигаем врага к следующей точке
            transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

            // Определяем направление движения
            Vector3 direction = targetWaypoint.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 0), 5f * Time.deltaTime);

            // Переход к следующему waypoint при достижении точки
            if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
            {
                currentWaypointIndex++;

                // Проверяем, достиг ли враг конца маршрута
                if (currentWaypointIndex >= waypoints.Length)
                {
                    // Здесь можно добавить, например, урон базе
                    // BaseHealth.Instance.TakeDamage(1);

                    Destroy(gameObject); // Уничтожаем врага
                }
            }
        }
    }
}
