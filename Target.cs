using UnityEngine;

public class Target : MonoBehaviour
{

    public float speed =5f;
    private Joystick joystick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        joystick = GameObject.Find("joystick").GetComponent<Joystick>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = joystick.GetInputVector().x;
        float moveY = joystick.GetInputVector().y;

        transform.Translate(moveX * speed * Time.deltaTime, moveY * speed* Time.deltaTime, 0f);
    }
}
