using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public string word;

    private Transform target;
    private TypingManager typingManager;

    public void Init(string assignedWord, Transform playerTarget, TypingManager manager)
    {
        word = assignedWord;
        target = playerTarget;
        typingManager = manager;

        typingManager.RegisterEnemy(this);
    }

    void Update()
    {
        if (target != null)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime
            );
        }
    }

    public void Die()
    {
        typingManager.UnregisterEnemy(this);
        Destroy(gameObject);
    }
}