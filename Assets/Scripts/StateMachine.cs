using UnityEngine;
using System;

/// <summary>
/// 简单状态机实现
/// </summary>
public class StateMachineDemo : MonoBehaviour
{
    // 状态接口
    interface IState
    {
        void Enter();
        void Update();
        void Exit();
    }

    // 状态实现
    class IdleState : IState
    {
        public void Enter() { Debug.Log("进入待机"); }
        public void Update() { Debug.Log("待机中..."); }
        public void Exit() { Debug.Log("离开待机"); }
    }

    class RunState : IState
    {
        public void Enter() { Debug.Log("进入跑动"); }
        public void Update() { Debug.Log("跑动中..."); }
        public void Exit() { Debug.Log("离开跑动"); }
    }

    class JumpState : IState
    {
        public void Enter() { Debug.Log("进入跳跃"); }
        public void Update() { Debug.Log("跳跃中..."); }
        public void Exit() { Debug.Log("离开跳跃"); }
    }

    // 状态机
    private IState currentState;
    private IState idleState = new IdleState();
    private IState runState = new RunState();
    private IState jumpState = new JumpState();

    void Start()
    {
        ChangeState(idleState);
    }

    void Update()
    {
        // 状态转换逻辑
        if (Input.GetKeyDown(KeyCode.Alpha1))
            ChangeState(idleState);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            ChangeState(runState);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            ChangeState(jumpState);

        // 执行当前状态
        currentState?.Update();
    }

    void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }
}
