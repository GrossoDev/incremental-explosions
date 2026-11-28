using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Battle.View
{
    public class EnemyAnimationView : MonoBehaviour
    {
        private const int IdlePort = 0;
        private const int WalkPort = 1;
        private const int DamagePort = 2;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private EnemyView enemyView;

        [Header("Animation Clips")]
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip walkClip;
        [SerializeField] private AnimationClip damageClip;

        [Header("Playback Settings")]
        [SerializeField] private float idleSpeed = 1f;
        [SerializeField] private float walkSpeed = 1.25f;
        [SerializeField] private float damageSpeed = 1.2f;
        [SerializeField] private float blendDuration = 0.12f;
        [SerializeField] private float moveHoldDuration = 0.2f;
        [SerializeField] private bool randomizeIdleStart = true;

        private PlayableGraph playableGraph;
        private AnimationMixerPlayable mixerPlayable;
        private AnimationClipPlayable idlePlayable;
        private AnimationClipPlayable walkPlayable;
        private AnimationClipPlayable damagePlayable;

        private bool hasIdlePlayable;
        private bool hasWalkPlayable;
        private bool hasDamagePlayable;
        private bool isGraphReady;

        private bool isMoving;
        private bool pendingStopMove;
        private float moveStopTimer;
        private float damageTimer;
        private float walkWeight;
        private float damageWeight;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (enemyView == null)
                enemyView = GetComponentInParent<EnemyView>();

            if (animator != null)
                animator.applyRootMotion = false;
        }

        private void OnEnable()
        {
            if (enemyView == null)
                return;

            enemyView.BeforeMove += OnBeforeMove;
            enemyView.AfterMove += OnAfterMove;
            enemyView.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            if (enemyView == null)
                return;

            enemyView.BeforeMove -= OnBeforeMove;
            enemyView.AfterMove -= OnAfterMove;
            enemyView.Damaged -= OnDamaged;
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

            if (damageTimer > 0f)
                damageTimer = Mathf.Max(0f, damageTimer - Time.deltaTime);

            walkWeight = hasWalkPlayable ? UpdateBlendWeight(walkWeight, isMoving ? 1f : 0f) : 0f;
            damageWeight = hasDamagePlayable ? UpdateBlendWeight(damageWeight, damageTimer > 0f ? 1f : 0f) : 0f;

            ApplyMixerWeights();

            WrapLoopingPlayable(idlePlayable, idleClip, hasIdlePlayable);
            WrapLoopingPlayable(walkPlayable, walkClip, hasWalkPlayable);
        }

        private void OnDestroy()
        {
            if (playableGraph.IsValid())
                playableGraph.Destroy();
        }

        public void OnBeforeMove()
        {
            isMoving = true;
            pendingStopMove = false;
            moveStopTimer = 0f;
        }

        public void OnAfterMove()
        {
            pendingStopMove = true;
            moveStopTimer = moveHoldDuration;
        }

        public void OnDamaged(int damage)
        {
            if (!hasDamagePlayable)
                return;

            damagePlayable.SetTime(0);
            damagePlayable.SetDone(false);
            damageTimer = damageClip.length / Mathf.Max(0.1f, damageSpeed);
        }

        private void InitializeGraph()
        {
            if (animator == null)
                return;

            if (idleClip == null && walkClip == null && damageClip == null)
                return;

            playableGraph = PlayableGraph.Create($"EnemyAnimation_{gameObject.name}");
            playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            mixerPlayable = AnimationMixerPlayable.Create(playableGraph, 3);

            hasIdlePlayable = ConnectClip(idleClip, IdlePort, idleSpeed, out idlePlayable);
            hasWalkPlayable = ConnectClip(walkClip, WalkPort, walkSpeed, out walkPlayable);
            hasDamagePlayable = ConnectClip(damageClip, DamagePort, damageSpeed, out damagePlayable);

            if (hasIdlePlayable && randomizeIdleStart && idleClip.length > 0f)
                idlePlayable.SetTime(Random.Range(0f, idleClip.length));

            AnimationPlayableOutput output = AnimationPlayableOutput.Create(playableGraph, "EnemyAnimation", animator);
            output.SetSourcePlayable(mixerPlayable);

            walkWeight = 0f;
            damageWeight = 0f;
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
            float locomotionWeight = 1f - damageWeight;
            float idleWeight = hasIdlePlayable
                ? (hasWalkPlayable ? locomotionWeight * (1f - walkWeight) : locomotionWeight)
                : 0f;
            float activeWalkWeight = hasWalkPlayable
                ? (hasIdlePlayable ? locomotionWeight * walkWeight : locomotionWeight)
                : 0f;

            mixerPlayable.SetInputWeight(IdlePort, idleWeight);
            mixerPlayable.SetInputWeight(WalkPort, activeWalkWeight);
            mixerPlayable.SetInputWeight(DamagePort, hasDamagePlayable ? damageWeight : 0f);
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
