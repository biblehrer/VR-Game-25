using UnityEngine;
using UnityEngine.AI;

public class CubeRacer : MonoBehaviour
{
    public ForceMode forceMode;
    public float force = 100;
    public float speed = 3;
    public int type = 0;


    // Update is called once per frame
    void Update()
    {
        switch (type)
        {
            case 0:
                Move0();
                break;
            case 1:
                Move1();
                break;
            case 2:
                Move2();
                break;
            case 3:
                Move3();
                break;
            case 4:
                Move4();
                break;
        }
    }

    public void Move0()
    {
        transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
    }

    public void Move1()
    {
        GetComponent<NavMeshAgent>().SetDestination(new Vector3(23, 0, 0));
    }

    public void Move2()
    {
        GetComponent<Rigidbody>().AddForce(new Vector3(force, 0, 0), forceMode);
    }

    public void Move3()
    {
        GetComponent<Rigidbody>().linearVelocity += new Vector3(force, 0, 0);
    }
    
    public void Move4()
    {
        GetComponent<Rigidbody>().linearVelocity = new Vector3(speed, 0, 0); 
    }
    
    
}
