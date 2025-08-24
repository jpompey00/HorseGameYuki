using Godot;
using System;

public partial class Theto : BaseHorse
{
    
     public override void _Ready()
    {  
        speed = 150f;
        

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
