using UnityEngine;

public class SpellListener : MonoBehaviour
{
    public ProjectileSpell ps;
    

    public void Fire()
    {
        ps.canFire = true;
    }

    public void Cease()
    {
        ps.canFire = false;
    }
}
