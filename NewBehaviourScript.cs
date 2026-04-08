using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 10f;   
    public bool isPlayer1;

    void Update()
    {
        float movement = 0f;

        // Nếu là Player 1 (Thanh bên trái)
        if (isPlayer1)
        {
            if (Input.GetKey(KeyCode.W)) movement = 1f;       // Bấm W thì đi lên
            if (Input.GetKey(KeyCode.S)) movement = -1f;      // Bấm S thì đi xuống
        }
        // Nếu là Player 2 (Thanh bên phải)
        else
        {
            if (Input.GetKey(KeyCode.UpArrow)) movement = 1f;   // Bấm Mũi tên LÊN thì đi lên
            if (Input.GetKey(KeyCode.DownArrow)) movement = -1f;// Bấm Mũi tên XUỐNG thì đi xuống
        }

        // Áp dụng di chuyển
        transform.Translate(Vector2.up * movement * speed * Time.deltaTime);
    }
}
