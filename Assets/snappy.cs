using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class snappy : MonoBehaviour
{
    public save_location SnapPoint;
    public float distance;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable interactable ;
    

    void Start()
    {

      interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
      interactable.selectEntered.AddListener(OnSelectedEnter);
      interactable.selectExited.AddListener(OnSelectedExited);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSelectedEnter(SelectEnterEventArgs args) {
    

    }
    public void OnSelectedExited(SelectExitEventArgs args) {
      
      this. distance = Vector3.Distance(SnapPoint.SnapPosition, transform.position);
      if (distance <= 0.3 ) {
              Debug.Log("OnActivatedEnter");
              transform.position = SnapPoint.SnapPosition;
              transform.rotation = SnapPoint.SnapRotation;
      }

    }

}
