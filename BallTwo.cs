using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BallTwo : MonoBehaviour
{
    public float power;
    public float maxPower = 10f;
    public float powerSpeed = 25f;
    public Slider slider;
    public Transform target;
    public Image fill;
    public Gradient sliderGradient;

    public GameObject GoalKeeper;
    GoalKeeper goal;

    public Toggle curveToggle; // UI Toggle for drop shot
    public float curveStrength = 7f; // Amount of curve force applied

    private bool holding = false;
    private bool increasing = true;

    private Vector3 StartPos;
    private Vector3 GoalPos;

    private bool isCurving = false;
    private Vector3 curveDirection;

    void Start()
    {
        StartPos = transform.position;
        GoalPos = GoalKeeper.transform.position;
        goal = GoalKeeper.GetComponent<GoalKeeper>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            holding = true;
            power = 0;
            increasing = true;
        }

        if (holding && Input.GetKey(KeyCode.Space))
        {
            if (increasing)
                power += Time.deltaTime * powerSpeed;
            else
                power -= Time.deltaTime * powerSpeed;

            if (power >= maxPower)
            {
                power = maxPower;
                increasing = false;
            }
            else if (power <= 0)
            {
                power = 0;
                increasing = true;
            }

            PowerSlider();
        }

        if (holding && Input.GetKeyUp(KeyCode.Space))
        {
            holding = false;
            goal.GoalMovement();
            LevelController.main.updateShot();
            ShootBall();
            StartCoroutine(Wait());
        }
    }

   void ShootBall()
    {
    Rigidbody rb = GetComponent<Rigidbody>();
    rb.angularDamping = 1;
    rb.linearVelocity = Vector3.zero; // reset velocity before new force

    Vector3 direction = (target.position - transform.position).normalized;

    // Split direction into forward and upward
    Vector3 forwardDir = new Vector3(direction.x, 0, direction.z).normalized;
    Vector3 upwardDir = Vector3.up;

    float forwardForce = power * 0.8f;  // reduce forward speed a bit
    float upwardForce = Mathf.Lerp(2f, 10f, power / maxPower);  // add more arc with more power

    Vector3 finalForce = forwardDir * forwardForce + upwardDir * upwardForce;

    rb.AddForce(finalForce, ForceMode.Impulse);
    }
    void FixedUpdate()
    {
        if (isCurving)
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.AddForce(curveDirection * curveStrength, ForceMode.Force);

            if (rb.linearVelocity.magnitude < 0.5f)
            {
                isCurving = false;
            }
        }
    }

    public void PowerSlider()
    {
        slider.value = power;
        float normalized = power / maxPower;
        fill.color = sliderGradient.Evaluate(normalized);
    }

    public void ResetSlider()
    {
        power = 0;
        slider.value = 0;

        if (fill.GetComponent<Outline>())
            Destroy(fill.GetComponent<Outline>());
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.1f);
        ResetSlider();

        GetComponent<Rigidbody>().angularDamping = 40;
        yield return new WaitForSeconds(2f);

        transform.position = StartPos;
        GoalKeeper.transform.position = GoalPos;

        FindFirstObjectByType<GoalKeeper>().ResetPos();
    }
}