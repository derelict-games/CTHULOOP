using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndLoadScript : RyanBehaviour
{
    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _menu.DeactivateNonMainMenus();
    }
}
