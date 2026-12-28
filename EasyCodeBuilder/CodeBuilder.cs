using System;
using System.Collections.Generic;
using System.Text;

namespace Fengb3.EasyCodeBuilder;

/// <summary>
/// 代码构建器核心类 - 支持可配置的缩进方式和代码块符号
/// </summary>
public class CodeBuilder
{
    #region 缩进配置和缓存

    private readonly char _indentChar;
    private readonly int _indentCount;

    // 代码块配置
    private readonly string _blockStart;
    private readonly string _blockEnd;

    // 缓存的缩进字符串数组
    private readonly string[] _indentCache;

    // 最大支持的缓存深度
    private const int MaxCacheDepth = 10;

    // 当前缩进相关字段
    private string _currentIndent = "";
    private int _depth = 0;

    #endregion

    #region 属性和嵌套类

    // public T Self { get; set; } = null!;

    /// <summary>
    /// 当前缩进深度
    /// </summary>
    public int Depth
    {
        get => _depth;
        private set
        {
            _depth = Math.Max(0, value);
            _currentIndent = GetIndentString(_depth);
        }
    }

    /// <summary>
    /// Struct that increments <see cref="CodeBuilder.Depth"/> on creation and decrements on disposal.
    /// Used with <c>using</c> to scope indentation levels.
    /// </summary>
    private readonly struct Indenter : IDisposable
    {
        private readonly CodeBuilder _builder;

        public Indenter(CodeBuilder builder)
        {
            _builder = builder;
            _builder.Depth++;
        }

        public void Dispose()
        {
            _builder.Depth--;
        }
    }

    /// <summary>
    /// indenter - call this to increase indent level, dispose to decrease
    /// e.g.
    /// <code>
    /// var cb = new CodeBuilder();
    /// using (cb.Indent) // Increase indent
    /// {
    ///     cb.AppendLine("Indented line");
    /// } // Decrease indent automatically when disposed
    /// </code>
    /// </summary>
    public IDisposable Indent => new Indenter(this);

    private sealed class BlockScope : IDisposable
    {
        private CodeBuilder? _builder;
        private readonly string? _suffix;

        public BlockScope(CodeBuilder builder, string? suffix)
        {
            _builder = builder;
            _suffix = suffix;
            builder.Depth++;
        }

        public void Dispose()
        {
            var builder = _builder;
            if (builder is null) return;

            _builder = null;
            builder.Depth--;
            builder.WriteBlockEnd(_suffix);
        }
    }

    #endregion

    #region 构造函数

    private readonly StringBuilder SB;

    /// <summary>
    /// 默认构造函数 - 使用2个空格缩进和C#风格大括号
    /// </summary>
    public CodeBuilder()
        : this(' ', 2, "{", "}", 1024)
    {
    }

    /// <summary>
    /// 完全配置的构造函数
    /// </summary>
    /// <param name="indentChar">缩进字符（" " 表示空格，"\t" 表示Tab）</param>
    /// <param name="indentCount">每级缩进的字符个数</param>
    /// <param name="blockStart">代码块开始符号</param>
    /// <param name="blockEnd">代码块结束符号</param>
    /// <param name="initialCapacity">初始容量</param>
    public CodeBuilder(
        char indentChar,
        int indentCount,
        string blockStart,
        string blockEnd,
        int initialCapacity = 1024
    )
    {
        _indentChar = indentChar;
        _indentCount = Math.Max(1, indentCount);
        _blockStart = blockStart ?? "";
        _blockEnd = blockEnd ?? "";

        // 初始化缓存数组
        _indentCache = new string[MaxCacheDepth + 1];
        InitializeIndentCache();

        SB = new StringBuilder(initialCapacity);
        Depth = 0; // 初始化当前缩进
    }

    #endregion

    #region 缓存管理

    /// <summary>
    /// 初始化缓存数组
    /// </summary>
    private void InitializeIndentCache()
    {
        _indentCache[0] = "";

        // 为了性能，预先计算常用深度的缩进字符串
        for (int i = 1; i <= MaxCacheDepth; i++)
        {
            _indentCache[i] = new string(_indentChar, i * _indentCount);
        }
    }

    /// <summary>
    /// 获取指定深度的缩进字符串
    /// </summary>
    private string GetIndentString(int depth)
    {
        if (depth == 0)
            return "";

        // 使用缓存（大部分情况）
        if (depth <= MaxCacheDepth)
        {
            return _indentCache[depth];
        }

        // 超出缓存范围时动态创建
        return new string(_indentChar, depth * _indentCount);
    }

    #endregion

    #region 核心方法

    /// <summary>
    /// 添加文本
    /// </summary>
    /// <param name="text">文本</param>
    /// <returns>当前构建器实例</returns>
    public CodeBuilder Append(string text)
    {
        SB.Append(text);
        return this;
    }

    /// <summary>
    /// 添加一行或多行代码（自动处理缩进）
    /// </summary>
    /// <param name="text">文本 (支持以 \n 为分隔符的多行文本)</param>
    /// <param name="lineSpliter"></param>
    /// <returns>当前构建器实例</returns>
    public CodeBuilder AppendLine(string text = "", char lineSpliter = '\n')
    {
        // 特殊处理空行，避免不必要的字符串操作
        if (string.IsNullOrEmpty(text))
        {
            SB.AppendLine();
            return this;
        }

        // 使用传统字符串处理多行字符串
        int start = 0;

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\n') continue;

            // 找到换行符，处理当前行
            string line = text.Substring(start, i - start);

            // 移除行末的 \r（如果存在）
            if (line.Length > 0 && line[line.Length - 1] == '\r')
            {
                line = line.Substring(0, line.Length - 1);
            }

            AppendSingleLine(line);
            start = i + 1;
        }

        // 处理最后一行（如果没有以换行符结尾）
        if (start < text.Length)
        {
            string lastLine = text.Substring(start);
            AppendSingleLine(lastLine);
        }
        else if (start == text.Length && text.Length > 0 && text[text.Length - 1] == '\n')
        {
            // 如果字符串以换行符结尾，添加一个空行
            AppendSingleLine(string.Empty);
        }

        return this;
    }

    /// <summary>
    /// 添加多行代码
    /// </summary>
    /// <param name="lines">多行代码</param>
    /// <returns>当前构建器实例</returns>
    public CodeBuilder AppendLines(params IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            AppendLine(line);
        }
    
        return this;
    }


    /// <summary>
    /// 添加单行代码（内部辅助方法）
    /// </summary>
    private void AppendSingleLine(string line)
    {
        // 特殊处理空行
        if (string.IsNullOrEmpty(line))
        {
            SB.AppendLine();
            return;
        }

        // 使用缓存的缩进字符串
        if (_currentIndent.Length == 0)
        {
            SB.Append(line).AppendLine();
        }
        else
        {
            SB.Append(_currentIndent).Append(line).AppendLine();
        }
    }

    /// <summary>
    /// 写入代码块开头并增加缩进。退出 <c>using</c> 作用域时恢复缩进并写入代码块结尾。
    /// </summary>
    /// <param name="prefix">块开始符号前的文本，省略时创建匿名块。</param>
    /// <param name="suffix">块结束符号后的文本。</param>
    /// <returns>用于关闭当前代码块的作用域。</returns>
    public IDisposable Block(string? prefix = null, string? suffix = null)
    {
        WriteBlockStart(prefix);
        return new BlockScope(this, suffix);
    }

    private void WriteBlockStart(string? prefix)
    {
        var header = prefix + _blockStart;
        if (header.Length > 0)
            AppendLine(header);
    }

    private void WriteBlockEnd(string? suffix)
    {
        var footer = _blockEnd + suffix;
        if (footer.Length > 0)
            AppendLine(footer);
    }

    /// <summary>
    /// 添加代码块
    /// </summary>
    public CodeBuilder CodeBlock(CodeRenderFragment? fragment, string? prefix = null, string? surfix = null)
    {
        WriteBlockStart(prefix);
        using (Indent)
        {
            fragment?.Invoke(this);
        }

        // Preserve partial output if the callback throws.
        WriteBlockEnd(surfix);
        return this;
    }

    /// <summary>
    /// 添加代码块
    /// </summary>
    public CodeBuilder CodeBlock(Action<CodeBuilder> action, string? prefix = null, string? surfix = null)
    {
        return CodeBlock(
            cb =>
            {
                action(cb);
                return cb;
            }, prefix, surfix);
    }

    /// <summary>
    /// Returns the generated code as a string
    /// </summary>
    /// <returns></returns>
    public override string ToString() => SB.ToString();

    #endregion

    #region 重载运算符

    /// <summary>
    /// Appends a line of code using the + operator
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="text"></param>
    /// <returns></returns>
    public static CodeBuilder operator +(CodeBuilder builder, string text)
    {
        return builder.AppendLine(text);
    }

    /// <summary>
    /// Appends a line of code using the &lt;&lt; operator
    /// </summary>
    public static CodeBuilder operator <<(CodeBuilder builder, string text)
    {
        return builder.AppendLine(text);
    }

    /// <summary>
    /// Appends text without a newline using the &lt; operator
    /// </summary>
    public static CodeBuilder operator <(CodeBuilder builder, string text)
    {
        return builder.Append(text);
    }

    /// <summary>
    /// Paired &gt; operator required by C# — no-op, returns the builder unchanged
    /// </summary>
    public static CodeBuilder operator >(CodeBuilder builder, string text)
    {
        return builder;
    }

    #endregion
}
