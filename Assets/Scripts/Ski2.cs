using UnityEngine;
using System.Collections.Generic;

public class Ski2 : MonoBehaviour
{
    public List<Transform> snowContacts;
    public List<Rigidbody> snowContactsRB;
    public List<SpringJoint> snowContactsS;
    public float springSpring = 1f;
    public float springDamper = 0.2f;
    public float springMinDistance = 0.5f;
    public float springMaxDistance = 0.5f;
    public float rbMass = 0.1f;
    public float rbLinearDamping = 0f;
    public float rbAngularDamping = 0.05f;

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
            SpringJoint spring = i.gameObject.AddComponent<SpringJoint>();
            snowContactsS.Add(spring);
        }
    }

    void FixedUpdate()
    {
        foreach(SpringJoint spring in snowContactsS)
        {
            spring.spring = springSpring;
            spring.damper = springDamper;
            spring.minDistance = springMinDistance;
            spring.maxDistance = springMaxDistance;
        }
        foreach(Rigidbody rb in snowContactsRB)
        {
            rb.mass = rbMass;
            rb.linearDamping = rbLinearDamping;
            rb.angularDamping = rbAngularDamping;
        }
    }
}
