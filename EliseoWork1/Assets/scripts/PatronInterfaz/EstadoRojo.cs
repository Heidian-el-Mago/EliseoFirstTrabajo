using UnityEngine;
using static EstadoSemaforo;

public class EstadoRojo : IEstadoSemaforo
{
    float tiempo = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        tiempo = tiempo + Time.deltaTime;
        if (tiempo > 10f)
        {
            semaforo.CambiarEstado(new EstadoVerde());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, true, false);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        tiempo = 0f;
        semaforo.SetLuces(false, false, false);
    }
}
