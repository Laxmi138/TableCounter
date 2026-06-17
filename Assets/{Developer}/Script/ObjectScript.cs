using UnityEngine;

public class ObjectScript : MonoBehaviour
{
    public bool hasLeftTable = false;
    public string currentTable = ""; 

    public void OnPicked()
    {
        hasLeftTable = false;
        Debug.Log("Not drop objecct on the table2 lax");

    }

    public void OnLeftTable()
    {
        hasLeftTable = true;
        Debug.Log(" drag objecct on the table lax");

    }

    public void OnPlaced(string tableTag)
    {
        Debug.Log(" drop objecct on the table 2 lax");

        currentTable = tableTag;
        hasLeftTable = false;
    }
}
