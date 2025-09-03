using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AgentScript : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] Transform targetTR;
    [SerializeField] Animator anim;
    [SerializeField] float velocity;
    [SerializeField] bool useClickToMove;
    [SerializeField] Transform[] waypoints;
    [SerializeField] Vector3 currentDestination;
    [SerializeField] int currentWaypointIndex;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
       
    }
    // Start is called before the first frame update
    void Start()
    {
        currentWaypointIndex = 0;
        currentDestination = waypoints[0].position;
    }

    // Update is called once per frame
    void Update()
    {
       
          if(!useClickToMove)
            {
            //agent.destination = targetTR.position;
            agent.destination = currentDestination;
            if(agent.remainingDistance < 1)
            {
                if (currentWaypointIndex < waypoints.Length)
                {


                    currentWaypointIndex++;
                }
                else
                {
                    currentWaypointIndex = 0;
                }
                currentDestination = waypoints[currentWaypointIndex].position;
            }

            }
            velocity = agent.velocity.magnitude;
            anim.SetFloat("Speed", velocity);
        }
    }

