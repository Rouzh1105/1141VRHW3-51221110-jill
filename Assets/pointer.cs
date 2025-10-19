using UnityEngine;

public class pointer : MonoBehaviour
{
    private string currentPrize = "";

    void OnTriggerStay2D(Collider2D other)
    {
        currentPrize = other.gameObject.name;
    }

    public string GetCurrentPrize()
    {
        return currentPrize;
    }
}
