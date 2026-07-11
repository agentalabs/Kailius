using UnityEngine;

public class MageWeapon : MonoBehaviour {

    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private GameObject sonido;

    void ShootBall() {
        // Dispara la bola de magia
        Instantiate(ballPrefab, boss.transform.position, boss.transform.rotation);

        //Sonido
        Instantiate(sonido);
    }
}
