using UnityEngine;

public class PlayerCombat : MonoBehaviour {

    [SerializeField] private Animator animator;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private GameObject sonido;

    [SerializeField] private float attactRate = 0.6f;
    [SerializeField] private float attackRange = 1f;
    private float nextAttactTime = 0.5f;

    // Update is called once per frame
    void Update() {

        // Hace que no se pueda spamear 
        if(Time.time >= nextAttactTime) {
            if (Input.GetKeyDown(KeyCode.F)) {
                Attack();
                nextAttactTime = Time.time + attactRate / attackRange;
            }
        }
        
    }

    void Attack() {
        // Play una animacion
        animator.SetTrigger("attack");

        // Sonido
        Instantiate(sonido);

        // Detectar enemigos
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        
        // Resta el daño
        foreach(Collider2D enemy in hitEnemies) {
            enemy.GetComponent<Enemy>().TakeDamage(Stats.Instance.getAttackDamage());

            if(GetComponent<Stats>().getPower() != 4)
                GetComponent<Stats>().takePower(1);

            break;
        }
    }

    private void OnDrawGizmosSelected() {

        if (attackPoint == null)
            return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    public void AttackButton() {
        // Hace que no se pueda spamear 
        if (Time.time >= nextAttactTime) {
            Attack();
            nextAttactTime = Time.time + attactRate / attackRange;
        }
    }
}
