using UnityEngine;

[RequireComponent(typeof (Rigidbody))]

public class FloatingObject : MonoBehaviour
{
    public Transform[] floaters;
    
    public float underWaterDrag = 3f;

    public float underWaterAngularDrag = 1f;

    public float airDrag = 0f;

    public float airAngularDrag = 0.05f;

    public float floatingPower = 15f;

    public GameObject WaterReference;
    
    public float waterHeight;
    
    Rigidbody m_Rigidbody;
    
    int floatersUnderWater;
    
    bool underwater;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Starting FloatingObject Y: "  + transform.position.y);
        
        waterHeight = WaterReference.transform.position.y;
        m_Rigidbody = GetComponent<Rigidbody>();
    }
    
    
    void FixedUpdate()
    {
        floatersUnderWater = 0;
        for (int i = 0; i < floaters.Length; i++)
        {
            waterHeight = WaterReference.transform.position.y;
            float difference = floaters[i].position.y - waterHeight;

            if (difference < 0)
            {
                m_Rigidbody.AddForceAtPosition(Vector3.up * floatingPower * Mathf.Abs(difference), floaters[i].position, ForceMode.Force);
                floatersUnderWater++;
                if (!underwater)
                {
                    underwater = true;
                    SwitchState(true);
                }
            }

        }

        if (underwater && floatersUnderWater == 0)
        {
            underwater = false;
            SwitchState(false);
        }

    }

    void SwitchState(bool isUnderwater)
    {
        if (isUnderwater)
        {
            m_Rigidbody.linearDamping = underWaterDrag;
            m_Rigidbody.angularDamping = underWaterAngularDrag;
        }

        else
        {
            m_Rigidbody.linearDamping = airDrag;
            m_Rigidbody.angularDamping = airAngularDrag;
        }
    }
}
