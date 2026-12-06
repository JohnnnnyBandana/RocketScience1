using UnityEngine;

public class WindAmbience : MonoBehaviour
{
    private void Awake()
    {
        if (FindObjectsOfType<WindAmbience>().Length > 1) Destroy(gameObject);
        else DontDestroyOnLoad(gameObject);
    }
}
