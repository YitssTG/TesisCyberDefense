using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TypingManager : MonoBehaviour
{
    public TMP_InputField inputField;

    private List<Enemy> enemies = new List<Enemy>();

    void Start()
    {
        inputField.onSubmit.AddListener(OnSubmit);
        inputField.ActivateInputField();
    }

    public void RegisterEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);
    }

    void OnSubmit(string text)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].word.ToLower() == text.ToLower())
            {
                enemies[i].Die();
                break;
            }
        }

        inputField.text = "";
        inputField.ActivateInputField();
    }
}