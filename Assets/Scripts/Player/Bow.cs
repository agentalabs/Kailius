using UnityEngine;

public class Bow : MonoBehaviour {

    [SerializeField] private Transform bow;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private GameObject sonido;

    // Update is called once per frame
    void Update() {

        if (Input.GetKeyDown(KeyCode.C) && GetComponentInParent<Stats>().Power == 4) {
            GetComponentInParent<Stats>().Power = 0;
            Shoot();
        }
        
    }

    void Shoot() {
        // Animacion de disparar la fecha
        animator.SetTrigger("attackBow");
    }

    void ShootArrow() {
        // Dispara la flecha 
        Instantiate(arrowPrefab, bow.position, bow.rotation);

        //Sonido
        Instantiate(sonido);
    }

    public void AttackButton() {
        if (GetComponentInParent<Stats>().Power == 4) {
            GetComponentInParent<Stats>().Power = 0;
            Shoot();
        }
    }
}
