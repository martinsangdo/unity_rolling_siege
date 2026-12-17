using UnityEngine;

public sealed class Obstacle : MonoBehaviour
{
    public int hp = 2;
    public bool fence;
    public void Hit(int damage)
    {
        hp -= damage;
        if (hp <= 0) gameObject.SetActive(false);
    }
}
