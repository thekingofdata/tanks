using UnityEngine;

public class TankPlacement : MonoBehaviour
{
    public GameObject tankPrefab;
    private bool isOccupied = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        if (!isOccupied)
        {
            GameObject newTank = Instantiate(tankPrefab, transform.position, Quaternion.identity);
            isOccupied = true;
            gameObject.SetActive(false);
        }
    }
}
