using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundries : MonoBehaviour
{
    Vector2 ScreenPos;

    float Width;


    // Start is called before the first frame update
    void Start()
    {
        ScreenPos = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        Width = transform.GetComponent<SpriteRenderer>().bounds.extents.x;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        Vector2 ObjPos = transform.position;
        ObjPos.x = Mathf.Clamp(ObjPos.x, ScreenPos.x * -1 + Width, ScreenPos.x - Width);
        transform.position = ObjPos;
    }
}
