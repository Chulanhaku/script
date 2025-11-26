using UnityEngine;

public class follow : MonoBehaviour
{   
    public Transform jueseposi;
    public float trackspeed=0.125f;
    public Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - jueseposi.position;
    }

    // Update is called once per frame
    void Update()
    {   Vector3 q = (Vector3)jueseposi.position;
        q.z = -10;
        //Debug.Log("juese zai "+jueseposi.position);
        Vector3 posi = q ;//(Vector3)jueseposi.position + offset;
        //Debug.Log("zai "+posi);
        Vector3 slowmove = Vector3.Lerp((Vector2)transform.position,posi,trackspeed);
        transform.position = slowmove;
    }
    void Lateupdate(){

    }
}
