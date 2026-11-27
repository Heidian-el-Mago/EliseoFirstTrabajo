using UnityEngine;
using UnityEngine.Rendering;

public class Semaforo : MonoBehaviour
{
    float tiempo = 0f;
    [SerializeField] GameObject LuzRoja;
    [SerializeField] GameObject LuzAmarilla;
    [SerializeField] GameObject LuzVerde;

    void  Start()
    {
        EncenderLuces(true, false, false);

    }

    void EncenderLuces(bool RojoEstado, bool VerdeEstado, bool AmarilloEstado)
    {
        LuzRoja.SetActive(RojoEstado);
        LuzVerde.SetActive(VerdeEstado);
        LuzAmarilla.SetActive(AmarilloEstado);

    }

    void Update()
    {
        tiempo = tiempo + Time.deltaTime;
        Debug.Log(tiempo);

        if (tiempo > 10f && LuzRoja.activeSelf == true)
        {
            EncenderLuces(false, true, false);
            tiempo = 0f;
        }
        if (tiempo > 15f && LuzVerde.activeSelf == true)
        {
            EncenderLuces(false, false, true);
            tiempo = 0f;

        }
        if (tiempo > 2f && LuzAmarilla.activeSelf == true)
        {
            EncenderLuces (true, false, false);
            tiempo = 0f;
        }
    }
}
