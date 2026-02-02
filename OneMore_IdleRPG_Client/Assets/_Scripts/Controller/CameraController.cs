using UnityEngine;

public class CameraController : MonoBehaviour
{
	public float speed = 5f;

	void Update()
	{
		float move = Input.GetAxis("Horizontal");
		transform.position += Vector3.right * move * speed * Time.deltaTime;
	}
}
