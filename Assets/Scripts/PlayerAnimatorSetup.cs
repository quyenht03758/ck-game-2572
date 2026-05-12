using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
#endif

/// <summary>
/// Script tao Animator Controller tu dong cho nhan vat Player.
/// Goi ham SetupAnimator() tu Editor hoac tu dong khi Play.
/// Animator co 4 state: Idle, Run, Jump, Die
/// Chuyen doi bang parameter: Speed (float), IsGrounded (bool), IsDead (trigger)
/// </summary>
public class PlayerAnimatorSetup : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = gameObject.AddComponent<Animator>();
    }

    void Update()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;

        // Cap nhat parameter tu PlayerController
        float speed = Mathf.Abs(GetComponent<Rigidbody2D>().linearVelocity.x);
        animator.SetFloat("Speed", speed);

        bool grounded = IsGrounded();
        animator.SetBool("IsGrounded", grounded);
    }

    bool IsGrounded()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return true;
        Vector2 origin = new Vector2(transform.position.x,
            transform.position.y - col.bounds.extents.y - 0.05f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f);
        return hit.collider != null;
    }

    /// <summary>
    /// Goi ham nay khi nhan vat chet de trigger animation Die
    /// </summary>
    public void TriggerDeath()
    {
        if (animator != null)
            animator.SetTrigger("IsDead");
    }

#if UNITY_EDITOR
    /// <summary>
    /// Tao Animator Controller bang code trong Editor.
    /// Goi tu menu: Tools > Setup Player Animator
    /// </summary>
    [MenuItem("Tools/Setup Player Animator")]
    public static void CreateAnimatorController()
    {
        // Tao file Animator Controller
        string path = "Assets/Animations/PlayerAnimator.controller";
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // Them parameters
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Trigger);

        // Lay root state machine
        var rootStateMachine = controller.layers[0].stateMachine;

        // Tao 4 states
        var idleState = rootStateMachine.AddState("Idle");
        var runState = rootStateMachine.AddState("Run");
        var jumpState = rootStateMachine.AddState("Jump");
        var dieState = rootStateMachine.AddState("Die");

        // State mac dinh la Idle
        rootStateMachine.defaultState = idleState;

        // === TRANSITIONS ===

        // Idle -> Run (khi Speed > 0.1)
        var idleToRun = idleState.AddTransition(runState);
        idleToRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToRun.hasExitTime = false;
        idleToRun.duration = 0.1f;

        // Run -> Idle (khi Speed < 0.1)
        var runToIdle = runState.AddTransition(idleState);
        runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        runToIdle.hasExitTime = false;
        runToIdle.duration = 0.1f;

        // Idle -> Jump (khi IsGrounded = false)
        var idleToJump = idleState.AddTransition(jumpState);
        idleToJump.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        idleToJump.hasExitTime = false;
        idleToJump.duration = 0.1f;

        // Run -> Jump (khi IsGrounded = false)
        var runToJump = runState.AddTransition(jumpState);
        runToJump.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        runToJump.hasExitTime = false;
        runToJump.duration = 0.1f;

        // Jump -> Idle (khi IsGrounded = true)
        var jumpToIdle = jumpState.AddTransition(idleState);
        jumpToIdle.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        jumpToIdle.hasExitTime = false;
        jumpToIdle.duration = 0.1f;

        // Any State -> Die (khi IsDead trigger)
        var anyToDie = rootStateMachine.AddAnyStateTransition(dieState);
        anyToDie.AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        anyToDie.hasExitTime = false;
        anyToDie.duration = 0.1f;

        Debug.Log("Da tao Animator Controller tai: " + path);
        Debug.Log("Huong dan:");
        Debug.Log("1. Keo file PlayerAnimator.controller vao Player GameObject");
        Debug.Log("2. Mo Animator window (Window > Animation > Animator)");
        Debug.Log("3. Keo cac Animation Clip vao tung State (Idle, Run, Jump, Die)");
        Debug.Log("4. Xong! Nhan vat se tu dong chuyen animation khi choi game.");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
#endif
}
