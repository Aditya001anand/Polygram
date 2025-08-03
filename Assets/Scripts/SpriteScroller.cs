using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteScroller : MonoBehaviour
{
    [SerializeField] Vector2 moveSpeed; // control X and Y movespeed in Unity Inspector
 
    void Start()
    {
        Renderer renderer = GetComponent<SpriteRenderer>();
        MaterialPropertyBlock propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock);
 
        propBlock.SetFloat("_XSpeed", moveSpeed.x);
        propBlock.SetFloat("_YSpeed", moveSpeed.y);
 
        renderer.SetPropertyBlock(propBlock);
    }
}
