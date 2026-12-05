using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemyController : MonoBehaviour
{
    public Animator anim;
    public GameObject graphic;
    public CharacterController controller;

    public enum MonsterType { Test, Slime, Mimic, Golem, Knight, Dragon};
    [Header("Monster Type")]
    public MonsterType type;
    public MonsterAbiliityData ability;
    public bool abilityGranted;
    public MonsterDialogueData dialogueData;

    [SerializeField]
    protected ParticleSystem charmIndicator;
    [SerializeField]
    protected ParticleSystem pairIndicator;
    [SerializeField]
    GameObject dialoguePrompt;
    [SerializeField]
    GameObject charmWings;
    [SerializeField]
    GameObject charmEyes;

    [Header("Physics Stats")]
    [SerializeField]
    Vector3 groundCheckOffset;
    [SerializeField]
    float groundCheckRadius;
    [SerializeField]
    public LayerMask groundLayers;
    [SerializeField]
    protected Vector3 velocity;
    [SerializeField]
    float gravity;
    [SerializeField]
    float terminalVelocity;

    protected void SetCharmIndicator(bool state, bool wings)
    {
        if(charmIndicator == null)
        {
            return;
        }
        SetCharmWings(state && wings);
        SetCharmEyes(state && wings);
        if (state && charmIndicator.isStopped)
        {
            charmIndicator.Play();
        }
        else if (charmIndicator.isPlaying)
        {
            charmIndicator.Stop();
        }
    }
    protected void SetCharmIndicator(bool state)
    {
        SetCharmIndicator(state, false);
    }
    protected void SetCharmWings(bool state)
    {
        if (charmWings != null)
        {
            charmWings.SetActive(state);
        }
    }
    protected void SetCharmEyes(bool state)
    {
        if (charmEyes != null)
        {
            charmEyes.SetActive(state);
        }
    }
    protected void SetPairIndicator(bool state)
    {
        if (pairIndicator == null)
        {
            return;
        }
        SetCharmEyes(state);
        if (state && pairIndicator.isStopped)
        {
            pairIndicator.Play();
        }
        else if (pairIndicator.isPlaying)
        {
            pairIndicator.Stop();
        }
    }
    public class StateScheduler
    {
        EnemyState currentState, previousState;
        public EnemyState GetCurrentState()
        {
            return currentState;
        }
        public bool ScheduleState(EnemyState state)
        {
            //if trying to schedule to the same state as the current, do nothing and return false
            if (state == currentState)
            {
                return false;
            }
            //if the currentState is null, set it to a new state and return true
            if (currentState == null)
            {
                currentState = state;
                return true;
            }
            //otherwise, return false
            return false;
        }
        public bool InterruptState(EnemyState state)
        {
            //if the currentState is null, schedule the new state and return false
            if (currentState == null)
            {
                ScheduleState(state);
                return false;
            }
            //if trying to interrupt current state with itself do nothing and return false (subject to change?)
            if (state == currentState)
            {
                return false;
            }
            //if the current state is different from the new state, interrupt the current state before overwriting it
            currentState.Interrupt(state);
            currentState = state;
            currentState.Initialize();
            return true;
        }
        public void Run()
        {
            //check if the current state exists
            if (currentState != null)
            {
                // if the current state isn't the same as the previous, run the current state's initialize method
                if (currentState != previousState)
                {
                    currentState.Initialize();
                }
                //run the current state's execution method
                //NOTE: if the state reaches its finish condition, it will automatically call its finish method
                currentState.Execute();
                //if the currentState is finished, set the current state to null
                if (currentState.isFinished())
                {
                    currentState = null;
                }
            }
            previousState = currentState;
        }
        public bool isBusy()
        {
            return currentState != null;
        }
        public string currentStateName()
        {
            return currentState.GetType().Name;
        }
    }

    public class EnemyState
    {
        public float intensityCost = 0f;
        protected BaseEnemyController ParentBase { get; }
        protected EnemyState(BaseEnemyController parentBase)
        {
            ParentBase = parentBase;
        }

        public virtual void Initialize()
        {
        }
        public virtual void Execute()
        {
            if (isFinished())
            {
                Finish();
            }
        }
        public virtual void Finish()
        {

        }
        public virtual void Interrupt(EnemyState interruptor)
        {

        }
        public virtual bool isFinished()
        {
            return false;
        }
    }
    protected StateScheduler scheduler = new StateScheduler();


    /*public class CharmState : EnemyState
    {
        BaseEnemyController parent;
        float timer;
        int phase;
        bool once;
        protected CharmState(BaseEnemyController cont) : base(cont) { parent = cont; }
        public override void Initialize()
        {
            base.Initialize();
            timer = 0f;
            phase = 0;
            once = false;
        }
        public override void Execute()
        {

            base.Execute();
        }
    }*/

    // Start is called before the first frame update
    protected virtual void Start()
    {
        controller = GetComponent<CharacterController>();
        Physics.IgnoreCollision(GameControllerScript.instance.player.GetComponent<Collider>(), GetComponent<Collider>(), true);
    }

    protected virtual void Update()
    {
        if (dialoguePrompt != null)
        {
            dialoguePrompt.SetActive(isPaired && !isSolved && type != MonsterType.Dragon && type != MonsterType.Knight);
        }
    }

    public virtual void OnCharm()
    {

    }

    public bool isPaired;
    public BaseEnemyController pairedMonster;
    public virtual void OnPairTo(BaseEnemyController other)
    {

    }
    public virtual void OnPairedTo(BaseEnemyController other)
    {

    }
    public bool isSolved;
    public Vector3 playerDistance()
    {
        return GameControllerScript.instance.player.transform.position - transform.position;
    }

    protected virtual void PhysicsStep()
    {
        Gravity();
        GroundedCheck();
        Move();
    }

    bool Grounded;
    private void GroundedCheck()
    {
        // set sphere position, with offset
        Vector3 spherePosition = transform.position + groundCheckOffset;
        Grounded = Physics.CheckSphere(spherePosition, groundCheckRadius, groundLayers,
            QueryTriggerInteraction.Ignore);
    }

    protected virtual void Gravity()
    {
        if (Grounded)
        {
            if (velocity.y < 0.0f)
            {
                velocity.y = -2f;
            }
        }
        else
        {
        }

        // apply gravity over time if above terminal (multiply by delta time twice to linearly speed up over time)
        if (velocity.y > terminalVelocity)
        {
            velocity.y += gravity * Time.deltaTime;
        }
    }
    protected virtual void Move()
    {
        controller.Move(velocity * Time.deltaTime);
    }

    protected virtual void ForceMove(Vector3 vel)
    {
        controller.Move(vel);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.position + groundCheckOffset, groundCheckRadius);
    }

    protected float FloorDistance()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position + groundCheckOffset, Vector3.down, out hit, 32f, groundLayers))
        {
            return hit.distance;
        }
        return -1f;
    }
}
