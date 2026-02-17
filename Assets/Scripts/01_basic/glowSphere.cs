using NUnit.Framework;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;

public class glowSphere : MonoBehaviour
{
	private int lastFrame = 0;
	public GameObject sphereBubblePrefab;
	private List<GameObject> spheres = new List<GameObject>();
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.frameCount != lastFrame)
		{
			lastFrame = Time.frameCount;
			GameObject sphere = Instantiate(sphereBubblePrefab);
			sphere.transform.position = transform.position + Random.onUnitSphere * 0.1f;
			spheres.Add(sphere);
		}

	}
}
