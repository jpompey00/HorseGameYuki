using Godot;
using System;

public partial class HTL : BaseHorse
{
    
     public override void _Ready()
    {  
        speed = 180f;

        base._Ready();

    }



    public override void _Process(double delta)
    {
        base._Process(delta);
        // if (isOnTrack)
        // {
        //     currentTrack.Progress += (float)(speed * delta);
        // }
    }
}
