using UnityEngine;

public class PlayerController : Controller
{


    public KeyCode teleportKey;

    public KeyCode quitKey;

    public KeyCode upLocal;
    public KeyCode downLocal;
    public KeyCode leftLocal;
    public KeyCode rightLocal;
    public KeyCode fireKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {

    }

    // Update is called once per frame
    public override void Update()
    {
        MakeDecisions();
    }
    public void MakeDecisions()
    {

        if (Input.GetKey(upLocal))
        {
            if (pawn != null)
            {
                // pawn moves up
                pawn.MoveUp();
            }
        }

        if (Input.GetKey(downLocal))
        {
            if (pawn != null)
            {
                // pawn moves down
                pawn.MoveDown();
            }
        }
        if (Input.GetKey(leftLocal))
        {
            if (pawn != null)
            {
                // rotate counter clockwise
                pawn.RotateCounterclockwise();
            }

        }

        if (Input.GetKey(rightLocal))
        {
            if (pawn != null)
            {
                pawn.RotateClockwise();
                // rotate clockwise
            }

        }

        if (Input.GetKeyDown(fireKey))
        {
            if (pawn != null)
            {
                pawn.Shoot();
                //pawn shoot bullet
            }
        }
    }
}