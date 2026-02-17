using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Dn_01_FrameIndependence_Checker : MonoBehaviour
{
	public GameObject lightPrefab;
	public GameObject companion;
	float distance = 10.0f;
	float duration = 3.0f;

	public int lightCount = 10;

	private List<GameObject> lights = new List<GameObject>();

	Vector3 start;
	Vector3 end;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
		start = companion.transform.position;
		end = start - Vector3.right * distance;

		for (int i = 0; i < lightCount; i++)
		{
			GameObject light = Instantiate(lightPrefab);
			float t = (float)i / (lightCount - 1);
			light.transform.position = Vector3.Lerp(start, end, t) + 
				new Vector3(0.0f, 0.0f, 0.0f);
			var component = light.GetComponent<Light>();
			component.color = Color.orange;
		//	component.range = 1.0f;
			lights.Add(light);
		}
	}

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < lights.Count; i++)
		{
			Light l = (lights[i] as GameObject).GetComponent<Light>();
			var component = l.GetComponent<Light>();

			if (component.color != Color.orange)
				continue;

			float lightDistanceNormalized =
				Mathf.Abs(l.transform.position.x - start.x) / distance;
			float companionDistanceNormalized =
				-(companion.transform.position.x - start.x) / distance;
			float expectedDistanceNormalized = Time.time / duration;

			if (expectedDistanceNormalized < lightDistanceNormalized)
				continue;



			if (Mathf.Abs(expectedDistanceNormalized - companionDistanceNormalized) < 0.05f)
			{
				component.color = Color.green;
			}
			else
			{
				component.color = Color.red;
			}
		}

	}
}
