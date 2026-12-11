using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class SpellManager : MonoBehaviour
{
    public List<GameObject> spells = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        foreach (GameObject spell in spells)
        {
            spell.GetComponent<SpellListener>().Fire();
        }
    }
}
