using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Ball : MonoBehaviour
{
    public float power; // power of shot
    public float maxPower = 10f;
    public float powerSpeed = 25f;
    public Slider slider; // power slider
    public Transform target; // shot target
    public Image fill;
    public Gradient sliderGradient;
    GoalKeeper goal;
    public GameObject GoalKeeper;
    Vector3 StartPos;
    Vector3 GoalPos;


    private bool holding = false;
    private bool increasing = true;

    // Start is called
    void Start()
    {
        StartPos = transform.position;
        GoalPos = GoalKeeper.transform.position;
        goal = GoalKeeper.GetComponent<GoalKeeper>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)) // move power up when holding space
        {
            holding = true;
            power =0;
            increasing = true;
        }
        
        if(holding && Input.GetKey(KeyCode.Space))
        {
            if (increasing)
            {
                power += Time.deltaTime * powerSpeed;
            }
            else
            {
                power -= Time.deltaTime * powerSpeed;
            }

            if (power >= maxPower)
            {
                power = maxPower;
                increasing = false;
            }
            else if(power <= 0)
            {
                power=0;
                increasing= true;
            }
            
            PowerSlider();
        }

        if(holding && Input.GetKeyUp(KeyCode.Space)) // release space to shoot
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
        Vector3 shoot = (target.position - this.transform.position).normalized;
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ForceMode.Impulse.html
        // new Vector3 allows ball to go up to follow the target
        GetComponent<Rigidbody>().angularDamping=1;
        GetComponent<Rigidbody>().AddForce(shoot*power, ForceMode.Impulse);
    }

    public void PowerSlider()
    {
        slider.value = power; // power is assigned as the slider's value
        float normalized = power / maxPower;
        fill.color = sliderGradient.Evaluate(normalized);
    }

    public void ResetSlider()
    {
        // re-initialize power and slider to 0
        power = 0;
        slider.value =0;

        if (fill.GetComponent<Outline>())
            Destroy(fill.GetComponent<Outline>());
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(.1f); // wait before reset
        ResetSlider(); // call to reset slider value after shot

        GetComponent<Rigidbody>().angularDamping = 40;
        yield return new WaitForSeconds(2f);

        transform.position = StartPos;
        GoalKeeper.transform.position = GoalPos;

        FindFirstObjectByType<GoalKeeper>().ResetPos();
        FindFirstObjectByType<GoalKeeper>().movement=0;
    }
}
