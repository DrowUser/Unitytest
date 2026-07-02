using UnityEngine;

public class test : MonoBehaviour
{
    // Primitive data types :)
    private int var_int = 5;
    private float _varFloat = 1.0f;
    private string _varString = "Hello or wahtever";
    private bool _varBool = false;

    // Complex data types X(
    private Collider _playerCollider;
    public Rigidbody rb;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hola");
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector3(_varFloat,0f,0f);
    }

}
