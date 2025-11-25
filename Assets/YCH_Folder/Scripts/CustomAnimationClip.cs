using UnityEngine;
using UnityEngine.Serialization;

namespace YCH_Folder.Scripts
{
    public class CustomAnimationClip : MonoBehaviour
    {
        // 1. Reference the Animator
        public Animator characterAnimator;
        
        // 2. References to your replacement clips
        public AnimationClip idleState;
        public AnimationClip loopState;
        public AnimationClip endState;

        // 3. Name of the *original* clips in the Animator Controller to be replaced
        // You must know the names of the clips used in the Animator Controller's states.
        [Header("Original Clip Names in Controller")]
        public string originalIdleClipName = "YCH_Idle";
        public string originalLoopClipName = "YCH_Loop";
        public string originalEndClipName = "YCH_End";
        
        // The Override Controller object
        private AnimatorOverrideController overrideController;

        void Start()
        {
            // Check if the Animator is assigned
            if (characterAnimator == null)
            {
                Debug.LogError("Animator is not assigned to the CustomAnimationClip script!");
                return;
            }

            // Create a new AnimatorOverrideController instance based on the Animator's current controller
            // This copies the original controller structure.
            overrideController = new AnimatorOverrideController(characterAnimator.runtimeAnimatorController);

            // Apply the new clips by mapping the *original* clip name to the *new* clip asset
            overrideController[originalIdleClipName] = idleState;
            overrideController[originalLoopClipName] = loopState;
            overrideController[originalEndClipName] = endState;

            // Assign the new Override Controller back to the Animator
            characterAnimator.runtimeAnimatorController = overrideController;

            Debug.Log("Animation clips successfully overridden!");
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}