using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class EnemyAnimator
    {
        private static readonly int IsEscapingHash = Animator.StringToHash("IsEscaping");
        private static readonly int IsDyingHash = Animator.StringToHash("IsDying");
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        private Animator _animator;

        public EnemyAnimator(Animator animator)
        {
            _animator = animator;
        }

        public void SetDyingAnimation()
        {
            _animator.SetBool(IsWalkingHash, false);
            _animator.SetTrigger(IsDyingHash);
        }

        public void SetWalkingAnimation()
        {
            _animator.SetBool(IsWalkingHash, true);
        }

        public void SetEscapingAnimation()
        {
            _animator.SetTrigger(IsEscapingHash);
        }
    }
}
