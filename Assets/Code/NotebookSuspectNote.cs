using System.Collections.Generic;
using UnityEngine;

public enum Trait
{
    Fangs,
    PaleSkin,
    NoReflection,
    GarlicReaction,
    SilverReaction
}

public class NotebookSuspectNote
{
    public TraitManager Npc;
    public int ColorIndex;
    public HashSet<Trait> Traits = new HashSet<Trait>();
    public GameObject Marker;
}