using UnityEngine;


public class save_location : MonoBehaviour
{   
    private bool buissy;
    private GameObject ghost;
    [SerializeField]
    public Vector3 SnapPosition;
    [SerializeField]
    public Quaternion SnapRotation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.SnapPosition = transform.position;
        this.SnapRotation = transform.rotation;      
        this.buissy = true;  
        this.ghost = gameObject.transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        this.ghost.SetActive(!buissy);
    }

    public void SnappySnap (Transform trans, Rigidbody rughrough){
            float distance = Vector3.Distance( this.SnapPosition, trans.position);
            if (distance <= 0.3 & !buissy) {
            Debug.Log("OnActivatedEnter");
            trans.position = this.SnapPosition;
            trans.rotation = this.SnapRotation;
            this.buissy = true;
            rughrough.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationZ ;
    }}

    public void SnappySnappnt (Rigidbody rughrough){
        this.buissy = false;
        rughrough.constraints = RigidbodyConstraints.None;
    }
}
