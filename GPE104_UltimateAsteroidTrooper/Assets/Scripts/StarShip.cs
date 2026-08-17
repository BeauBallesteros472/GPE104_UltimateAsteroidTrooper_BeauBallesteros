using UnityEngine;

public class StarShip : Pawn
{
    private Transform tf;
    private Shooter shooter;

    private void Awake()
    {

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tf = transform;

        shooter = GetComponent<Shooter>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void MoveUp()
    {
        tf.position = tf.position + (tf.up * moveSpeed * Time.deltaTime);
    }
    public override void MoveDown()
    {
        tf.position = tf.position + (-tf.up * moveSpeed * Time.deltaTime);
    }
    public override void RotateClockwise()
    {
        tf.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime, 0f);
    }
    public override void RotateCounterclockwise()
    {
        tf.Rotate(0f, 0f, rotateSpeed * Time.deltaTime, 0f);
    }

    public override void Shoot()
    {
        Debug.Log("Shooting");
        if (shooter != null)
        {
            shooter.Shoot();
        }
    }
}