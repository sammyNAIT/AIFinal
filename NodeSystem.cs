using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class NodeSystem : MonoBehaviour
{
    [SerializeField]
    private GameObject nodePrefab;

    [SerializeField]
    private List<Node> nodesInSystem;

    void Awake()
    {
        BuildNodeNetwork();
    }

    private void BuildNodeNetwork()
    {
        // Creates a grid
        Debug.Log("Building node network...");
        for (int x = -8; x <= 8; x++)
        {
            for (int y = -4; y <= 4; y++)
            {
                GameObject newNode = Instantiate(nodePrefab, new Vector2(x, y), Quaternion.identity);
                newNode.transform.parent = transform;
                nodesInSystem.Add(newNode.GetComponent<Node>());

            }
        }

        Debug.Log("Node network built!");
    }

    public List<Node> GetAllNodes()
    {
        return nodesInSystem;
    }

    public Node GetRandomNode()
    {
        int randomNodeIndex = Random.Range(0, nodesInSystem.Count);
        Node node = nodesInSystem[randomNodeIndex];
        return node;
    }

    public void ResetAllNodes()
    {
        foreach (Node node in nodesInSystem)
        {
            node.ResetSearch();
        }
    }
}
