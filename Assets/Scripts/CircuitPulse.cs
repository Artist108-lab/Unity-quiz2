using UnityEngine;
public class CircuitPulse : MonoBehaviour
{
    private Vector3 startScale;
    private float phase;
    private void Start() { startScale = transform.localScale; phase = Random.Range(0f, 6.28f); }
    private void Update() { transform.localScale = startScale * (1f + Mathf.Sin(Time.time * 2.4f + phase) * 0.1f); }
}
