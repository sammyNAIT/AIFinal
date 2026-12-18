using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Codice.Client.Common.GameUI;

public class Node : MonoBehaviour
{
    // Debug/visualizer fields
    private SpriteRenderer sprite;

    // Position property
    public Vector2 Position
    {
        get { return transform.position; }
    }

    // A* fields
    public int gCost;
    public int hCost;
    public int fCost;

    public bool isOpen;
    public bool isClosed;

    public Node parent;

    // Neighbour fields
    [Header("Neighbour functionality")]
    [SerializeField]
    private List<Node> neighbours = new List<Node>();
    [SerializeField]
    private float findRadius;
    [SerializeField]
    private LayerMask nodeLayerMask;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        FindNeighbours(findRadius);    
    }

    //private void Update()
    //{
    //    if (isOpen) { sprite.color = Color.green; }
    //    if (!isOpen) { sprite.color = Color.red; }
    //}

    // A* methods
    public void CaulcuateFCost()
    {
        fCost = gCost + hCost;
    }

    // Wipe the search data
    public void ResetSearch()
    {
        gCost = int.MaxValue;
        hCost = 0;
        fCost = int.MaxValue;
        isOpen = false;
        parent = null;
    }

    /// <summary>
    /// Checks for nodes in a given radius, then adds them to the neighbour list
    /// </summary>
    /// <param name="radius">radius around the node</param>
    private void FindNeighbours(float radius)
    {
        Collider2D[] neighbour = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach(Collider2D collider in neighbour)
        {
            if(collider.gameObject != gameObject && collider.gameObject.TryGetComponent<Node>(out Node node))
            {
                neighbours.Add(node);
            }
        }
    }

    public List<Node> GetNeighbours()
    {
        return neighbours;
    }

    private void OnDrawGizmos()
    {
        if (neighbours != null)
        {
            foreach (var node in neighbours)
            {
                Debug.DrawLine(transform.position, node.transform.position, Color.yellow);
            }
        }

        //Gizmos.DrawWireSphere(transform.position, findRadius);
    }
}
