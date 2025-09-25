using UnityEngine;

public class PersistentObject : MonoBehaviour
{
    void Awake()
    {
        // Prevents this GameObject from being destroyed when a new scene is loaded.
        DontDestroyOnLoad(this.gameObject);

    }
}
