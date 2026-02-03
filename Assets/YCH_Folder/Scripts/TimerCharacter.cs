using UnityEngine;

public enum BehaviourTypes
{
    STATIC,MOVING
}

public class TimerCharacter : MonoBehaviour
{
    [Header("Components")]
    public PatrolMovement MovementModule;
    public Animator CharacterAnimator;

    [Header("Parameters")]
    public BehaviourTypes BehaviourType;
}
