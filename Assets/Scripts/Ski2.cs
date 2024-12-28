using UnityEngine;
using System.Collections.Generic;

public class Ski2 : MonoBehaviour
{
    public List<Transform> snowContacts;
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
        // UPDATE HeadCJ
        // Get the analog stick input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        // Check if there's significant input
        if (horizontal != 0 || vertical != 0)
        {
            float x = vertical * inputRotationLimits.x; // Map to an angle range (e.g., -90 to 90)
            float y = horizontal * inputRotationLimits.y; // Map to an angle range (e.g., -90 to 90)
            float z = horizontal * inputRotationLimits.z; // Map to an angle range (e.g., -90 to 90)
            

            // Smoothly rotate to the target angle
            Quaternion targetRotation = Quaternion.Euler(x, y, -z);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * inputRotationSpeed);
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
