using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    [SerializeField]
    private NodeSystem nodeSystem;

    public List<Node> FindPath(Node startNode, Node endNode)
    {
        Debug.Log("Finding path...");
        List<Node> OpenNodes = new List<Node>();
        List<Node> ClosedNodes = new List<Node>();

        Node currentNode;
        List<Node> currentNeighbours = new List<Node>();

        nodeSystem.ResetAllNodes();

        startNode.gCost = 0;

        startNode.hCost = CalculateDistance(startNode, endNode);

        startNode.CaulcuateFCost();

        OpenNodes.Add(startNode);
        startNode.isOpen = true;
        startNode.isClosed = false;

        currentNode = startNode;

        while(OpenNodes.Count > 0)
        {
            Debug.Log("open nodes not zero");
            currentNode = GetLowestCostNode(OpenNodes);

            if(currentNode == endNode)
            {
                Debug.Log("reached end node");
                return BuildPath(endNode);
            }

            currentNeighbours = currentNode.GetNeighbours();
            Debug.Log(currentNeighbours.Count);

            OpenNodes.Remove(currentNode);
            ClosedNodes.Add(currentNode);
            currentNode.isOpen = false;
            currentNode.isClosed = true;

            foreach (Node neighbour in currentNeighbours)
            {
                if (!neighbour.isClosed)
                {
                    Debug.Log("assessing neighbour");
                    neighbour.isOpen = true;
                    neighbour.isClosed = false;

                    neighbour.gCost = currentNode.gCost + 1;
                    neighbour.hCost = CalculateDistance(neighbour, endNode);
                    neighbour.CaulcuateFCost();

                    neighbour.parent = currentNode;

                    OpenNodes.Add(neighbour);
                }
            }
        }

        Debug.Log("No path found :(");
        return new List<Node>();
    }

    private Node GetLowestCostNode(List<Node> openNodes)
    {
        Node lowestCostNode = null;

        foreach (Node node in openNodes)
        {
            if (lowestCostNode == null)
            {
                lowestCostNode = node;
            }
            else if (node.fCost < lowestCostNode.fCost)
            {
                lowestCostNode = node;
            }
        }

        return lowestCostNode;
    }

    private int CalculateDistance(Node firstNode, Node secondNode)
    {
        float x = (secondNode.Position.x - firstNode.Position.x);
        float y = (secondNode.Position.y - firstNode.Position.y);
        int d = (int)x + (int)y;
        return d;
    }

    private List<Node> BuildPath(Node goalNode)
    {
        Node parentNode = goalNode.parent;
        List<Node> path = new List<Node>();

        while(parentNode != null)
        {
            path.Insert(0, parentNode);
            parentNode = parentNode.parent;
        }

        return path;
    }
}
