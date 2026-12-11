using System.Reflection;
using MyGame.Infrastructure.Exceptions;

namespace MyGame.Sessions.Core;

[AttributeUsage(AttributeTargets.Class)]
public class SessionStateAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

public static class SessionStateAttributeExtensions
{
    private static Dictionary<string, Type> StatesLookup { get; } = typeof(ISessionState)
        .Assembly
        .GetTypes()
        .Where(t => t.GetCustomAttribute<SessionStateAttribute>() != null)
        .Where(t => !t.IsAbstract)
        .ToDictionary(t => t.GetCustomAttribute<SessionStateAttribute>()!.Name, t => t);

    public static string GetStateName(this Type type)
    {
        var attribute = type.GetCustomAttribute<SessionStateAttribute>();
        return attribute?.Name ?? string.Empty;
    }

    public static Type? GetStateType(this string stateName) => StatesLookup.GetValueOrDefault(stateName);
}