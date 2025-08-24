using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class DeerCopy : Node2D
{
    enum startPath
    {
        Inside = 1,
        Middle = 2,
        Outside = 3
    }



    //float int string boolean
    [Export]
    float speed = 10;
    float stamina;
    float intellignce;

    int startingPath;

    List<Path2D> racePathList = new List<Path2D>();
    RandomNumberGenerator rng = new RandomNumberGenerator();

    Boolean isOnTrack = false;
    PathFollow2D currentTrack;


    //
    public override void _Ready()
    {
        var children = GetNode("../../Race Paths").GetChildren();
        foreach (Path2D child in children)
        {
            racePathList.Add(child);
        }
        startingPath = (int)Mathf.Ceil(rng.Randf() * 3);

        CallDeferred(MethodName.reparentNode, startingPath);
    }



    public override void _Process(double delta)
    {
        if (isOnTrack)
        {
            currentTrack.Progress += (float)(speed * delta);
        }
    }


    public void reparentNode(int path)
    {
        Reparent(racePathList[path - 1].GetChild(0));
        currentTrack = GetParent<PathFollow2D>();
        isOnTrack = true;
        GD.Print(this + "is on the " + Enum.GetName(typeof(startPath), path) + "track");
    }

}
