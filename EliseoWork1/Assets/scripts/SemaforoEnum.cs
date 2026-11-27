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

    float temporizador = 0.0f;


    private void Start()
    {

    }
    void Update()
    {
        temporizador += Time.deltaTime;
        switch(estadoSemaforo)
        {
            case EstadoEnumSemaforo.enRojo:
                EjecutarSemaforoRojo();
                break;
        }
    }

    void EjecutarSemaforoRojo()
    {
        if (temporizador > 10.0f)
        {
            estadoSemaforo = EstadoEnumSemaforo.enVerde;
        }
    }
}
