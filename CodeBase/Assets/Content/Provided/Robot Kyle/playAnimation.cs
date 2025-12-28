using UnityEngine;
using System.Collections;

public class playAnimation : MonoBehaviour {

	// Use this for initialization
	void Start () {
        Animator animator = gameObject.GetComponent<Animator>();
        
        animator.SetTrigger("walk");
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
