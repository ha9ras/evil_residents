using UnityEngine;

namespace AI
{
    /// <summary>
    /// Procedural zombie animation that physically moves the skeleton bones.
    /// Attach to the same object as ZombieAI.
    /// </summary>
    public class ZombieProceduralAnim : MonoBehaviour
    {
        private Animator animator;
        private ZombieAI zombieAI;
        private UnityEngine.AI.NavMeshAgent agent;

        // Bone references
        private Transform spine;
        private Transform upperArmL, upperArmR;
        private Transform lowerArmL, lowerArmR;
        private Transform thighL, thighR;
        private Transform calfL, calfR;
        private Transform head;

        private float timer = 0f;

        void Start()
        {
            animator = GetComponentInChildren<Animator>();
            zombieAI = GetComponent<ZombieAI>();
            agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

            if (animator != null && animator.isHuman)
            {
                spine = animator.GetBoneTransform(HumanBodyBones.Spine);
                upperArmL = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                upperArmR = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                lowerArmL = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                lowerArmR = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
                thighL = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                thighR = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                calfL = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                calfR = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
                head = animator.GetBoneTransform(HumanBodyBones.Head);
            }
        }

        void LateUpdate()
        {
            if (spine == null) return;

            bool isMoving = agent != null && agent.velocity.sqrMagnitude > 0.2f;

            if (isMoving)
            {
                timer += Time.deltaTime * 5f;
                AnimateWalk();
            }
            else
            {
                timer += Time.deltaTime * 1.5f;
                AnimateIdle();
            }
        }

        private void AnimateWalk()
        {
            float sin = Mathf.Sin(timer);
            float cos = Mathf.Cos(timer);

            // Spine: lean forward + sway side-to-side
            if (spine != null)
                spine.localRotation *= Quaternion.Euler(15f, sin * 3f, cos * 2f);

            // Head: slight random wobble
            if (head != null)
                head.localRotation *= Quaternion.Euler(sin * 5f, cos * 3f, 0);

            // Arms: reach forward + swing opposite to legs
            if (upperArmL != null)
                upperArmL.localRotation *= Quaternion.Euler(-60f + sin * 15f, 0, -10f);
            if (upperArmR != null)
                upperArmR.localRotation *= Quaternion.Euler(-60f - sin * 15f, 0, 10f);

            // Lower arms: bent like reaching
            if (lowerArmL != null)
                lowerArmL.localRotation *= Quaternion.Euler(-30f + cos * 5f, 0, 0);
            if (lowerArmR != null)
                lowerArmR.localRotation *= Quaternion.Euler(-30f - cos * 5f, 0, 0);

            // Legs: walk cycle
            if (thighL != null)
                thighL.localRotation *= Quaternion.Euler(sin * 25f, 0, 0);
            if (thighR != null)
                thighR.localRotation *= Quaternion.Euler(-sin * 25f, 0, 0);

            // Calves: knee bend
            if (calfL != null)
            {
                float kneeL = Mathf.Max(0, -sin) * 30f;
                calfL.localRotation *= Quaternion.Euler(kneeL, 0, 0);
            }
            if (calfR != null)
            {
                float kneeR = Mathf.Max(0, sin) * 30f;
                calfR.localRotation *= Quaternion.Euler(kneeR, 0, 0);
            }
        }

        private void AnimateIdle()
        {
            float sin = Mathf.Sin(timer);

            // Subtle breathing sway
            if (spine != null)
                spine.localRotation *= Quaternion.Euler(5f, sin * 1f, 0);

            // Arms hanging with slight sway
            if (upperArmL != null)
                upperArmL.localRotation *= Quaternion.Euler(-40f, 0, -5f + sin * 2f);
            if (upperArmR != null)
                upperArmR.localRotation *= Quaternion.Euler(-40f, 0, 5f - sin * 2f);

            if (lowerArmL != null)
                lowerArmL.localRotation *= Quaternion.Euler(-20f, 0, 0);
            if (lowerArmR != null)
                lowerArmR.localRotation *= Quaternion.Euler(-20f, 0, 0);

            // Head wobble
            if (head != null)
                head.localRotation *= Quaternion.Euler(sin * 2f, sin * 1f, 0);
        }
    }
}
