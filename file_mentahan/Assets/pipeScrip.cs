using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeScrip : MonoBehaviour
{
     float nilaiRandom; //nilaidesimal

    void Start()
    {
        nilaiRandom = Random.Range(5.71f, 9.35f);
        transform.position = new Vector2(transform.position.x, nilaiRandom);  
    }

    // Update is called once per frame

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, Vector2.left * 100, Time.deltaTime 
      * 5) ; 
    }
}
