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
        public CharmState(TestMonsterController cont) : base(cont) { parent = cont; }
        public override void Initialize()
        {
            base.Initialize();
            timer = 0f;
            phase = 0;
            once = false;
        }
        public override void Execute()
        {
            timer += Time.deltaTime;
            switch (phase)
            {
                case 0:
                    if(timer > charmStartTime)
                    {
                        timer = 0f;
                        phase++;
                        yVel = 0f;
                        vel = Vector3.zero;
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
                        parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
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
                        vel += (playerDir * 6f) * Time.deltaTime;
                        if (vel.magnitude > 6f)
                        {
                            vel = vel.normalized * 6f;
                        }
                        if (Mathf.Abs(yVel) > 4f)
                        {
                            yVel = Mathf.Sign(yVel) * 4f;
                        }
                        parent.transform.transform.Translate((vel + Vector3.up * yVel) * Time.deltaTime);
                        break;
                    }
            }
            base.Execute();
        }
        public override bool isFinished()
        {
            return phase == 2 && timer > 8f;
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
        scheduler.InterruptState(new CharmState(this));
    }
}
