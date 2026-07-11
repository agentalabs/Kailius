using UnityEngine;

public class TimeItems : MonoBehaviour {

    [SerializeField] private float time;

    void Start() {
      Destroy(gameObject, time);  
    }

}
