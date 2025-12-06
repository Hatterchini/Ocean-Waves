using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CharacterFacingscript : MonoBehaviour
{

    void Update()
    {
        transform.rotation = Camera.main.transform.rotation;
    }
}

