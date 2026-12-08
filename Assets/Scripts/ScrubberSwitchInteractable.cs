using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Interactive wall switch on the O2 Scrubber breaker box that forwards clicks
    /// to ScrubberMiniGame and animates its lever pivot.
    /// </summary>
    public class ScrubberSwitchInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private int switchNumber = 1;
        [SerializeField] private ScrubberMiniGame scrubberMiniGame;
        [SerializeField] private Transform leverPivot;
        [SerializeField] private float onAngle = 25f;
        [SerializeField] private float offAngle = -25f;

        private bool isEngaged;

        public void Configure(int number, ScrubberMiniGame miniGame, Transform pivot)
        {
            switchNumber = number;
            scrubberMiniGame = miniGame;
            leverPivot = pivot;
            SetEngaged(false);
        }

        public void Interact()
        {
            if (scrubberMiniGame != null)
            {
                scrubberMiniGame.HandleSwitchPressed(switchNumber);
            }
        }

        public void SetEngaged(bool engaged)
        {
            isEngaged = engaged;
            if (leverPivot != null)
            {
                leverPivot.localRotation = Quaternion.Euler(isEngaged ? onAngle : offAngle, 0f, 0f);
            }
        }
    }
}
