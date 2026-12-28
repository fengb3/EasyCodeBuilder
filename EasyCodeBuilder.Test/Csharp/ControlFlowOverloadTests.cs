using Fengb3.EasyCodeBuilder.Csharp;

namespace EasyCodeBuilder.Test.Csharp;

public class ControlFlowOverloadTests
{
    [Fact]
    public void SwitchAndCasePreserveRawExpressionsAndBranchOrder()
    {
        var labels = new[] { "\"a\\\"b\"", "42", "int n when n > 0" };
        var method = new MethodOption().WithName("Dispatch").WithParameters("object value");
        method.Switch("value", s =>
        {
            foreach (var label in labels)
                s.Case(label, body => body.AppendLine("return;"));

            s.Default(body => body.AppendLine("throw new InvalidOperationException();"));
        }).WithKeyword("public");

        var expected = """
            public void Dispatch(object value)
            {
              switch (value)
              {
                case "a\"b":
                {
                  return;
                }
                case 42:
                {
                  return;
                }
                case int n when n > 0:
                {
                  return;
                }
                default:
                {
                  throw new InvalidOperationException();
                }
              }
            }
            """;
        Assert.Equal(expected.ReplaceLineEndings(), method.Build().TrimEnd());
    }

    [Fact]
    public void NestedOverloadsMatchConfiguredOptionsAndKeepParentType()
    {
        var method = new MethodOption().WithName("Process");
        method.Foreach("var", "item", "items", loop =>
        {
            ForeachOption parent = loop.Switch("item.Kind", s => s
                .Case("1", c => c
                    .While("item.Read()", w => w
                        .If("item.Valid", yes => yes.AppendLine("Save(item);"))
                        .ElseIf("item.Fatal", no => no.AppendLine("return;")))
                    .AppendLine("break;"))
                .Default(d => d.AppendLine("continue;")));
            Assert.Same(loop, parent);
        }).WithKeyword("private");

        var configured = new MethodOption().WithName("Process").WithKeyword("private")
            .Foreach(loop =>
            {
                loop.WithVariable("var", "item", "items");
                loop.Switch(s =>
                {
                    s.WithExpression("item.Kind");
                    s.Case(c =>
                    {
                        c.Value = "1";
                        c.While(w =>
                        {
                            w.WithCondition("item.Read()");
                            w.If(yes =>
                            {
                                yes.Condition = "item.Valid";
                                yes.AppendLine("Save(item);");
                            });
                            w.ElseIf(no =>
                            {
                                no.Condition = "item.Fatal";
                                no.AppendLine("return;");
                            });
                        });
                        c.AppendLine("break;");
                    });
                    s.Default(d => d.AppendLine("continue;"));
                });
            });

        Assert.Equal(configured.Build(), method.Build());
    }

    [Fact]
    public void ForeachAcceptsAnUnparsedDeconstructionExpression()
    {
        var code = Code.Create()
            .Foreach("var (key, value) in pairs", body => body.AppendLine("Save(key, value);"))
            .Build();

        var expected = """
            foreach (var (key, value) in pairs)
            {
              Save(key, value);
            }
            """;
        Assert.Equal(expected.ReplaceLineEndings(), code.TrimEnd());
    }
}
