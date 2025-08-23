using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Vector3 dir;
    private Rigidbody rigid;
    [SerializeField] float jumpForce, moveForce, rotationSpeed;
    public bool isGround = false;

    

    private void Start()
    {

        rigid = gameObject.GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Direction();
        Rotation();
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            Movement();
        }

    }
    private Vector3 Direction()
    {
        if (Input.GetKeyDown(KeyCode.W)) dir = Vector3.forward;
        else if (Input.GetKeyDown(KeyCode.S)) dir = Vector3.back;
        else if (Input.GetKeyDown(KeyCode.A)) dir = Vector3.left;
        else if (Input.GetKeyDown(KeyCode.D)) dir = Vector3.right;
        return dir;
    }
    private void Movement()
    {
        Vector3 force = (dir * moveForce + Vector3.up * jumpForce);
        rigid.AddForce(force, ForceMode.Impulse);
    }
    private void Rotation()
    {
        Quaternion targetRotation = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isGround = true;
            rigid.linearVelocity = Vector3.zero;
        }


    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
            isGround = false;

    }
}

