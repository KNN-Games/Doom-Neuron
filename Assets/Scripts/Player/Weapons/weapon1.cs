using UnityEngine;

public class weapon1 : ScriptableObject
{
    [SerializeField] public Cooldown cooldown;
    public float cool = 0.5f;
    public int damage = 20;
    public int healthcost = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
