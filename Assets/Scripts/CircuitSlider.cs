using UnityEngine;
public class CircuitSlider : MonoBehaviour
{
    private Vector3 origin;
    private float speed, distance;
    public void Init(Vector3 start, float s, float d) { origin = start; speed = s; distance = d; }
    private void Update() { transform.position = origin + Vector3.right * Mathf.Sin(Time.time * speed) * distance; }
}
