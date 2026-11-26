using System.Threading;
using UnityEngine;

public class NejikoHitAction : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool isStop = false;
    private float Timer = 0f;
    [SerializeField]private NejikoData nejikoData;
    [SerializeField] private NejikoMove nejikoMove;
    [SerializeField] private LifeView lifeView;
    void Update()
    {
        if (isStop)
        {
            Timer = Timer + Time.deltaTime;

            if(Timer >= 3f)
            {
                isStop = false;
                Timer = 0f;

                //ˆÚ“®‚ÌÄŠJ
                nejikoMove.enabled = true;
                Debug.Log("ˆÚ“®ÄŠJ");
            }
           
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name + "‚ÉÚG‚µ‚Ü‚µ‚½");
        nejikoData.Damege();
        Destroy(other.gameObject);
        lifeView.LifetDamagerView(nejikoData.GetNejikoLife());
    }
    

    
    void Start()
    {
        
    }

    // Update is called once per frame
    
}
