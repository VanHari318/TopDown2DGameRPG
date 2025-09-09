using UnityEngine;

public class Sword : MonoBehaviour
{
    private Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void dirSword(int dirFace)
    {
        animator.SetInteger("Index", dirFace);
        //switch (dirFace)
        //{
        //    case 0: animator.SetInteger("DirIndex", 0); break;
        //    case 1: animator.SetInteger("DirIndex", 1); break;
        //    case 2: animator.SetInteger("DirIndex", 2); break;
        //    case 3: animator.SetInteger("DirIndex", 3); break;
        //    case 4: animator.SetInteger("DirIndex", 4); break;
        //    case 5: animator.SetInteger("DirIndex", 5); break;
        //    case 6: animator.SetInteger("DirIndex", 6); break;
        //    default: animator.SetInteger("DirIndex", 7); break;
        //}
    }
}
