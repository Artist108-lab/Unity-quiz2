using UnityEngine;
public class CircuitSpinner : MonoBehaviour
{
    private float speed = 90;
    public void Init(float degreesPerSecond) { speed = degreesPerSecond; }
    private void Update() { transform.Rotate(0, speed * Time.deltaTime, 0, Space.World); }
}
