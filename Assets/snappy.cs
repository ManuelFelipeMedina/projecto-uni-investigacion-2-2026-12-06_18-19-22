using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class snappy : MonoBehaviour
{
    public save_location SnapPoint;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable interactable ;
    private Rigidbody m_Rigidbody;
    void Start()
    {

      interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
      m_Rigidbody = GetComponent<Rigidbody>();
      interactable.selectEntered.AddListener(OnSelectedEnter);
      interactable.selectExited.AddListener(OnSelectedExited);
    }

    // Update is called once per frame
    void Update()
    {
    }



    public void OnSelectedEnter(SelectEnterEventArgs args) {
      if (transform.position == SnapPoint.SnapPosition){
        SnapPoint.SnappySnappnt(m_Rigidbody);
      }
      
    }
    public void OnSelectedExited(SelectExitEventArgs args) {
      SnapPoint.SnappySnap(this.transform, m_Rigidbody);
    }

}
