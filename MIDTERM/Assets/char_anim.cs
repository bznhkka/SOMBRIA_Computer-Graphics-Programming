using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class char_anim : MonoBehaviour

{
    Animator charAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButton("Left: A [Keyboard]"))
        {
            charAnim.SetTrigger("walk");
            Debug.Log("go left");
        }

        if (Input.GetButton("Right: D [Keyboard]"))
        {
            charAnim.SetTrigger("walk");
            Debug.Log("go right");
        }

        if (Input.GetButton("Jump"))
        {
            charAnim.SetTrigger("jump");
            Debug.Log("jumping");
        }
    }

 
      
    
}
