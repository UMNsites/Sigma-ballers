using UnityEngine;

public class SigmaBallersLite : MonoBehaviour
{
    public Rigidbody2D ball; // Drag your Ball here in the Inspector
    public float shotPower = 15f;
    
    private bool hasBall = false;
    private Vector2 dragStart;

    void Update()
    {
        // 1. Move UMN player towards the mouse/finger
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = Vector2.Lerp(transform.position, mouse, Time.deltaTime * 8f);

        // 2. Stick the ball to the player if we have it
        if (hasBall) 
            ball.position = transform.position + transform.right * 0.7f;

        // 3. Handle Drag-to-Shoot (Sling-shot mechanic)
        if (Input.GetMouseButtonDown(0)) 
            dragStart = mouse;

        if (Input.GetMouseButtonUp(0) && hasBall)
        {
            Vector2 shotDir = (dragStart - mouse).normalized; // Pull back to shoot forward
            ball.velocity = shotDir * shotPower;
            hasBall = false;
            Debug.Log("UMN Sigma Shot!");
        }
    }

    // Pick up the ball when UMN touches it
    void OnCollisionEnter2D() 
    {
        if (!hasBall) hasBall = true;
    }
}
