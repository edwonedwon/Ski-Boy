using System.Collections.Generic;
using UnityEngine;

public class Ski : MonoBehaviour
{
    public List<Transform> snowContacts;
    public List<Transform> snowContactsFront;
    public List<Transform> snowContactsBack;
    public List<SpringJoint> springs;
    public List<Rigidbody> rigidbodies;

    public float springSpring = 1f;
    public float springDamper = 0.2f;
    public float springMinDistance = 0.5f;
    public float springMaxDistance = 0.5f;
    public float rbMass = 0.1f;
    public float rbLinearDamping = 0f;
    public float rbAngularDamping = 0.05f;

    void Awake()
    {
        // make the springs
        springs = new List<SpringJoint>();
        foreach(Transform i in snowContacts)
        {
            foreach(Transform j in snowContacts)
            {
                if (i == j) continue;
                SpringJoint spring = i.gameObject.AddComponent<SpringJoint>();
                springs.Add(spring);
            }
        }

        // connect the springs
        for(int i = 0; i < snowContacts.Count; i++)
        {
            SpringJoint[] springs = snowContacts[i].GetComponents<SpringJoint>();
            int connectedBodyIndex = 0;
            for (int springIndex = 0; springIndex < springs.Length; springIndex++)
            {
                if (connectedBodyIndex == i)
                    connectedBodyIndex++;
                springs[springIndex].connectedBody = snowContacts[connectedBodyIndex].gameObject.GetComponent<Rigidbody>();
                connectedBodyIndex++;
            }
        }

        // make the rigidbodies
        rigidbodies = new List<Rigidbody>();
        foreach(Transform snowContact in snowContacts)
        {
            rigidbodies.Add(snowContact.gameObject.GetComponent<Rigidbody>());
        }
    }

    void FixedUpdate()
    {
        foreach(SpringJoint spring in springs)
        {
            spring.spring = 1000;
            spring.damper = 100;
        }

        foreach(Rigidbody rb in rigidbodies)
        {
            rb.mass = rbMass;
            rb.linearDamping = rbLinearDamping;
            rb.angularDamping = rbAngularDamping;
        }

        CenterAndRotateSelf();
    }

    void CenterAndRotateSelf()
    {
        // Calculate the centroid of the four snowContacts
        Vector3 center = Vector3.zero;
        foreach (Transform point in snowContacts)
        {
            center += point.position;
        }
        center /= snowContacts.Count;

        Vector3 centerFront = Vector3.zero;
        foreach (Transform point in snowContactsFront)
        {
            centerFront += point.position;
        }
        centerFront /= snowContactsFront.Count;
        
        Vector3 centerBack = Vector3.zero;
        foreach (Transform point in snowContactsBack)
        {
            centerBack += point.position;
        }
        centerBack /= snowContactsBack.Count;

        // Set the position of the cube to the centroid
        transform.position = center;

        // Calculate the up normal of the plane defined by the four snowContacts
        Vector3 up = Vector3.Cross(snowContacts[1].position + snowContacts[0].position, snowContacts[2].position + snowContacts[0].position).normalized;
        Debug.DrawRay(center, up, Color.red);

        // calculte the front normal
        Vector3 forward = (centerBack - centerFront).normalized;

        // Set the cube's rotation to align with the plane
        Quaternion rotation = Quaternion.LookRotation(forward, up);
        transform.rotation = rotation;
    }
}
