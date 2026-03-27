using UnityEngine;

public class SectionMovement : MonoBehaviour
{
    [SerializeField] private float sectionOffset;

    private Vector3 _initialLocation;

    private void Start()
    {
        _initialLocation = transform.position;
        GameManager.GetInstance().resetEvent.AddListener(ResetPosition);
    }

    void Update()
    {
        transform.position += Vector3.left * SpeedManager.GetInstance().GetSpeed() * Time.deltaTime;
        CheckPosition();
    }

    private void CheckPosition()
    {
        if (transform.position.x <= -35)
        {
            transform.position += new Vector3(sectionOffset, 0, 0);
        }
    }

    public void ResetPosition()
    {
        transform.position = _initialLocation;
    }
}
