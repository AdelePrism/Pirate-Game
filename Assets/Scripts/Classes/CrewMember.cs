using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public class CrewMember : Mortal {
    //private string Name;
    
    private int hunger;
    private int morale;

    public float range = 2;

    private Talents talent; 

    
    CrewMember() {
        
    }

    public enum State {
        Friendly,
        Neutral,
        Hostile
    }

    private bool selected;

    public Transform moveTarget;
    public Mortal attackTarget;
    private Transform prevTarget;
    //NavMeshAgent agent;

    public void Setup(string givenName) {
        //Name = givenName;
        talent = new Talents();
    }

    public void Eat(int foodPoints) {
        hunger += foodPoints;
        if (hunger > 100) {
            hunger = 100;
        }
    }

    public void RestoreMorale() {
        morale = 100;
    }

    public void Attack(Mortal target) {
        target.ReduceHealth(5, gameObject);
        //target.GetComponent<NavMeshAgent>().velocity += (target.transform.position - transform.position).normalized;
    }
    
    public void Select() {

    }

    public void Start() {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Update() {
        if (attackTarget != null) {
            moveTarget = attackTarget.transform;
        } else {
            attackTarget = null;
        }

        if (moveTarget != null && agent.enabled == true) {
            agent.destination = moveTarget.position;
            //Debug.Log("again");
        }

        if (Vector3.Distance(transform.position, attackTarget.transform.position) < range) {
            Attack(attackTarget);
        }
        prevTarget = moveTarget;
    }
}

struct Talents {
    public float brawler;
    public float marksmanship;
    public float fishing;
    public float cooking;
    public float cleaning;
    public float sailing;
    public float performance;
}
