using UnityEngine;
using UnityEngine.UI;

public class LifeView : MonoBehaviour
{
    [SerializeField]

    private Image[] lifeImages;

    public void LifetDamagerView(int nejikoLife)
    {
        //life3 Å®Å@2Å@ lifeImages[2]Çè¡Ç∑
        lifeImages[nejikoLife].enabled = false;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
