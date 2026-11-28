using UnityEngine;

public class ClothingVisual : MonoBehaviour
{
    //Note: Name of Asset this is attached to must match the name of the Clothing Scriptable Object in order for this to work
    [SerializeField] private Clothing clothing;

    //Value is whatever the priv field 'clothing' is set to in the inspector
    public Clothing Clothing
    {
        get { return clothing; }
    }
}
