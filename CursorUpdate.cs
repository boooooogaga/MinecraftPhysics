using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorUpdate : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
     void Update()
    {

            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10f; // Устанавливаем фиксированную глубину для 2D
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = worldPosition;
    }
}
