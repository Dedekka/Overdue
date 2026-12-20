using System;

[Serializable]
public abstract class Condition
{
    //public string Name;
    protected bool _isInitialization = false;
    public event Action<Condition> OnComplited;

    public virtual void Initialization(GoalController goalController)
    {
        _isInitialization = true;
        // Тот кто будет инициировать этот квест должен облодать доступом к системе ввода быть инициированым в
        // Zenject и через него можно это отслеживать
    }

    public void Stop()
    {
        if (!_isInitialization) { return; }
        SetUnSub();
    }

    protected abstract void SetSub();
    protected abstract void SetUnSub();

    public abstract bool CheckComplited();

    protected void Complited()
    {
        OnComplited?.Invoke(this);
    }
}