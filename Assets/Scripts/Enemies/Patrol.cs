using UnityEngine;

public class Patrol : MonoBehaviour {

    [SerializeField] private float speed;
    [SerializeField] private float distance;
    private bool movingRight = true;
    [SerializeField] private Transform groundDetection;

    private void Update() {

        transform.Translate(Vector2.right * speed * Time.deltaTime);
        RaycastHit2D groundInfo = Physics2D.Raycast(groundDetection.position, Vector2.down, distance);

        if (groundInfo.collider == false) {
            if (movingRight == true) {
                transform.eulerAngles = new Vector3(0, -180, 0);
                movingRight = false;
            } else {
                transform.eulerAngles = new Vector3(0, 0, 0);
                movingRight = true;
            }
        }
    }
}
