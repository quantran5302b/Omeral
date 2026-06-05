using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cellsts : MonoBehaviour
{

   [SerializeField] private DragWallMove staticOccupant;
   [SerializeField] private SlideWallMovement dynamicOccupant;
    public bool IsBlocking()
    {
        return staticOccupant != null;
    }
    public bool IsOccupied()
    {
        return  dynamicOccupant != null;
    }

    public void SetStaticOccupant(DragWallMove wall)
    {
        staticOccupant = wall;
    }

    public void ClearStaticOccupant(DragWallMove wall)
    {
        if (staticOccupant == wall)
            staticOccupant = null;
    }

    public void SetDynamicOccupant(SlideWallMovement wall)
    {
        dynamicOccupant = wall;
    }

    public void ClearDynamicOccupant(SlideWallMovement wall)
    {
        if (dynamicOccupant == wall)
            dynamicOccupant = null;
    }
    public DragWallMove GetStaticOccupant()
    {
        return staticOccupant;
    }
    public SlideWallMovement GetDynamicOccupant()
    {
        return dynamicOccupant;
    }

}
