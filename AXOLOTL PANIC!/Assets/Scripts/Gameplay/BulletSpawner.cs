
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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

            yield return new WaitForSeconds(1f);

            tiempo--;
        }

        countdownText.text = "A JUGAR";

        yield return new WaitForSeconds(0.5f);

        // Ocultar Canvas
        countdownCanvas.SetActive(false);

        // Iniciar cronómetro
        contador.Iniciar();

        // Comenzar aparición de proyectiles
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

            yield return new WaitForSecondsRealtime(1f);

            tiempo--;
        }

        countdownText.text = "A JUGAR";

        yield return new WaitForSecondsRealtime(0.5f);

        countdownCanvas.SetActive(false);

        Time.timeScale = 1f;
    }
}
