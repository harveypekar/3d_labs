using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem.DualShock;

public class dn_Cube_03 : MonoBehaviour
{
	public float Duration = 5;
	public float DegreesPerSecond = 90.0f;

	public GameObject TargetPrefab;
	public int TargetCount = 20;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
		for (int i = 0; i < TargetCount; i++)
		{
			Vector3 offset = Vector3.one * 5.0f + (Random.onUnitSphere * 20.0f);
			offset.y = 0.5f;
			Instantiate(TargetPrefab);
			TargetPrefab.transform.position = transform.position + offset;
		}
	}

	// Update is called once per frame
	void Update()
    {
		if (Time.time < Duration)
		{
			float degreesThisFrame = DegreesPerSecond * Time.deltaTime;
			transform.Rotate(Vector3.up, degreesThisFrame);
			if (Random.value < Time.deltaTime) // will happen roughly every second
			{
				DegreesPerSecond *= -1.0f;
			}
		}


	}
}
