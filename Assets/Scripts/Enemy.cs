using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour

{

    private Rigidbody2D rigidbody2d;
    private Transform targetTransform;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        targetTransform = BuildingManager.Instance.GetHQBuilding().transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 moveDir = (targetTransform.position - transform.position).normalized; 
        float moveSpeed = 6f;
        rigidbody2d.velocity = moveDir * moveSpeed;
        
    }
}
