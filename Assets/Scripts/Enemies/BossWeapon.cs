using UnityEngine;

public class BossWeapon : MonoBehaviour {
	[SerializeField] private int attackDamage = 100;

	[SerializeField] private Vector3 attackOffset;
	[SerializeField] private float attackRange = 1f;
	[SerializeField] private LayerMask attackMask;

	public void Attack() {
		Vector3 pos = transform.position;
		pos += transform.right * attackOffset.x;
		pos += transform.up * attackOffset.y;

		Collider2D colInfo = Physics2D.OverlapCircle(pos, attackRange, attackMask);
		if (colInfo != null) {
			colInfo.gameObject.GetComponentInParent<Stats>().takeDamage(attackDamage);
		} else {

		}
	}

	void OnDrawGizmosSelected() {
		Vector3 pos = transform.position;
		pos += transform.right * attackOffset.x;
		pos += transform.up * attackOffset.y;

		Gizmos.DrawWireSphere(pos, attackRange);
	}
}