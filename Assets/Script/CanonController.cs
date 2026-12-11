
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class CanonController : MonoBehaviour
{
    public AudioSource audioDisparo;
    public Animator animator;
    public ParticleSystem particle_shoot;
    [Header("Configuracion del cañon")]
    public Transform puntoDisparo;
    [Header("Control del cañón")]
    public bool puedeMover = true;
    public bool puedeDisparar = true;
    [Header("Apuntado")]
    public float sensibilidad = 0.5f;
    public float anguloMinimoVertical = -10f;
    public float anguloMaximoVertical = 70f;
    public float anguloMinimoHorizontal = -60f;
    public float anguloMaximoHorizontal = 60f;

    [Header("Suavizado del movimiento")]
    [Range(0.01f, 1f)]
    public float suavidadMovimiento = 0.15f;

    private float velocidadSuavizado = 0f;

    private float anguloVertical = 20f;
    private float anguloHorizontal = 0f;

    private float anguloVerticalObjetivo = 20f;
    private float anguloHorizontalObjetivo = 0f;

    [Header("Controles New Input System")]
    [SerializeField] private InputActionReference apuntar;
    [SerializeField] private InputActionReference arrastrar;
    [SerializeField] private InputActionReference movimiento;
    [SerializeField] private InputActionReference disparar;

    public float velocidadTeclado = 60f;

    [Header("Disparo")]
    public float fuerzaDisparo = 15f;

    [Min(0.1f)]
    public float cadenciaDisparo = 5f;

    private float siguienteDisparo = 0f;

    [Header("Object Pooling")]
    public GameObject pelotaPrefab;

    [Min(1)]
    public int cantidadInicialPelotas = 10;

    public float tiempoVidaPelota = 8f;

    [Header("Contenedor de pelotas")]
    public Transform contenedorPelotas;

    private Vector2 posicionAnterior;
    private bool arrastrando = false;

    private Queue<GameObject> poolPelotas =
        new Queue<GameObject>();


    private bool botonDisparoPresionado = false;

    public void PresionarDisparo()
    {
        botonDisparoPresionado = true;
    }

    public void SoltarDisparo()
    {
        botonDisparoPresionado = false;
    }
    // -------------------------
    // INPUT SYSTEM
    // -------------------------

    void OnEnable()
    {
        apuntar?.action.Enable();
        arrastrar?.action.Enable();
        movimiento?.action.Enable();
        disparar?.action.Enable();
        Timer.OnTimerStart += ActivarDisparo;
        Timer.OnTimerStart += ActivarMovimiento;
        Timer.OnTimerFinish += DesactivarMovimiento;
        Timer.OnTimerFinish += DesactivarDisparo;
        PauseManager.OnGamePaused += DesactivarDisparo;
        PauseManager.OnGamePaused += DesactivarMovimiento;
        PauseManager.OnGameResumed += ActivarDisparo;
        PauseManager.OnGameResumed += ActivarMovimiento;
        
    }

    void OnDisable()
    {
        apuntar?.action.Disable();
        arrastrar?.action.Disable();
        movimiento?.action.Disable();
        disparar?.action.Disable();
        Timer.OnTimerStart -= ActivarDisparo;
        Timer.OnTimerStart -= ActivarMovimiento;
        PauseManager.OnGamePaused -= DesactivarDisparo;
        PauseManager.OnGamePaused -= DesactivarMovimiento;
        PauseManager.OnGameResumed -= ActivarDisparo;
        Timer.OnTimerFinish -= DesactivarMovimiento;
        Timer.OnTimerFinish -= DesactivarDisparo;
        PauseManager.OnGameResumed -= ActivarMovimiento;
    }

    void Start()
    {
        anguloVerticalObjetivo = anguloVertical;
        anguloHorizontalObjetivo = anguloHorizontal;

        ActualizarRotacion();
        CrearPool();
    }

    void Update()
    {
    if (puedeMover)
    {
        ControlarApuntado();
        ControlarTeclado();
        SuavizarMovimiento();
    }

    if (puedeDisparar)
    {
        ControlarDisparoAutomatico();
    }
    }

    // -------------------------
    // APUNTADO MOUSE
    // -------------------------

    void ControlarApuntado()
    {
        if (arrastrar == null || apuntar == null)
            return;

        var boton = arrastrar.action;
        var posicion = apuntar.action;

        if (boton.WasPressedThisFrame())
        {
            posicionAnterior = posicion.ReadValue<Vector2>();
            arrastrando = true;
        }

        if (boton.IsPressed() && arrastrando)
        {
            Vector2 posicionActual =
                posicion.ReadValue<Vector2>();

            float diferenciaX =
                posicionActual.x - posicionAnterior.x;

            float diferenciaY =
                posicionActual.y - posicionAnterior.y;

            anguloHorizontalObjetivo +=
                diferenciaX * sensibilidad;

            anguloVerticalObjetivo +=
                diferenciaY * sensibilidad;

            LimitarAngulos();

            posicionAnterior = posicionActual;
        }

        if (boton.WasReleasedThisFrame())
        {
            arrastrando = false;
        }
    }

    // -------------------------
    // CONTROLES TECLADO
    // -------------------------

    void ControlarTeclado()
    {
        if (movimiento == null)
            return;

        Vector2 direccion =
            movimiento.action.ReadValue<Vector2>();

        anguloHorizontalObjetivo +=
            direccion.x * velocidadTeclado * Time.deltaTime;

        anguloVerticalObjetivo +=
            direccion.y * velocidadTeclado * Time.deltaTime;

        LimitarAngulos();
    }

    // -------------------------
    // LIMITAR ANGULOS
    // -------------------------

    void LimitarAngulos()
    {
        anguloHorizontalObjetivo = Mathf.Clamp(
            anguloHorizontalObjetivo,
            anguloMinimoHorizontal,
            anguloMaximoHorizontal
        );

        anguloVerticalObjetivo = Mathf.Clamp(
            anguloVerticalObjetivo,
            anguloMinimoVertical,
            anguloMaximoVertical
        );
    }

    // -------------------------
    // SUAVIZAR MOVIMIENTO
    // -------------------------

    void SuavizarMovimiento()
    {
        anguloHorizontal = Mathf.SmoothDamp(
            anguloHorizontal,
            anguloHorizontalObjetivo,
            ref velocidadSuavizado,
            suavidadMovimiento
        );

        anguloVertical = Mathf.Lerp(
            anguloVertical,
            anguloVerticalObjetivo,
            1f - Mathf.Exp(
                -Time.deltaTime /
                Mathf.Max(0.001f, suavidadMovimiento)
            )
        );

        ActualizarRotacion();
    }

    // -------------------------
    // ACTUALIZAR ROTACION
    // -------------------------

    void ActualizarRotacion()
    {
        transform.localRotation = Quaternion.Euler(
            -anguloVertical,
            anguloHorizontal,
            0f
        );
    }

    // -------------------------
    // CREAR OBJECT POOL
    // -------------------------

    void CrearPool()
    {
        if (pelotaPrefab == null)
        {
            Debug.LogError("Falta asignar el prefab de pelota.");
            return;
        }

        for (int i = 0; i < cantidadInicialPelotas; i++)
        {
            GameObject pelota = Instantiate(
                pelotaPrefab,
                contenedorPelotas
            );

            pelota.SetActive(false);
            poolPelotas.Enqueue(pelota);
        }
    }

    // -------------------------
    // OBTENER PELOTA
    // -------------------------

    GameObject ObtenerPelota()
    {
        GameObject pelota;

        if (poolPelotas.Count > 0)
        {
            pelota = poolPelotas.Dequeue();
        }
        else
        {
            pelota = Instantiate(
                pelotaPrefab,
                contenedorPelotas
            );
        }

        return pelota;
    }

    // -------------------------
    // DEVOLVER PELOTA
    // -------------------------

    public void DevolverPelota(GameObject pelota)
    {
        if (pelota == null || !pelota.activeSelf)
            return;

        Rigidbody rb = pelota.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        pelota.SetActive(false);
        poolPelotas.Enqueue(pelota);
    }

    // -------------------------
    // DISPARAR
    // -------------------------

    public void Disparar()
    {
        if (puntoDisparo == null || pelotaPrefab == null)
            return;

        GameObject pelota = ObtenerPelota();

        pelota.transform.SetPositionAndRotation(
            puntoDisparo.position,
            puntoDisparo.rotation
        );
        
        
        pelota.SetActive(true);

        Rigidbody rb = pelota.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(
                puntoDisparo.forward * fuerzaDisparo,
                ForceMode.Impulse
            );
            particle_shoot.Play();
            animator.Play("Shoot",0,0f);

        if (audioDisparo != null)
            audioDisparo.Play();
        }

        StartCoroutine(DevolverDespuesDeTiempo(pelota));
    }

    // -------------------------
    // DEVOLVER DESPUES DE TIEMPO
    // -------------------------

    IEnumerator DevolverDespuesDeTiempo(GameObject pelota)
    {
        yield return new WaitForSeconds(tiempoVidaPelota);

        if (pelota != null && pelota.activeSelf)
            DevolverPelota(pelota);
    }

    // -------------------------
    // DISPARO AUTOMATICO
    // -------------------------

    void ControlarDisparoAutomatico()
    {
        bool disparoTeclado = disparar != null &&
                            disparar.action.IsPressed();

        if (disparoTeclado || botonDisparoPresionado)
        {
            if (Time.time >= siguienteDisparo)
            {
                Disparar();

                siguienteDisparo = Time.time +
                    (1f / Mathf.Max(0.1f, cadenciaDisparo));
            }
        }
    }

    public void ActivarMovimiento()
    {
        puedeMover = true;
    }

    public void DesactivarMovimiento()
    {
        puedeMover = false;
    }

    public void ActivarDisparo()
    {
        puedeDisparar = true;
        botonDisparoPresionado = false;
    }

    public void DesactivarDisparo()
    {
        puedeDisparar = false;
        botonDisparoPresionado = false;
    }
}
