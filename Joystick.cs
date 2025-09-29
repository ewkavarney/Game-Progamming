using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public float stickDistance = 30f;
    private RectTransform handleRectTransform;
    private Vector2 startPos;
    private Vector2 inputVector;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handleRectTransform= GetComponent<RectTransform>();
        startPos= handleRectTransform.anchoredPosition;
    }

    // Player drags the joystick circle
    // How to add a mobile joystick - https://www.youtube.com/watch?v=7bQqpTkZTkk
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos = Vector2.zero; // store position of the pointer based on rect

        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/RectTransformUtility.ScreenPointToLocalPointInRectangle.html
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(
            handleRectTransform.parent.GetComponent<RectTransform>(), eventData.position,
            eventData.pressEventCamera, out pos
        ))
        {
            float dist = Vector2.Distance(startPos, pos);
            if(dist > stickDistance)
            {
                // handle clamps at (normalized direction * stickDistance)
                pos = startPos + (pos - startPos).normalized * stickDistance;
            }

            // sets position of circle handle
            handleRectTransform.anchoredPosition = pos;
            inputVector = (pos-startPos)/stickDistance;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        handleRectTransform.anchoredPosition = startPos;
        inputVector = Vector2.zero;
    }

    public Vector2 GetInputVector()
    {
        return inputVector;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
