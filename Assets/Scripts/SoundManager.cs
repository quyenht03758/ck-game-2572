using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip bgm;

    void Awake()
    {
        // Dam bao chi co 1 SoundManager ton tai
        if (FindObjectsByType<SoundManager>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.clip = bgm;
        source.loop = true;
        source.volume = 0.5f;
        source.Play();
    }
}
