using UnityEngine;

public class Shooter : MonoBehaviour
{
    [Header("Ustawienia pocisku")]
    public Rigidbody bullet;         
    public float power = 1500f;      

    [Header("Ruch gracza")]
    public float moveSpeed = 5f;     
    public float mouseSensitivity = 100f; 

    private float rotationX = 0f;    
    private float rotationY = 0f;    
    void Start()
    {
       
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
       
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f); 

        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);

     
        float h = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float v = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        Vector3 move = transform.right * h + transform.forward * v;
        transform.position += move;

  
        if (Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.LeftControl))
        {
            Shoot();
        }


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void Shoot()
    {
        if (bullet != null)
        {
            Rigidbody instance = Instantiate(bullet, transform.position, transform.rotation);
            instance.AddForce(transform.forward * power);
        }
    }
}
