
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Dino.Utility.Audio;

public class BulletSpawner : MonoBehaviour
{
    [Header("Configuracion de las balas")]
    public List<GameObject> bulletPrefabs;
    public Transform[] spawnPoints;

    [Header("Tiempo entre disparos")]
    public float minTime = 0.5f;
    public float maxTime = 2f;

    [Header("Cuenta regresiva")]
    public GameObject countdownCanvas;
    public TextMeshProUGUI countdownText;
    public float countdownTime = 3f;

    private Coroutine spawnCoroutine;

    [Header("Contador de partida")]
    public Contador contador;
    public static BulletSpawner Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    void Start()
    {
        if (bulletPrefabs == null || bulletPrefabs.Count == 0)
        {
            Debug.LogError("Falta asignar los prefabs de las balas.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Debes asignar al menos un punto de aparicion.");
            return;
        }

        if (contador == null || countdownCanvas == null || countdownText == null)
        {
            Debug.LogError("Faltan referencias en el Inspector.");
            return;
        }

        minTime = Mathf.Max(0.05f, minTime);
        maxTime = Mathf.Max(minTime, maxTime);

        // Mostrar Canvas de cuenta regresiva
        countdownCanvas.SetActive(true);

        // Comenzar cuenta regresiva
        StartCoroutine(Countdown());
    }


    IEnumerator Countdown()
    {
        float tiempo = countdownTime;

        while (tiempo > 0)
        {
            countdownText.text = Mathf.CeilToInt(tiempo).ToString();

            AudioManager.Instance.PlaySound("Contador_321");

            yield return new WaitForSeconds(1f);

            tiempo--;
        }

        AudioManager.Instance.PlaySound("Contador_Ajugar");
        countdownText.text = "GO!";


        yield return new WaitForSeconds(0.5f);

        countdownCanvas.SetActive(false);

        contador.Iniciar();

        spawnCoroutine = StartCoroutine(SpawnContinuously());
    }


    IEnumerator SpawnContinuously()
    {
        while (true)
        {
            int index = Random.Range(0, spawnPoints.Length);
            Transform spawn = spawnPoints[index];

            if (spawn != null)
            {
                GameObject bulletPrefab = bulletPrefabs[
                    Random.Range(0, bulletPrefabs.Count)
                ];

                if (bulletPrefab != null)
                {
                    Instantiate(
                        bulletPrefab,
                        spawn.position,
                        spawn.rotation
                    );
                    // Reproducir sonido al aparecer la bala
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlaySound("Bullet");
                    }
                }
            }

            float waitTime = Random.Range(minTime, maxTime);

            yield return new WaitForSeconds(waitTime);
        }
    }

    public void ReanudarConCuentaRegresiva()
    {
        StartCoroutine(CountdownResume());
    }



    IEnumerator CountdownResume()
    {
        float tiempo = countdownTime;

        countdownCanvas.SetActive(true);

        while (tiempo > 0)
        {
            countdownText.text = Mathf.CeilToInt(tiempo).ToString();
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound("Contador_321");
            }

            yield return new WaitForSecondsRealtime(1f);

            tiempo--;
        }

        countdownText.text = "GO!";

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Contador_Ajugar");
        }

        yield return new WaitForSecondsRealtime(0.5f);

        countdownCanvas.SetActive(false);

        // ¡Reanudar el juego!
        Time.timeScale = 1f;
    }


}
