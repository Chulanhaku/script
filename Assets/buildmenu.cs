using UnityEngine;

public class buildmenu : MonoBehaviour
{
    public GameObject menuPrefab;
    private RaycastHit hitinfo;
    public Collider area;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake(){
        menuPrefab.SetActive(false);
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouseposi = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseposi.z = 0;
        if(Input.GetMouseButtonDown(1)){
            Debug.Log("1");
            Debug.Log(Input.mousePosition);
                //Debug.Log("2");
            Debug.Log(area.bounds);
            
            Debug.Log(mouseposi);

            if(area.bounds.Contains(mouseposi)){
                Debug.Log("2");
                menuPrefab.transform.position=Input.mousePosition;
                menuPrefab.SetActive(true);
                Debug.Log("this is" + menuPrefab.activeSelf);

                }
            
        if(menuPrefab.activeSelf == true && !area.bounds.Contains(mouseposi)){
            menuPrefab.SetActive(false);
            Debug.Log("became false");
        }
        }
        if(Input.GetMouseButtonDown(0)){
        if(menuPrefab.activeSelf == true && !area.bounds.Contains(mouseposi)){
            menuPrefab.SetActive(false);
            Debug.Log("became false");
        }
        }
        
    }
}
