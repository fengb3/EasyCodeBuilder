using System;

namespace Fengb3.EasyCodeBuilder.Csharp;

public static partial class Code
{
    /// <summary>
    /// Adds a block with a verbatim header, such as <c>lock (gate)</c>.
    /// Configures the body once and renders it on each build using the active builder's delimiters.
    /// </summary>
    public static TParent Block<TParent>(this TParent parent, string header, Action<CodeOption> configure)
        where TParent : CodeOption
    {
        var body = new CodeOption();
        configure(body);
        return parent.Render(cb => cb.CodeBlock(body.Build, header));
    }

    /// <summary>
    /// Runs an existing code fragment in insertion order each time the parent is built.
    /// </summary>
    public static TParent Render<TParent>(this TParent parent, CodeRenderFragment fragment)
        where TParent : CodeOption
    {
        parent.OnChildren += fragment;
        return parent;
    }

    /// <summary>
    /// Invokes an action on the active builder at this position on each build.
    /// </summary>
    public static TParent Render<TParent>(this TParent parent, Action<CodeBuilder> render)
        where TParent : CodeOption
        => parent.Render(cb =>
        {
            render(cb);
            return cb;
        });
}
