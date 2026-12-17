using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum Trait
{
    Fangs,
    PaleSkin,
    RedEyes,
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
    public VisualElement Ui;
    public Button Bookmark;
}