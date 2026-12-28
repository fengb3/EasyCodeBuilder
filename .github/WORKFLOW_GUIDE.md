# EasyCodeBuilder 发版指南

两个工作流都使用 .NET 10 SDK。测试项目面向 `net10.0`，发布的库仍面向 `netstandard2.0`。

- [ci.yml](workflows/ci.yml) 在向 `main`、`master` 或 `develop` 推送代码或发起 PR 时运行。它在 Windows、Linux 和 macOS 上构建、测试并验证打包，另行检查 XML 文档警告。
- [nuget-publish.yml](workflows/nuget-publish.yml) 只从 `fengb3/EasyCodeBuilder` 的 `main` 分支发布。工作流先构建、测试并打包，推送到 NuGet 成功后再创建 Git 标签和 GitHub Release。

## 自动发布新版本

在 [EasyCodeBuilder.csproj](../EasyCodeBuilder/EasyCodeBuilder.csproj) 中更新 `<Version>`。当推送到 `main` 的提交包含版本变更时，工作流自动发布，无需提前打标签。

## 手动补发未发布的版本

迁移到 Trusted Publishing 后，先等新工作流合并到 `main`，再发起一次新运行。重跑迁移前的失败记录仍会使用旧的认证方式。

1. 在 [NuGet 包页面](https://www.nuget.org/packages/Fengb3.EasyCodeBuilder) 确认目标版本尚未发布。
2. 打开 [Actions 中的 NuGet 发布工作流](https://github.com/fengb3/EasyCodeBuilder/actions/workflows/nuget-publish.yml)，点击 **Run workflow**。
3. 选择 `main`，在 `version` 中填写与项目文件完全一致的版本号，例如 `0.1.9`。无需修改项目文件。
4. 点击 **Run workflow**。完成后核对 NuGet 版本、对应的 Git 标签（如 `v0.1.9`）和 [GitHub Release](https://github.com/fengb3/EasyCodeBuilder/releases)。

## Trusted Publishing 授权

只有 `publish` 任务拥有 `id-token: write` 权限。它在推包前通过 `NuGet/login` 使用 GitHub OIDC 获取临时凭据，无需在 GitHub Secrets 中保存 NuGet API 密钥。可在 [NuGet Trusted Publishing](https://www.nuget.org/account/trustedpublishing) 核对策略。

| 字段 | 设置 |
| --- | --- |
| Policy Name | `EasyCodeBuilder CI publish` |
| Package Owner 和策略创建人 | `fengb3` |
| CI/CD Provider | GitHub Actions |
| Repository Owner | `fengb3` |
| Repository | `EasyCodeBuilder` |
| Workflow File | `nuget-publish.yml` |
| Environment | 留空 |
| Scopes | 仅 `Push only new package versions` |
| Glob Patterns and Packages | `Fengb3.EasyCodeBuilder` |

## 部分失败时如何恢复

- 登录失败时，检查策略是否为 `Active`、`NuGet/login` 的 `user` 是否为策略创建人，以及仓库和工作流文件名是否与上表一致。
- 推包中断时，先检查主包和符号包各自的上传结果。主包已发布时不要重新推送同一版本。工作流遇到版本冲突会停止，避免给来源不明的包打标签。
- 如果推包成功但 GitHub Release 创建失败，在原运行中只重试失败的任务。已有标签必须指向该次运行的提交。
