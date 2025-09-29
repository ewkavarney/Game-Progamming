using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalKeeper : MonoBehaviour
{
    Animator keeper;
    public int[] pos;
    public int movement;
    public int index;

    private bool hasDived = false;

    void Start()
    {
        keeper = GetComponent<Animator>();
        ResetPos();
    }

    void FixedUpdate()
    {
        if (hasDived)
        {
            if (movement == 1) // index 1 saves right
            {
                saveRight();
            }
            else if (movement == 2) //index 2 saves left
            {
                saveLeft();
            }
        }
    }

    public void GoalMovement()
    {
        index = Random.Range(0, pos.Length);
        movement = pos[index]; // dive based on index
        hasDived = true;
    }

    
    // Reference blend tree in animator to dive right or left depending on index
    public void saveRight()
    {
        keeper.SetFloat("Blend", 0.5f);
    }

    public void saveLeft()
    {
        keeper.SetFloat("Blend", 1f);
    }

    public void ResetPos()
    {
        keeper.SetFloat("Blend", 0f);
        movement = 0;
        hasDived = false;
    }
}