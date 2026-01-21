using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGroup : MonoBehaviour
{
    [SerializeField] private float delay;
    [SerializeField] private float timer;

    [SerializeField] private float animationSpeed;
    [SerializeField] private Animation enemyAnim2;

    private Animator groupAnim;
    private SphereCollider col;

    void Start()
    {
        col = GetComponent<SphereCollider>();
        groupAnim = GetComponentInChildren<Animator>();
        groupAnim.SetFloat("AnimSpeed", animationSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            transform.parent = other.transform.parent;
        }
        if (transform.parent != null)
        {
            if (transform.parent.tag == "VirtualCamera")
            {
                StartCoroutine(QuitParentAndDestroy());
                col.radius = 100;
            }
        }
    }

    private IEnumerator QuitParentAndDestroy()
    {
        yield return new WaitForSeconds(9f);
        transform.parent = null;

        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
