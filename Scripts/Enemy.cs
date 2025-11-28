using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
// using System.Collections.Generic;

public class Enemy : Node2D
{
    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";
    List<Sprite> listOfSegments = new List<Sprite>();
    Sprite head;

    List<Vector2> trail = new List<Vector2>();

    //follow the head

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        head = GetNode<Sprite>("Head");


        Godot.Collections.Array arr = head.GetChildren();
        // GD.Print(arr);
        foreach (Node2D item in arr)
        {
            GD.Print(item.GetType());
            if (item.GetType().ToString() == "Godot.Sprite")
            {
                listOfSegments.Add((Sprite)item);
            }
        }
    }

    //  // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        head.Position += new Vector2(1, 0) * 200f * delta;
        // head.Position += new Vector2(1, 0) * 0f;  // don't move the head this frame
        trail.Insert(0, head.GlobalPosition);

        listOfSegments[0].Position = listOfSegments[0].Position.LinearInterpolate(head.Position, 0.1f);

         if (trail.Count > 10000) trail.RemoveRange(10000, trail.Count - 10000);

        // for each segment, find the position `distance = (index + 1) * segmentSpacing` away from head along trail
        for (int i = 0; i < listOfSegments.Count; i++)
        {
            float targetDistance = (i + 1) * 20f;
            Vector2 pos = GetPointAlongTrail(targetDistance);
            // place each segment with GlobalPosition; convert to local if segments are children of same parent
            listOfSegments[i].GlobalPosition = pos;
        }

    }


   private Vector2 GetPointAlongTrail(float targetDistance)
    {
        if (trail.Count == 0) return head.GlobalPosition;
        float acc = 0f;

        // iterate from newest (index 0) to older
        for (int i = 0; i < trail.Count - 1; i++)
        {
            float segLen = (trail[i] - trail[i + 1]).Length();
            if (acc + segLen >= targetDistance)
            {
                float remain = targetDistance - acc;
                float t = segLen <= 0 ? 0f : remain / segLen;
                // interpolate between trail[i] (closer to head) and trail[i+1] (further)
                return trail[i].LinearInterpolate(trail[i + 1], t);
            }
            acc += segLen;
        }

        // if trail isn't long enough yet, return the oldest point
        return trail[trail.Count - 1];
    }
}
