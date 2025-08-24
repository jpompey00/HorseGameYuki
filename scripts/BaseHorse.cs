using Godot;
using System;
using System.Collections.Generic;

public partial class BaseHorse : Node2D
{
    public enum startPath
    {
        Inside = 1,
        Middle = 2,
        Outside = 3
    }



    //float int string boolean
    //position needs to be changed on reparent or it will follow path in relation 
    //to the path.
    [Export]
    protected float speed;
    protected float stamina;
    protected float intellignce;

    protected int startingPath;

    protected List<Path2D> racePathList = new List<Path2D>();
    protected RandomNumberGenerator rng = new RandomNumberGenerator();

    protected Boolean isOnTrack = false;
    protected PathFollow2D currentTrack;


    //
    public override void _Ready()
    {
        var children = GetNode("../../Race Paths").GetChildren();
        foreach (Path2D child in children)
        {
            racePathList.Add(child);
        }
        startingPath = (int)Mathf.Ceil(rng.Randf() * 3);

        setSpeed(speed);

        CallDeferred(MethodName.reparentNode, startingPath);
    }



    public override void _Process(double delta)
    {
        if (isOnTrack)
        {
            currentTrack.Progress += (float)(speed * delta);
            // GD.Print(currentTrack.Position);
        }
    }


    //consider  https://www.reddit.com/r/godot/comments/1fhylb5/can_pathfollow2d_move_sprite_that_is_not_its_child

    public void reparentNode(int path)
    {
        PathFollow2D newPath = new PathFollow2D();
        newPath.Rotates = false;
        racePathList[path - 1].AddChild(newPath);

        Reparent(newPath);
        currentTrack = GetParent<PathFollow2D>();
        this.GlobalPosition = currentTrack.GlobalPosition;
        isOnTrack = true;
        GD.Print(this.Name + " is on the " + Enum.GetName(typeof(startPath), path) + " track");
    }


    public void setSpeed(float setSpeed)
    {
        speed = rng.RandfRange((float)(speed - (speed * .2)), (float)(speed + (speed * .2)));
    }
}
