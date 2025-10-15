using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;

public class Mortal : MonoBehaviour
{
    public int health = 100;
    [NonSerialized] public NavMeshAgent agent;
    Rigidbody rb;
    

    public void ReduceHealth(int damage, GameObject attacker = null) {
        health -= damage;
        DoKnockback(attacker);
        if (health <= 0) {
            Die();
        }
           
    }

    public void DoKnockback(GameObject attacker = null) {
        if (GetComponent<Rigidbody>() == null) {
            return;
        } else {
            rb = GetComponent<Rigidbody>();
        }
        
        if (GetComponent<NavMeshAgent>() != null) {
            agent = GetComponent<NavMeshAgent>();
            Transform before = transform;
            agent.enabled = false;
            transform.position = before.position;
        }

        rb.isKinematic = false;
        rb.velocity = new Vector3(0, 2, 0);
        if (attacker != null) {
            rb.velocity += (transform.position - attacker.transform.position).normalized * 2;
        }
        
    }

    void OnCollisionEnter(Collision collision) {
        if (GetComponent<NavMeshAgent>() != null) {
            agent = GetComponent<NavMeshAgent>();
            rb = GetComponent<Rigidbody>();
            StartCoroutine(StandUp());
        } 
    }

        
    IEnumerator StandUp() {
        yield return new WaitForSeconds(0.1f);
        rb.velocity = Vector3.zero;
        rb.isKinematic = true;
        agent.enabled = true;
        yield return new WaitForFixedUpdate();
        agent.velocity = Vector3.zero;
        //!Physics.Raycast(transform.position, Vector3.down, 0.2f)
    }

    public void Die() {
        Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        if (GetComponent<NavMeshAgent>() != null) {
            agent = GetComponent<NavMeshAgent>();
        }
        else if (GetComponent<Rigidbody>() != null) {
            rb = GetComponent<Rigidbody>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
