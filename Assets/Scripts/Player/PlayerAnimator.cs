using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private float clipLength = 0.6667f;
    [SerializeField] private float unitsPerCycle = 2f;

    private static readonly int FacingXHash = Animator.StringToHash("FacingX");
    private static readonly int FacingYHash = Animator.StringToHash("FacingY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int AnimSpeedHash = Animator.StringToHash("AnimSpeed");

    private PlayerController player;
    private Animator animator;
    private Vector3 lastPosition;
    private float animSpeed = 1f;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        UpdateAnimSpeed();

        animator.SetFloat(FacingXHash, player.Facing.x);
        animator.SetFloat(FacingYHash, player.Facing.y);
        animator.SetBool(IsMovingHash, player.IsMoving);
        animator.SetFloat(AnimSpeedHash, animSpeed);
    }

    private void UpdateAnimSpeed()
    {
        float distance = Vector3.Distance(lastPosition, transform.position);
        lastPosition = transform.position;

        if (!player.IsMoving || distance <= 0f || Time.deltaTime <= 0f)
        {
            return;
        }

        float speed = distance / Time.deltaTime;
        animSpeed = clipLength * speed / unitsPerCycle;
    }
}