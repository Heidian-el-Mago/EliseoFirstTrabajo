using UnityEngine;
using static EstadoSemaforo;

public class EstadoVerde : IEstadoSemaforo
{
    float tiempo = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        tiempo = tiempo + Time.deltaTime;
        if (tiempo > 15f)
        {
            // falta cambiar estado al rojo otra vez pero no se como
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