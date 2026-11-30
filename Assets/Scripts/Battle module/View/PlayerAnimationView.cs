using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Battle.View
{
    public class PlayerAnimationView : MonoBehaviour
    {
        private const int IdlePort = 0;
        private const int WalkPort = 1;
        private const int AttackPort = 2;
        private const int StunPort = 3;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerView playerView;

        [Header("Animation Clips")]
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip walkClip;
        [SerializeField] private AnimationClip attackClip;
        [SerializeField] private AnimationClip stunClip;

        [Header("Playback Settings")]
        [SerializeField] private float idleSpeed = 1f;
        [SerializeField] private float walkSpeed = 1.3f;
        [SerializeField] private float attackSpeed = 1.6f;
        [SerializeField] private float stunSpeed = 1f;
        [SerializeField] private float blendDuration = 0.1f;
        [SerializeField] private float moveHoldDuration = 0.15f;

        private PlayableGraph playableGraph;
        private AnimationMixerPlayable mixerPlayable;
        private AnimationClipPlayable idlePlayable;
        private AnimationClipPlayable walkPlayable;
        private AnimationClipPlayable attackPlayable;
        private AnimationClipPlayable stunPlayable;

        private bool hasIdlePlayable;
        private bool hasWalkPlayable;
        private bool hasAttackPlayable;
        private bool hasStunPlayable;
        private bool isGraphReady;

        private bool isMoving;
        private bool pendingStopMove;
        private float moveStopTimer;
        private float attackTimer;
        private float walkWeight;
        private float attackWeight;
        private float stunWeight;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (playerView == null)
                playerView = GetComponentInParent<PlayerView>();

            if (animator != null)
                animator.applyRootMotion = false;
        }

        private void OnEnable()
        {
            if (playerView == null)
                return;

            playerView.BeforeMove += OnBeforeMove;
            playerView.AfterMove += OnAfterMove;
            playerView.Attacked += OnAttacked;
        }

        private void OnDisable()
        {
            if (playerView == null)
                return;

            playerView.BeforeMove -= OnBeforeMove;
            playerView.AfterMove -= OnAfterMove;
            playerView.Attacked -= OnAttacked;
        }

        private void Start()
        {
            InitializeGraph();
        }

        private void Update()
        {
            if (!isGraphReady)
                return;

            if (pendingStopMove)
            {
                moveStopTimer -= Time.deltaTime;
                if (moveStopTimer <= 0f)
                {
                    isMoving = false;
                    pendingStopMove = false;
                }
            }

            if (attackTimer > 0f)
                attackTimer = Mathf.Max(0f, attackTimer - Time.deltaTime);

            bool isStunned = hasStunPlayable && playerView != null && playerView.IsStunned();

            stunWeight = UpdateBlendWeight(stunWeight, isStunned ? 1f : 0f);
            attackWeight = hasAttackPlayable
                ? UpdateBlendWeight(attackWeight, (!isStunned && attackTimer > 0f) ? 1f : 0f)
                : 0f;
            walkWeight = hasWalkPlayable
                ? UpdateBlendWeight(walkWeight, isMoving ? 1f : 0f)
                : 0f;

            ApplyMixerWeights();

            WrapLoopingPlayable(idlePlayable, idleClip, hasIdlePlayable);
            WrapLoopingPlayable(walkPlayable, walkClip, hasWalkPlayable);
            WrapLoopingPlayable(stunPlayable, stunClip, hasStunPlayable);
        }

        private void OnDestroy()
        {
            if (playableGraph.IsValid())
                playableGraph.Destroy();
        }

        private void OnBeforeMove()
        {
            isMoving = true;
            pendingStopMove = false;
            moveStopTimer = 0f;
        }

        private void OnAfterMove()
        {
            pendingStopMove = true;
            moveStopTimer = moveHoldDuration;
        }

        private void OnAttacked()
        {
            if (!hasAttackPlayable)
                return;

            attackPlayable.SetTime(0);
            attackPlayable.SetDone(false);
            attackTimer = attackClip.length / Mathf.Max(0.1f, attackSpeed);
        }

        private void InitializeGraph()
        {
            if (animator == null)
                return;

            if (idleClip == null && walkClip == null && attackClip == null && stunClip == null)
                return;

            playableGraph = PlayableGraph.Create($"PlayerAnimation_{gameObject.name}");
            playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            mixerPlayable = AnimationMixerPlayable.Create(playableGraph, 4);

            hasIdlePlayable = ConnectClip(idleClip, IdlePort, idleSpeed, out idlePlayable);
            hasWalkPlayable = ConnectClip(walkClip, WalkPort, walkSpeed, out walkPlayable);
            hasAttackPlayable = ConnectClip(attackClip, AttackPort, attackSpeed, out attackPlayable);
            hasStunPlayable = ConnectClip(stunClip, StunPort, stunSpeed, out stunPlayable);

            AnimationPlayableOutput output = AnimationPlayableOutput.Create(playableGraph, "PlayerAnimation", animator);
            output.SetSourcePlayable(mixerPlayable);

            walkWeight = 0f;
            attackWeight = 0f;
            stunWeight = 0f;
            ApplyMixerWeights();

            playableGraph.Play();
            isGraphReady = true;
        }

        private bool ConnectClip(AnimationClip clip, int port, float speed, out AnimationClipPlayable clipPlayable)
        {
            if (clip == null)
            {
                clipPlayable = default;
                return false;
            }

            clipPlayable = AnimationClipPlayable.Create(playableGraph, clip);
            clipPlayable.SetApplyFootIK(true);
            clipPlayable.SetSpeed(Mathf.Max(0.01f, speed));
            playableGraph.Connect(clipPlayable, 0, mixerPlayable, port);
            return true;
        }

        private float UpdateBlendWeight(float current, float target)
        {
            if (blendDuration <= 0f)
                return target;

            return Mathf.MoveTowards(current, target, Time.deltaTime / blendDuration);
        }

        private void ApplyMixerWeights()
        {
            float activeStun = hasStunPlayable ? stunWeight : 0f;
            float remainingAfterStun = Mathf.Max(0f, 1f - activeStun);
            float activeAttack = hasAttackPlayable ? Mathf.Min(remainingAfterStun, attackWeight) : 0f;
            float locomotionWeight = Mathf.Max(0f, remainingAfterStun - activeAttack);

            float idleWeight = hasIdlePlayable
                ? (hasWalkPlayable ? locomotionWeight * (1f - walkWeight) : locomotionWeight)
                : 0f;
            float activeWalkWeight = hasWalkPlayable
                ? (hasIdlePlayable ? locomotionWeight * walkWeight : locomotionWeight)
                : 0f;

            mixerPlayable.SetInputWeight(IdlePort, idleWeight);
            mixerPlayable.SetInputWeight(WalkPort, activeWalkWeight);
            mixerPlayable.SetInputWeight(AttackPort, activeAttack);
            mixerPlayable.SetInputWeight(StunPort, activeStun);
        }

        private static void WrapLoopingPlayable(AnimationClipPlayable playable, AnimationClip clip, bool isValid)
        {
            if (!isValid || clip == null || clip.isLooping || clip.length <= 0f)
                return;

            double currentTime = playable.GetTime();
            if (currentTime >= clip.length)
                playable.SetTime(currentTime % clip.length);
        }
    }
}
