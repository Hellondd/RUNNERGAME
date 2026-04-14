using System.Collections.Generic;
using UnityEngine;

public class FloorSpawner2D : MonoBehaviour
{
    public GameObject[] floorPrefabs; 
    public float floorHeight = 10f;  // Высота твоего спрайта
    public int visibleSections = 3;   
    
    private List<GameObject> activeFloors = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < visibleSections; i++)
        {
            GameObject floor = Instantiate(floorPrefabs[Random.Range(0, floorPrefabs.Length)]);
            // Располагаем секции вниз: 0, -10, -20... (так как они поедут вверх)
            floor.transform.position = new Vector3(0, -i * floorHeight, 0);
            activeFloors.Add(floor);
        }
    }

    void Update()
    {
        // Самая верхняя секция теперь первая в списке для проверки выхода за экран
        GameObject topFloor = activeFloors[0];

        // Двигаем все секции ВВЕРХ
        foreach (GameObject floor in activeFloors)
        {
            floor.transform.Translate(Vector3.up * GameManager.GlobalSpeed * Time.deltaTime);
        }

        // Если верхняя секция ушла выше экрана (например, на свою высоту)
        if (topFloor.transform.position.y >= floorHeight)
        {
            RelocateFloor(topFloor);
        }
    }

    void RelocateFloor(GameObject floor)
    {
        activeFloors.RemoveAt(0);
        
        // Находим текущую самую нижнюю секцию
        GameObject bottomFloor = activeFloors[activeFloors.Count - 1];
        
        // Ставим перемещенную секцию ровно ПОД нижнюю
        floor.transform.position = new Vector3(0, bottomFloor.transform.position.y - floorHeight, 0);
        
        activeFloors.Add(floor);
    }
}