
using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public EnemyChase enemy;
    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.GetComponent<CharacterController>() != null)
        {
            activated = true;
            enemy.StartChasing();
        }
    }
}
