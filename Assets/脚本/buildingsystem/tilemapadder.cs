using UnityEngine;
using UnityEngine.Tilemaps;
namespace buildsystem{
[RequireComponent(typeof(Tilemap))]
public class tilemapadder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected Tilemap addtilemap{get;private set;}
    protected void Awake(){
        addtilemap = GetComponent<Tilemap>();
    }

}
}