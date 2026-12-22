using System;
using UnityEngine.Scripting.APIUpdating;

[Serializable]
[MovedFrom(true, sourceAssembly: "Assembly-CSharp-Editor")]
public enum TileExclusivity {
    Any = 0,
    ForegroundOnly = 1,
    BackgroundOnly = 2,
}