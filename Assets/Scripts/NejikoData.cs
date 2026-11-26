using UnityEngine;

public class NejikoData : MonoBehaviour
{
    private int nejikoLife = 3;
    private float nejikoSpeed = 1f;
    private float nejikoJumpPower = 2f;

    public void LifeDamage()
    {
        nejikoLife = nejikoLife - 1;
    }

    public float GetNejikoSpeed()
    {
        return nejikoSpeed;
    }
    public float GetNejikoJumpPower()
    {
        return nejikoJumpPower;
    }

    public void Damege()
    {
        nejikoLife = nejikoLife - 1;
        Debug.Log("Žc‚èƒ‰ƒCƒt" + nejikoLife);
    }

    public int GetNejikoLife()
    {
        return nejikoLife;
    }
}
