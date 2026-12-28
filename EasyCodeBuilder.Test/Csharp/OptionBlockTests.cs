using Fengb3.EasyCodeBuilder;
using Fengb3.EasyCodeBuilder.Csharp;

namespace EasyCodeBuilder.Test.Csharp;

public class OptionBlockTests
{
    [Fact]
    public void RenderAcceptsAnExistingCodeRenderFragment()
    {
        CodeRenderFragment emit = cb => cb.AppendLine("Save();");
        var root = Code.Create().Block("lock (gate)", body => body.Render(emit));

        Assert.Equal("lock (gate)\n{\n  Save();\n}\n", root.Build().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void BlockConfiguresOnceAndRendersFragmentsInOrderOnEveryBuild()
    {
        var configurations = 0;
        var renders = 0;
        var method = new MethodOption()
            .Block("await foreach (var item in stream)", body =>
            {
                configurations++;
                body.AppendLine("Check(item);");
                body.Render(cb =>
                {
                    renders++;
                    cb.AppendLine("Write(item);");
                });
                body.AppendLine("await FlushAsync();");
            })
            .Render(cb => cb.AppendLine("Done();"))
            .WithName("WriteAsync")
            .WithKeyword("async")
            .WithReturnType("Task");

        Assert.Equal(1, configurations);
        Assert.Equal(0, renders);
        var expected = """
            async Task WriteAsync()
            {
              await foreach (var item in stream)
              {
                Check(item);
                Write(item);
                await FlushAsync();
              }
              Done();
            }
            """;
        Assert.Equal(expected, method.Build().TrimEnd(), ignoreLineEndingDifferences: true);
        Assert.Equal(expected, method.Build().TrimEnd(), ignoreLineEndingDifferences: true);
        Assert.Equal(1, configurations);
        Assert.Equal(2, renders);
    }

    [Fact]
    public void NestedBlocksAndFragmentsUseTheSuppliedBuilder()
    {
        var builder = new CodeBuilder(' ', 3, " [", "]");
        var root = Code.Create().While(loop =>
        {
            loop.WithCondition("running").Block("lock (gate)", body =>
            {
                body.AppendLine("Read();\r\nUpdate();");
                body.Switch(s => s.WithExpression("status").Case(c =>
                {
                    c.Value = "1";
                    c.Block("using (resource)", inner => inner.Render(cb =>
                    {
                        Assert.Same(builder, cb);
                        cb.AppendLine("Save();");
                    })).AppendLine("break;");
                }));
            });
        });

        root.Build(builder);

        var expected = """
            while (running) [
               lock (gate) [
                  Read();
                  Update();
                  switch (status) [
                     case 1: [
                        using (resource) [
                           Save();
                        ]
                        break;
                     ]
                  ]
               ]
            ]
            """;
        Assert.Equal(expected, builder.ToString().TrimEnd(), ignoreLineEndingDifferences: true);
    }
}
