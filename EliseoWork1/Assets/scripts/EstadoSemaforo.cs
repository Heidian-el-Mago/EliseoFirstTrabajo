using UnityEngine;

public class EstadoSemaforo : MonoBehaviour
{
 public interface IEstadoSemaforo
    {
        void Entrar(SemaforoStateMachine semaforo)
        {

        }

        void Ejecutar(SemaforoStateMachine semaforo)
        {

        }

        void Salir(SemaforoStateMachine semaforo)
        {

        }
    }
}
