using UnityEngine;
using static EstadoSemaforo;

public class SemaforoStateMachine : MonoBehaviour
{

    [SerializeField] public GameObject luzRoja, luzAmarilla, luzVerde;

    IEstadoSemaforo estadoActualSemaforo;

    void Start()
    {
        CambiarEstado(new EstadoRojo());
    }


    void Update()
    {
        if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Ejecutar(this);
        }
    }
    public void CambiarEstado(IEstadoSemaforo nuevoEstado)
    {
        if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Salir(this);

            estadoActualSemaforo = nuevoEstado;
            estadoActualSemaforo.Entrar(this);
        }
    }

    public void SetLuces(bool roja, bool verde, bool amarilla)
    {
        luzRoja.SetActive(roja);
        luzAmarilla.SetActive(amarilla);
        luzVerde.SetActive(verde);
    }
}