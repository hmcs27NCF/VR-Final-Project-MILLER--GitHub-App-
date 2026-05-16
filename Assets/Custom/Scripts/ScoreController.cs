using UnityEngine;

// Simple logic

public class ScoreController : MonoBehaviour
{

    private int slimesSmushed = 0;
    private bool doAnimation = true;
    [SerializeField] private DoorScript door;

    public int getSlimesSmushed()
    {
        return slimesSmushed;
    }

    public void setSlimesSmushed(int n)
    {
        slimesSmushed = n;
    }

    void Update()
    {
        if ((slimesSmushed >= 5) && doAnimation)
        {
            door.OpenDoor();
            doAnimation = false;
        }
    }
}
