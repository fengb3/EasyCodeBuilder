using System;

namespace Fengb3.EasyCodeBuilder.Csharp;

public static partial class Code
{
    internal static TParent AddChild<TParent, TChild>(this TParent parent, TChild child, Action<TChild> configure)
        where TParent : CodeOption where TChild : CodeOption
    {
        configure(child);
        return parent.AddChild(child);
    }

    /// <summary>
    /// Adds a switch on the given C# expression, then configures its cases.
    /// </summary>
    public static TParent Switch<TParent>(this TParent parent, string expression, Action<SwitchOption> configure)
        where TParent : CodeOption
        => parent.AddChild(new SwitchOption { Expression = expression }, configure);

    /// <summary>
    /// Adds an if statement with the given condition.
    /// </summary>
    public static TParent If<TParent>(this TParent parent, string condition, Action<IfOption> configure)
        where TParent : CodeOption
        => parent.AddChild(new IfOption { Condition = condition }, configure);

    /// <summary>
    /// Adds an else-if branch with the given condition.
    /// </summary>
    public static TParent ElseIf<TParent>(this TParent parent, string condition, Action<ElseIfOption> configure)
        where TParent : CodeOption
        => parent.AddChild(new ElseIfOption { Condition = condition }, configure);

    /// <summary>
    /// Adds a while loop with the given condition.
    /// </summary>
    public static TParent While<TParent>(this TParent parent, string condition, Action<WhileOption> configure)
        where TParent : CodeOption
        => parent.AddChild(new WhileOption { Condition = condition }, configure);

    /// <summary>
    /// Adds a foreach loop using the text inside its parentheses verbatim, e.g. <c>var (key, value) in pairs</c>.
    /// </summary>
    public static TParent Foreach<TParent>(this TParent parent, string expression, Action<CodeOption> configure)
        where TParent : CodeOption
        => parent.Block($"foreach ({expression})", configure);

    /// <summary>
    /// Adds a foreach loop with a typed iteration variable and a collection expression.
    /// </summary>
    public static TParent Foreach<TParent>(this TParent parent, string variableType, string variableName,
        string collection, Action<ForeachOption> configure)
        where TParent : CodeOption
        => parent.AddChild(new ForeachOption().WithVariable(variableType, variableName, collection), configure);
}
