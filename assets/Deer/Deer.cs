using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class Deer : BaseHorse
{


    //
    public override void _Ready()
    {
        
        speed = 155f;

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
