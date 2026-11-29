using UnityEngine;

public class WheelRotation : MonoBehaviour
{
    [SerializeField] float maxAngle = 90f;
    [SerializeField] float turnSpeed = 150f;
    [SerializeField] float returnSpeed = 200f; 

    float currentAngle = 0f;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        input *= -1;

        if (input != 0f)
        {
            currentAngle += input * turnSpeed * Time.deltaTime;
        }
        else
        {
            currentAngle = Mathf.MoveTowards(currentAngle, 0f, returnSpeed * Time.deltaTime);
        }

        currentAngle = Mathf.Clamp(currentAngle, -maxAngle, maxAngle);

        transform.localRotation = Quaternion.Euler(0f, 0f, -currentAngle);
    }
}
