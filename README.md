# Unity State Machine Demo

## 简介

演示Unity状态机模式。

## 教程

### 状态机组成

- State：状态接口
- StateMachine：状态管理器
- Transition：状态转换条件

### 状态模式

```csharp
interface IState
{
    void Enter();
    void Update();
    void Exit();
}

void ChangeState(IState newState)
{
    currentState?.Exit();
    currentState = newState;
    currentState?.Enter();
}
```
