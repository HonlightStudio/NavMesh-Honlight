using UnityEngine;
using UnityEngine.AI;

public class GameController : MonoBehaviour
{
    public Transform Target;
    public NavMeshAgent Agent;
   

    // Update is called once per frame
    void Update()
    {
        Agent.SetDestination(Target.position);
    }
}
