using UnityEngine;
using System;
using Policysystem;
using System.Collections.Generic;
using buildsystem;
namespace Datamanager{

    [System.Serializable]
    public class Gamedata
    {
        public Gamedata(){
            gold =5000.0;
            //builded = new();
            wori = new List<int>();
            wori_x = new List<int>();
            wori_y = new List<int>();
            wori_z = new List<int>();
        }
        public double gold;
        public double goldrate;
        public int medical;
        public int economy;
        public int satisfy;
        public int people;
        public int peoplerate;
        //public Vector3 characterposi;
        public int gametime;
        public List<int> usable;
        public List<int> wori;
        public List<int> wori_x;
        public List<int> wori_y;
        public List<int> wori_z;
        public float characterposi_x;
        public float characterposi_y;
        public float characterposi_z;

    }







    /*
    [Serializable]
    public class SerializableVector3Int
    {
    public int x, y, z;

    public SerializableVector3Int(Vector3Int v)
    {
        x = v.x;
        y = v.y;
        z = v.z;
    }

    public Vector3Int ToVector3Int() => new Vector3Int(x, y, z);
    
    }
    */
}