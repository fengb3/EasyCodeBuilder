using System;
using Fengb3.EasyCodeBuilder;

namespace EasyCodeBuilder.Test.Csharp;

public class BlockScopeTests
{
    [Fact]
    public void NestedBlocksMatchCallbackRenderingWithCustomDelimiters()
    {
        var cb = new CodeBuilder('\t', 1, "\n[", "]");
        using (cb.Block("outer", suffix: ";"))
        {
            using (cb.Block("inner"))
            {
                cb.AppendLine("one\ntwo");
            }
            cb.AppendLine("three");
        }
        cb.AppendLine("after");

        var callback = new CodeBuilder('\t', 1, "\n[", "]");
        callback.CodeBlock(outer =>
        {
            outer.CodeBlock(inner => inner.AppendLine("one\ntwo"), "inner");
            outer.AppendLine("three");
        }, prefix: "outer", surfix: ";").AppendLine("after");

        Assert.Equal("outer\n[\n\tinner\n\t[\n\t\tone\n\t\ttwo\n\t]\n\tthree\n];\nafter\n",
            cb.ToString().ReplaceLineEndings("\n"));
        Assert.Equal(callback.ToString(), cb.ToString());
    }

    [Fact]
    public void EmptyAnonymousBlockClosesOnlyOnce()
    {
        var cb = new CodeBuilder();
        using (cb.Indent)
        {
            var block = cb.Block();
            block.Dispose();
            block.Dispose();
            cb.AppendLine("after");
        }

        Assert.Equal("  {\n  }\n  after\n", cb.ToString().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void EmptyDelimitersDoNotAddBlankLines()
    {
        var cb = new CodeBuilder(' ', 4, "", "");
        using (cb.Block())
        {
            cb.AppendLine("body");
        }

        Assert.Equal("    body\n", cb.ToString().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void EarlyReturnClosesBlockAtParentDepth()
    {
        var cb = new CodeBuilder();
        using (cb.Block())
        {
            EmitBranch(cb, true);
            cb.AppendLine("next;");
        }

        Assert.Equal("{\n  if (ok){\n    return;\n  }\n  next;\n}\n", cb.ToString().ReplaceLineEndings("\n"));

        static void EmitBranch(CodeBuilder builder, bool stop)
        {
            using (builder.Block("if (ok)"))
            {
                builder.AppendLine("return;");
                if (stop) return;
                builder.AppendLine("more;");
            }
        }
    }

    [Fact]
    public void FailedCallbackStillRestoresIndentWithoutCompletingPartialOutput()
    {
        var cb = new CodeBuilder();
        Assert.Throws<InvalidOperationException>(() => cb.CodeBlock(body =>
        {
            body.AppendLine("partial");
            throw new InvalidOperationException();
        }, prefix: "outer", surfix: ";"));

        cb.AppendLine("after");
        Assert.Equal("outer{\n  partial\nafter\n", cb.ToString().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void ExceptionClosesNestedBlocksBeforeRenderingContinues()
    {
        var cb = new CodeBuilder();
        Assert.Throws<InvalidOperationException>(EmitAndThrow);

        Assert.Equal(0, cb.Depth);
        cb.AppendLine("after");
        Assert.Equal("outer{\n  {\n    body\n  }\n};\nafter\n", cb.ToString().ReplaceLineEndings("\n"));

        void EmitAndThrow()
        {
            using (cb.Block("outer", suffix: ";"))
            using (cb.Block())
            {
                cb.AppendLine("body");
                throw new InvalidOperationException();
            }
        }
    }
}
