using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float startSpeed = 8f;
    public Rigidbody2D rb;

    void Start()
    {
        // Khi game bắt đầu, đẩy bóng đi theo hướng chéo ngẫu nhiên
        Launch();
    }

    void Launch()
    {
        float x = Random.Range(0, 2) == 0 ? -1 : 1; // Random trái hoặc phải
        float y = Random.Range(0, 2) == 0 ? -1 : 1; // Random lên hoặc xuống

        rb.velocity = new Vector2(startSpeed * x, startSpeed * y);
    }
}