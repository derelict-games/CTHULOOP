using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbScript : RyanBehaviour
{
    void Update()
    {
        if (GetComponent<InteractableItemScript>().isInteracted)
        {
            _weather.ThunderAndLightning();
            _weather.Rain(100, 100);
        }
    }
}