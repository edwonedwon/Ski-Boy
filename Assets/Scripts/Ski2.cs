using UnityEngine;
using System.Collections.Generic;

public class Ski2 : MonoBehaviour
{
    public List<Transform> snowContacts;
    public Collider snowContactFrontLeft;
    public Collider snowContactFrontRight;
    public Collider snowContactBackLeft;
    public Collider snowContactBackRight;
    public List<Rigidbody> snowContactsRB;
    public List<SpringJoint> snowContactsSJ;
    public float springSpring = 1f;
    public float springDamper = 0.2f;
    public float springMinDistance = 0.5f;
    public float springMaxDistance = 0.5f;
    public float rbMass = 0.1f;
    public float rbLinearDamping = 0f;
    public float rbAngularDamping = 0.05f;
    public ConfigurableJoint headCJ;
    public float inputRotationSpeed = 10f;
    public Vector3 inputRotationLimits = new Vector3(30, 90, 90);

    void Awake()
    {
        // get the rigidbodies
        foreach(Transform snowContact in snowContacts)
        {
            snowContactsRB.Add(snowContact.gameObject.GetComponent<Rigidbody>());
        }
        // get the springs
        foreach(Transform i in snowContacts)
        {
            SpringJoint spring = i.gameObject.GetComponent<SpringJoint>();
            snowContactsSJ.Add(spring);
        }
    }

    void Update()
    {
        // Get the analog stick input
        float horiz = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");

        // Check if there's significant input
        if (horiz != 0 || vert != 0)
        {
            // // UPDATE HeadCJ
            float x = vert * inputRotationLimits.x; // Map to an angle range (e.g., -90 to 90)
            float y = horiz * inputRotationLimits.y; // Map to an angle range (e.g., -90 to 90)
            float z = horiz * inputRotationLimits.z; // Map to an angle range (e.g., -90 to 90)
            // Smoothly rotate to the target angle
            Quaternion targetRotation = Quaternion.Euler(x, y, -z);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * inputRotationSpeed);
            
            // UPDATE FRICTION
            snowContactFrontLeft.material.dynamicFriction = Mathf.Abs(Mathf.Clamp(horiz, -1, 0));
            snowContactBackLeft.material.dynamicFriction = Mathf.Abs(Mathf.Clamp(horiz, -1, 0));
            snowContactFrontRight.material.dynamicFriction = Mathf.Clamp(horiz, 0, 1);
            snowContactBackRight.material.dynamicFriction = Mathf.Clamp(horiz, 0, 1);
        }



        // update snowContactsSJ
        foreach(SpringJoint spring in snowContactsSJ)
        {
            spring.spring = springSpring;
            spring.damper = springDamper;
            spring.minDistance = springMinDistance;
            spring.maxDistance = springMaxDistance;
        }
        // update snowContactsRB
        foreach(Rigidbody rb in snowContactsRB)
        {
            rb.mass = rbMass;
            rb.linearDamping = rbLinearDamping;
            rb.angularDamping = rbAngularDamping;
        }
    }
}
