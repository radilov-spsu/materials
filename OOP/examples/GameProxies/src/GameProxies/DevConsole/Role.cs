namespace GameProxies.DevConsole;

/// <summary>Роли для защищающего заместителя (этап 2).</summary>
public enum Role
{
    Player,
    Tester,
    Developer
}

/// <summary>Доменное исключение отказа в доступе.</summary>
public sealed class AccessDeniedException : Exception
{
    public AccessDeniedException(Role role, string command)
        : base($"Роль «{role}» не может выполнить команду «{command}»") { }
}
