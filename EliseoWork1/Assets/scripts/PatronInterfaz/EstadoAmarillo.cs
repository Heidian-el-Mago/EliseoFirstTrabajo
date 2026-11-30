using UnityEngine;
using static EstadoSemaforo;

public class EstadoAmarillo : IEstadoSemaforo
{
    float tiempo = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        tiempo = tiempo + Time.deltaTime;
        if (tiempo > 2f)
        {
            semaforo.CambiarEstado(new EstadoAmarillo());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, false, true);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        tiempo = 0f;
        semaforo.SetLuces(false, false, false);
    }

}