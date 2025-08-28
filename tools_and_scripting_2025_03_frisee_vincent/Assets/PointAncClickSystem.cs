using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Build.Pipeline;
using UnityEngine;
using UnityEngine.AI;

public class PointAncClickSystem : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent1;
    [SerializeField] private NavMeshAgent _agent2;
    [SerializeField] private NavMeshObstacle _obstacle;

    private NavMeshAgent _currentAgent;
    private Vector3 _currentAgentStartingPosition;

    private Vector3 _agentPosition1;
    private Vector3 _agentPosition2;

    private bool _attracted;
    void Start()
    {
        _agentPosition1 = _agent1.transform.position;
        _agentPosition2 = _agent2.transform.position;

        Debug.Log("Agents starting positions");
    }

    
    void Update()
    {
        //Debug.Log("Update");

        int tempRandom = Random.Range(1, 3);

        if (_currentAgent != null)
        {
            if (Vector3.Distance(_obstacle.transform.position, _currentAgent.transform.position) < 2f)
            {
                Debug.Log("Proche du monolithe");
                _attracted = true;
                StopAllCoroutines();
                ChangeAgentColor(_currentAgent, "rouge");

                Debug.Log("Lauching coroutine 2");

                StartCoroutine(MoveTo(_currentAgent, _currentAgentStartingPosition));
            }
        }
        if (Input.GetMouseButtonDown(0) && !_attracted)
        {
            Debug.Log("Click ok");

            Debug.Log(tempRandom.ToString());

            if (tempRandom == 1)
            {
                _currentAgent = _agent1;
                _currentAgentStartingPosition = _agentPosition1;
            }

            else
            {
                _currentAgent = _agent2;
                _currentAgentStartingPosition = _agentPosition2;
            }

            Debug.Log(_currentAgent);

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Debug.Log("Ray");

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                ChangeAgentColor(_currentAgent, "vert");

                Debug.Log("Raycast ok, lauchin coroutine 1");

                StartCoroutine(MoveTo(_currentAgent, hit));
            }
        }
    }

    private IEnumerator MoveTo(NavMeshAgent agent, Vector3 position)
    {
        Debug.Log("Coroutine 2");

        agent.SetDestination(position);

        while (agent.pathPending)
        {
            yield return null;
        }

        while (agent.remainingDistance > 1)
        {
            yield return null;
        }

        ChangeAgentColor(agent, "Blanc");

        _attracted = false;

        Debug.Log("Coroutine 2 ok");

    }

    private IEnumerator MoveTo(NavMeshAgent agent, RaycastHit hit)
    {
        Debug.Log("Coroutine 1");
        agent.SetDestination(hit.point);

        while (agent.pathPending)
        {
            yield return null;
        }

        while (agent.remainingDistance > 1)
        {
            yield return null;
        }

        ChangeAgentColor(agent, "Blanc");

        Debug.Log("Coroutine 1 working");

    }

    private void ChangeAgentColor(NavMeshAgent agent, string color)
    {
        Debug.Log("Changing color");
        if (agent == null)
        {
            Debug.Log("The agent passed to the function ChangeAgentColor was null");
        } else
        {
            switch (color.ToUpper())
            {
                case "VERT":
                    agent.GetComponent<Renderer>().material.color = Color.green;
                    break;

                case "ROUGE":
                    agent.GetComponent<Renderer>().material.color = Color.red;
                    break;

                case "BLANC":
                    agent.GetComponent<Renderer>().material.color = Color.white;
                    break;
            }
        }
        Debug.Log("Color changer worked");

    }
}
