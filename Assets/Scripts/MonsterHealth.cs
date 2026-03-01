using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MonsterHealth : MonoBehaviour
{
    public float maxHealth = 10f;
    private float currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Monster Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Monster died!");
        ShowVictory();
        Invoke("LoadLevel1", 2f);
    }

    void ShowVictory()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            GameObject textObj = new GameObject("VictoryText");
            textObj.transform.SetParent(canvas.transform, false);

            Text victoryText = textObj.AddComponent<Text>();
            victoryText.text = "YOU WIN!";
            victoryText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            victoryText.fontSize = 60;
            victoryText.alignment = TextAnchor.MiddleCenter;
            victoryText.color = Color.yellow;

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(400, 200);
        }
    }

    void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }
}