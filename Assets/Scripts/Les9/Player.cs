using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O)) {
            SceneManager.LoadScene(0);
        }
    }
}
