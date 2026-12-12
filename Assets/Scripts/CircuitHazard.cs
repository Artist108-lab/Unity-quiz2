using UnityEngine;
public class CircuitHazard : MonoBehaviour
{
    private CircuitGameController owner;
    public void Init(CircuitGameController controller) { owner = controller; }
    private void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.CompareTag("Player")) owner.HitHazard();
    }
}
