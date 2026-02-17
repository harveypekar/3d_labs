using Unity.VisualScripting;
using UnityEngine;

public class dn_01_Translate_Checker : MonoBehaviour
{
	private bool redChecked = false;
	private bool greenChecked = false;
	private bool blueChecked = false;

	public GameObject r;
	public GameObject g;
	public GameObject b;

	public GameObject companion;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
	}

    // Update is called once per frame
    void Update()
    {

		float t = Time.time;

		if (t > 0.0f && t < 1.0f)
		{
			if ((r.transform.position - companion.transform.position).magnitude < 1e-5)
				redChecked = true;
			else
				redChecked = false;
		}

		if (t > 1.0f && t < 2.0f)
		{
			if ((g.transform.position - companion.transform.position).magnitude < 1e-5)
				greenChecked = true;
			else
				greenChecked = false;
		}
		if (t > 2.0f && t < 3.0f)
		{
			if ((b.transform.position - companion.transform.position).magnitude < 1e-5)
				blueChecked = true;
			else
				blueChecked = false;
		}


		float bulge = 1.201f + Mathf.Sin(Time.time * 10.0f) * 0.5f + 0.5f;
		if (redChecked)
		{
			r.transform.localScale = Vector3.one * bulge;
		}
		if (greenChecked)
		{
			g.transform.localScale = Vector3.one * bulge;
		}
		if (blueChecked)
		{
			b.transform.localScale = Vector3.one * bulge;
		}

		if (redChecked && greenChecked && blueChecked && t > 4)
		{
			float left = r.transform.position.x;
			float right = b.transform.position.x;
			float width = right - left;

			companion.transform.position = new Vector3
				(
					left + (Mathf.Sin(t * 10) * 0.5f + 0.5f) * width,
					r.transform.position.y + Mathf.Sin(t * 14.3f) * 4.0f + 2.0f,
					companion.transform.position.z
				);

			companion.transform.localScale = Vector3.one * (4.0f + Mathf.Sin(t * 7.0f) * 2.0f);

		}
	}
}
