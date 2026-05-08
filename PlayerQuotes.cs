using UnityEngine;

public class PlayerQuotes : MonoBehaviour
{
    [Header("Настройки звука")]
    public AudioSource audioSource;
    public AudioClip[] quotes; // Массив для твоих аудиофайлов

    [Header("Таймер (в секундах)")]
    public float minTimeBetweenQuotes = 20f;
    public float maxTimeBetweenQuotes = 50f;

    private float timer;

    void Start()
    {
        // Если забыл привязать AudioSource, скрипт найдет его сам
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // Запускаем первый отсчет
        SetRandomTimer();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            PlayRandomQuote();
            SetRandomTimer(); // Перезапускаем таймер
        }
    }

    void PlayRandomQuote()
    {
        // Проверяем, есть ли фразы в массиве и не говорит ли он прямо сейчас
        if (quotes.Length > 0 && !audioSource.isPlaying)
        {
            int randomIndex = Random.Range(0, quotes.Length);
            audioSource.PlayOneShot(quotes[randomIndex]);
            Debug.Log("Герой выдал базу!");
        }
    }

    void SetRandomTimer()
    {
        timer = Random.Range(minTimeBetweenQuotes, maxTimeBetweenQuotes);
    }
}
