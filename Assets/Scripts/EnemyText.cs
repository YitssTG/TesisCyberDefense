using UnityEngine;
using TMPro;

public class EnemyText : MonoBehaviour
{
    public TextMeshPro textMesh;
    private Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    void Update()
    {
        textMesh.text = enemy.word;
    }
}