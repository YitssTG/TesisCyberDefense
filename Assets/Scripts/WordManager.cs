using UnityEngine;

public class WordManager : MonoBehaviour
{
    public string[] words = new string[]
    {
        "code",
        "cyber",
        "defense",
        "hack",
        "virus",
        "data"
    };

    public string GetRandomWord()
    {
        int index = Random.Range(0, words.Length);
        return words[index];
    }
}