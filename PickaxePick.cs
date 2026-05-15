using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickaxePick : MonoBehaviour
{
    [SerializeField] GameObject cursor; // Сюда перетащите ваш объект курсора в инспекторе
    private TargetJoint2D joint;
    public Transform cursorPos; // Сюда перетащите ваш объект курсора в инспекторе
    bool Connected = false;
   void Update()
    {
        cursorPos.position = cursor.transform.position;
        if (Connected)
        {
            ConnectItem();
        }
    }
    void OnMouseDown()
    {
        Debug.Log("Mouse Down Detected on PickaxePick!");
        // 1. Создаем компонент Hinge Joint в момент клика
        joint = gameObject.AddComponent<TargetJoint2D>();
        // 2. Привязываем его к Rigidbody курсора
        Connected = true;
        // 3. Настраиваем точку привязки (Anchor)
        // Если оставить по умолчанию, он привяжется к центру объекта.
        // Чтобы привязать именно к месту клика, нужно пересчитать Anchor.
       // joint.autoConfigureTarget = true;
    }

    void OnMouseUp()
    {
        // 4. Удаляем сустав, когда отпускаем кнопку
        if (joint != null)
        {
            Destroy(joint);
            joint = null;
        }
        Connected = false;
    }
    void ConnectItem()
    {
        joint.target = cursorPos.position;
    }
}
