using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GenericShip : MonoBehaviour
{
    [SerializeField]
    private List<Node> flightPath = new List<Node>();
    [SerializeField]
    private Node desiredNode;

    [SerializeField]
    private NodeSystem nodeSystem;
    [SerializeField]
    private Pathfinder pathfinder;

    // Not sure if these are needed
    [SerializeField]
    private Node endNode;
    [SerializeField]
    private Node startNode;

    [SerializeField]
    private float speed = 1.5f;

    [SerializeField]
    private float arrvialTolerance = 0.1f;

    private new Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float step = speed * Time.fixedDeltaTime;

        if (flightPath.Count == 0)
        {
            GetNewStartNode();
            endNode = startNode;
            //transform.position = startNode.Position;
            SetNewFlightPath();
        }

        if (desiredNode != null)
        {
            // Checks if the ship is within arrivalTolerance distance of the desiredNode, if so, calls the move up list function
            if (Vector2.Distance(transform.position, desiredNode.Position) <= arrvialTolerance)
            {
                // Checks if we are at the end of the flightpath, if yes, get a new list
                if (desiredNode == endNode)
                {
                    desiredNode = null;
                }
                else // if no, remove the first item from the flight path and make the new first item the desired node
                {
                    MoveUpList();
                }
            }

            // Checks if the distance from the ship to the desiredNode is less than arrivalTolerance, only moves if not reached
            if (Vector2.Distance(transform.position, desiredNode.Position) > arrvialTolerance)
            {
                Vector2 newPos = Vector2.MoveTowards(transform.position, desiredNode.Position, step);

                rigidbody.MovePosition(newPos);
            }
        }
        else
        {
            //SetNewFlightPath();
        }
    }

    // Node methods
    private void GetNewStartNode()
    {
        startNode = nodeSystem.GetRandomNode();
    }
    private void GetNewEndNode()
    {
        endNode = nodeSystem.GetRandomNode();
    }

    // Flight Path Methods
    private void SetNewFlightPath()
    {
        startNode = endNode;
        GetNewEndNode();
        flightPath = pathfinder.FindPath(startNode, endNode);
        desiredNode = startNode;
    }

    private void MoveUpList()
    {
        if (flightPath.Count > 0)
        {
            flightPath.Remove(flightPath[0]);

            if(flightPath.Count != 0)
            {
                desiredNode = flightPath[0];
            }
            else
            {
                SetNewFlightPath();
            }
        }
    }
}
