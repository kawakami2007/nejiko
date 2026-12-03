using System.Threading;
using UnityEngine;
using System.Collections;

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

                //移動の再開
                nejikoMove.enabled = true;
                Debug.Log("移動再開");
            }
           
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name + "に接触しました");
        nejikoData.Damege();
        Destroy(other.gameObject);
        lifeView.LifetDamagerView(nejikoData.GetNejikoLife());
        Destroy(other.gameObject);
        nejikoData.NejikoMoveStateChange();
        StartCoroutine("NejikoStan");
    }

    private IEnumerator NejikoStan()
    {
        yield return new WaitForSeconds(3f);
        nejikoData.NejikoMoveStateChange();
    }
    /*
    private void Start()
    {
        Test();
        StartCoroutine("IEnumTest");
        Test();

    }

    void Test()
    {
        Debug.Log("メゾットが呼ばれたよ");
    }
    
    IEnumerator IEnumTest()
    {
        yield return new WaitForSeconds(5f);
        Debug.Log("コルーチンが呼ばれたよ");
    }
    */
    

    // Update is called once per frame
    
}
