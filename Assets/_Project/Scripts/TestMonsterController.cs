using UnityEngine;

public class TestMonsterController : BaseEnemyController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        scheduler.ScheduleState(new IdleState(this));
    }
    public class CharmState : EnemyState
    {
        TestMonsterController parent;
        float timer;
        float charmStartTime = 0.5f;
        float charmRiseTime = 0.5f;
        int phase;
        bool once;
        float targetHeight = 3f;
        float yVel;
        Vector3 vel;
        bool finish;
        public CharmState(TestMonsterController cont) : base(cont) { parent = cont; }
        public override void Initialize()
        {
            timer = 0f;
            phase = 0;
            once = false;
            finish = false;
            base.Initialize();
        }
        public override void Execute()
        {
            timer += Time.deltaTime;
            switch (phase)
            {
                case 0:
                    if (timer > charmStartTime)
                    {
                        timer = 0f;
                        phase++;
                        yVel = 0f;
                        vel = Vector3.zero;
                        parent.SetCharmIndicator(true, true);
                        parent.SetCharmEyes(true);
                    }
                    break;
                case 1:
                    {
                        float floorDist = parent.FloorDistance();
                        float heightError = targetHeight - parent.FloorDistance();
                        if (floorDist < 0f)
                        {
                            heightError = -64f;
                        }
                        else
                        {

                        }
                        yVel += (heightError * 6f) * Time.deltaTime;
                        if (Mathf.Abs(yVel) > 4f)
                        {
                            yVel = Mathf.Sign(yVel) * 4f;
                        }
                        if (parent.type != MonsterType.Dragon)
                        {
                            parent.ForceMove((vel + Vector3.up * yVel) * Time.deltaTime);
                        }
                        //parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
                        if (timer > charmRiseTime)
                        {
                            timer = 0f;
                            phase++;
                            //yVel = 0f;
                            vel = Vector3.zero;
                        }
                        break;
                    }
                case 2:
                    {
                        float floorDist = parent.FloorDistance();
                        float heightError = targetHeight - parent.FloorDistance();
                        if (floorDist < 0f)
                        {
                            heightError = -64f;
                        }
                        else
                        {

                        }
                        yVel += (heightError * 6f) * Time.deltaTime;
                        Vector3 playerDir = parent.playerDistance();
                        playerDir.y = 0f;
                        vel += (playerDir * 9f) * Time.deltaTime;
                        if (vel.magnitude > 6f)
                        {
                            vel = vel.normalized * 6f;
                        }
                        if (Mathf.Abs(yVel) > 4f)
                        {
                            yVel = Mathf.Sign(yVel) * 4f;
                        }
                        if (parent.type != MonsterType.Dragon)
                        {
                            parent.ForceMove((vel + Vector3.up * yVel) * Time.deltaTime);
                        }
                        //parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
                        if (timer > 7.5f && Physics.OverlapSphere(parent.transform.position, parent.controller.radius, parent.groundLayers).Length == 0)
                        {
                            finish = true;
                        }
                        break;
                    }
            }
            base.Execute();
        }

        public override void Finish()
        {
            base.Finish(); GameControllerScript.instance.UnlogCharmedEnemy(parent); parent.SetCharmIndicator(false);
        }

        public override void Interrupt(EnemyState interruptor)
        {
            base.Interrupt(interruptor); //parent.SetCharmIndicator(false);
        }

        public override bool isFinished()
        {
            return finish;
        }
    }
    public class PairState : EnemyState
    {
        TestMonsterController parent;
        TestMonsterController other;
        bool isAnchor;
        float timer;
        float charmStartTime = 0.5f;
        float charmRiseTime = 0.5f;
        int phase;
        bool once;
        float targetHeight = 3f;
        float yVel;
        Vector3 vel;
        bool finish;
        bool charmFx;

        float timeoutTime = 10f;

        public PairState(TestMonsterController cont, TestMonsterController other_, bool isAnchor_) : base(cont) { parent = cont; other = other_; isAnchor = isAnchor_; }
        public override void Initialize()
        {
            base.Initialize();
            timer = 0f;
            phase = 0;
            once = false;
            finish = false;
            yVel = 0f;
            vel = Vector3.zero;
            charmFx = false;
            parent.SetCharmIndicator(true);
            timeoutTime = 10f;
        }
        public override void Execute()
        {
            timeoutTime -= Time.deltaTime;
            timer += Time.deltaTime;
            if (!charmFx)
            {
                parent.SetCharmIndicator(true);
                charmFx = true;
            }
            if (isAnchor) {
                AnchorBehavior();
            }
            else
            {
                FollowBehavior();
            }
            base.Execute();
        }

        void FollowBehavior()
        {
            switch (phase)
            {
                case 0:
                    if (timer > charmStartTime)
                    {
                        timer = 0f;
                        phase++;
                        yVel = 0f;
                        vel = Vector3.zero;
                        parent.SetCharmIndicator(true, true);
                        parent.SetCharmEyes(true);
                    }
                    break;
                case 1:
                    {
                        float floorDist = parent.FloorDistance();
                        float heightError = targetHeight - parent.FloorDistance();
                        if (floorDist < 0f)
                        {
                            heightError = -64f;
                        }
                        else
                        {

                        }
                        yVel += (heightError * 6f) * Time.deltaTime;
                        if (Mathf.Abs(yVel) > 4f)
                        {
                            yVel = Mathf.Sign(yVel) * 4f;
                        }
                        parent.ForceMove((vel + Vector3.up * yVel) * Time.deltaTime);
                        //parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
                        if (timer > charmRiseTime)
                        {
                            timer = 0f;
                            phase++;
                            vel = Vector3.zero;
                            targetHeight = other.FloorDistance() + 2f;
                        }
                        break;
                    }
                case 2:
                    {
                        targetHeight = other.FloorDistance() + 2f;
                        float floorDist = parent.FloorDistance();
                        float heightError = targetHeight - parent.FloorDistance();
                        if (floorDist < 0f)
                        {
                            heightError = -64f;
                        }
                        else
                        {

                        }
                        yVel += (heightError * 6f) * Time.deltaTime;
                        Vector3 otherDir = other.transform.position - parent.transform.position; ;
                        otherDir.y = 0f;
                        vel += (otherDir * 9f) * Time.deltaTime;
                        if (vel.magnitude > 6f)
                        {
                            vel = vel.normalized * 6f;
                        }
                        if (Mathf.Abs(yVel) > 4f)
                        {
                            yVel = Mathf.Sign(yVel) * 4f;
                        }
                        parent.ForceMove((vel + Vector3.up * yVel) * Time.deltaTime);
                        //parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
                        break;
                    }
            }
        }

        public override void Finish()
        {
            base.Finish();
            if (timeoutTime < 0f)
            {
                parent.pairedMonster = null;
                GameControllerScript.instance.UnlogCharmedEnemy(parent); parent.SetCharmIndicator(false);
            }
            else
            {
                if (parent.type != MonsterType.Knight && parent.type != MonsterType.Dragon)
                {
                    parent.isPaired = true;
                    other.isPaired = true;
                }
                parent.SetCharmIndicator(false);
                parent.SetPairIndicator(true);
                parent.SetCharmEyes(true);
            }
        }

        void AnchorBehavior()
        {
            parent.SetCharmIndicator(false);
            parent.SetCharmEyes(true);
            parent.velocity = Vector3.zero;
        }

        public override bool isFinished()
        {
            return other == null || (other.transform.position - parent.transform.position).magnitude < 2.5f || timeoutTime < 0f;
        }
    }

    public class IdleState : EnemyState
    {
        TestMonsterController parent;
        float timer;
        int phase;
        bool once;
        public IdleState(TestMonsterController cont) : base(cont) { parent = cont; }
        public override void Initialize()
        {
            base.Initialize();
            timer = 0f;
            phase = 0;
            parent.velocity = Vector3.zero;
            parent.SetCharmIndicator(false);
            if (parent.isPaired)
            {
                parent.SetCharmEyes(true);
            }
            once = false;
        }
        public override void Execute()
        {
            base.Execute();
            parent.PhysicsStep();
        }
        public override void Finish()
        {
            base.Finish();
        }
        public override bool isFinished()
        {
            return false;
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (charm)
        {
            OnCharm();
            charm = false;
        }
        if (uncharm)
        {
            scheduler.InterruptState(new IdleState(this));
            uncharm = false;
        }

        

        scheduler.Run();
        scheduler.ScheduleState(new IdleState(this));
    }

    [SerializeField]
    bool charm;
    [SerializeField]
    bool uncharm;
    public override void OnCharm()
    {
        if (GameControllerScript.instance.DetectPair(this) || !enabled)
        {

        }
        else
        {
            if (!GameControllerScript.instance.charmedEnemies.Contains(this) && scheduler.GetCurrentState().GetType() != typeof(PairState))
            {
                scheduler.InterruptState(new CharmState(this));
                GameControllerScript.instance.LogCharmedEnemy(this);
            }
        }
    }

    void KnightDragonException()
    {
        if(type == MonsterType.Knight)
        {

        }
    }

    public override void OnPairTo(BaseEnemyController other)
    {
        base.OnPairTo(other);
        pairedMonster = other;
        GameControllerScript.instance.UnlogCharmedEnemy(this);
        bool isKnightDragonPair = type == MonsterType.Knight && other.type == MonsterType.Dragon;
        bool isDragonKnightPair = type == MonsterType.Dragon && other.type == MonsterType.Knight;
        if (!isKnightDragonPair && !isDragonKnightPair)
        {
            scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), false));
        }
        else
        {
            if (isKnightDragonPair)
            {
                scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), false));
            }
            else if(isDragonKnightPair){
                scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), true));
            }
        }
    }
    public override void OnPairedTo(BaseEnemyController other)
    {
        base.OnPairedTo(other);
        pairedMonster = other;
        GameControllerScript.instance.UnlogCharmedEnemy(this);
        bool isKnightDragonPair = type == MonsterType.Knight && other.type == MonsterType.Dragon;
        bool isDragonKnightPair = type == MonsterType.Dragon && other.type == MonsterType.Knight;
        if (!isKnightDragonPair && !isDragonKnightPair)
        {
            scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), true));
        }
        else
        {
            if (isKnightDragonPair)
            {
                scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), false));
            }
            else if (isDragonKnightPair)
            {
                scheduler.InterruptState(new PairState(this, other.gameObject.GetComponent<TestMonsterController>(), true));
            }
        }
    }
}
