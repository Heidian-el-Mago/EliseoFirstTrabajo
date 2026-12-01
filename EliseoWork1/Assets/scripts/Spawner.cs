using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] GameObject pelotaActual;
    void Start()
    {
        pelotaActual = CrearPelota(Vector3.zero);
    }

    GameObject CrearPelota(Vector3 position)
    {
        return Instantiate(prefab, position, Quaternion.identity);
    }
    void Update()
    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        pelotaActual.SetActive(false);
        if (Physics.Raycast(ray, out hit))
        {
            pelotaActual.transform.position = hit.point + Vector3.up * 0.5f;
            if (Input.GetMouseButtonDown(0))
            {
                CrearPelota(pelotaActual.transform.position);
            }
        }
        pelotaActual.SetActive(true);   

    }
}
