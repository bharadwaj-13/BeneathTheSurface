using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    public float punchDamage = 1f;
    public float punchRange = 0.5f;
    public float punchCooldown = 0.3f;
    private float lastPunchTime = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Time.time >= lastPunchTime + punchCooldown)
            {
                Punch();
                lastPunchTime = Time.time;
            }
        }
    }

    void Punch()
    {
        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, punchRange);

        foreach (Collider2D hit in hitObjects)
        {
            if (hit.CompareTag("Monster"))
            {
                MonsterHealth monster = hit.GetComponent<MonsterHealth>();
                if (monster != null)
                {
                    monster.TakeDamage(punchDamage);
                    Debug.Log("Punch hit monster!");
                }
            }
        }
    }
}