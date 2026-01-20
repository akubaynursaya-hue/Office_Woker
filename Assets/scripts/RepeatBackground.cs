using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;
    [SerializeField] float widthDivider = 2f;

    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.x / widthDivider;
    }

    void Update()
    {
        if (transform.position.x < startPos.x / widthDivider - repeatWidth)
        {
            transform.position = startPos;
        }
    }
}

