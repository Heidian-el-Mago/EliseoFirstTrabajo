using System.Diagnostics.Tracing;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class SemaforoEnum : MonoBehaviour
{
    public enum EstadoEnumSemaforo
    {
        enRojo,
        enVerde,
        enAmarillo
    }

    [SerializeField] EstadoEnumSemaforo estadoSemaforo = EstadoEnumSemaforo.enRojo;

    public GameObject LuzRoja;
    public GameObject LuzVerde;
    public GameObject LuzAmarilla;
    float temporizador = 0.0f;


    private void Start()
    {
        SetLuces(true, false, false);

    }
    void Update()
    {
        temporizador += Time.deltaTime;
        Debug.Log(temporizador);

        switch (estadoSemaforo)
        {
            case EstadoEnumSemaforo.enRojo:
                EjecutarSemaforoRojo();
                break;
            case EstadoEnumSemaforo.enVerde:
                EjecutarSemaforoVerde();
                break;
            case EstadoEnumSemaforo.enAmarillo:
                EjecutarSemaforoAmarillo();
                break;
        }
    }

    void EjecutarSemaforoRojo()
    {
        if (temporizador > 10.0f)
        {
            estadoSemaforo = EstadoEnumSemaforo.enVerde;
            temporizador = 0;
            SetLuces(false, true, false);
            Debug.Log("switch to verde");
        }
    }
    void EjecutarSemaforoVerde()
    {
        if (temporizador > 15.0f)
        {
            estadoSemaforo = EstadoEnumSemaforo.enAmarillo;
            temporizador = 0;
            SetLuces(false, false, true);
            Debug.Log("switch to amarillo");
        }
    }
    void EjecutarSemaforoAmarillo()
    {
        if (temporizador > 2.0f)
        {
            estadoSemaforo = EstadoEnumSemaforo.enRojo;
            SetLuces(true, false, false);
            temporizador = 0;
            Debug.Log("switch to rojo");
        }
    }

    private void SetLuces(bool roja, bool verde, bool amarilla)
    {
        LuzRoja.SetActive(roja);
        LuzVerde.SetActive(verde);
        LuzAmarilla.SetActive(amarilla);
        
    }
}
