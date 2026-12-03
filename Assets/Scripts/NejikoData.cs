using System;
using UnityEngine;

public class NejikoData : MonoBehaviour
{
    private int nejikoLife = 3;
    private float nejikoSpeed = 1f;
    private float nejikoJumpPower = 2f;

    private bool isNejikoMove = true;

    private NejikoAnimator nejikoAnimator;

    private void Start()
    {
        nejikoAnimator = this.GetComponent<NejikoAnimator>();
    }

    public NejikoAnimator GetNejikoAnimator()
    {
        return nejikoAnimator;
    }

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

    public bool GetIsNejikoMove()
    {
        return IsNejikoMove();
    }

    public void NejikoMoveStateChange()
    {
        isNejikoMove = !isNejikoMove;
    }
    private bool IsNejikoMove()
    {
        throw new NotImplementedException();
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
