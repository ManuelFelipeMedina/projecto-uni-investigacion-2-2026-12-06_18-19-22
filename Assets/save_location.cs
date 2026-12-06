using UnityEngine;


public class save_location : MonoBehaviour
{   
    [SerializeField]
    public int Value = 67;
    [SerializeField]
    public Vector3 SnapPosition;
    [SerializeField]
    public Quaternion SnapRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.SnapPosition = transform.position;
        this.SnapRotation = transform.rotation;        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
