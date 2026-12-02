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
        GameObject pelotaTemp = Instantiate(prefab, position, Quaternion.identity);
        LeanTween.scale(pelotaTemp, Vector3.zero, 0f);
        LeanTween.scale(pelotaTemp, Vector3.one, 0.25f).setEaseInElastic();

        return pelotaTemp;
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
