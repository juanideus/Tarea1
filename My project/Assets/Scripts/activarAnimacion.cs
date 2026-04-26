using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activarAnimacion : MonoBehaviour
{
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        //obtenemos el compontente animator del objeto
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //si se preciona la tecla f se activa la animacion
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("walk");
        }
    }
}
