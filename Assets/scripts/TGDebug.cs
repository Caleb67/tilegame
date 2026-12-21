using System;
using UnityEngine;

public static class TGDebug {
    public static T LogErrorAndReturn<T>(String errorMessage, T value) {
        Debug.LogError(errorMessage);
        return value;
    }
}