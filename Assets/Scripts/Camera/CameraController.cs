using UnityEngine;

public class CameraController : MonoBehaviour {
    [SerializeField] private GameObject objetivo;
    [SerializeField] private float Velocidad = 2f;
    [SerializeField] private float ZOriginal = 0;
    [SerializeField] private float smoothRate = 0.3f;
    private Vector3 velocidadCamara;


    // Start is called before the first frame update
    void Start() {
        ZOriginal = transform.position.z;
        velocidadCamara = new Vector3(Velocidad, Velocidad, 0);

    }

    // Update is called once per frame
    void Update() {
        if (objetivo == null) {
            return;
        }

        Vector3 tmp = Vector3.SmoothDamp(transform.position, objetivo.transform.position, ref velocidadCamara, this.smoothRate);
        tmp.z = ZOriginal;
        this.transform.position = tmp;

    }
}
