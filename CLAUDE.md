# winPreview — 硬约束（HARD RULES）

本文件是本项目所有代码编写的**硬约束**，任何提交（包括 AI 生成）都须遵守。

## 1. Ponytail 懒梯子（每行代码都要爬）

写任何代码之前，按顺序停在第一级能站住的：

1. **这段代码该存在吗？** 臆测需求 → 跳过，一行注释说明。(YAGNI)
2. **本仓库里有了吗？** 工具类、类型、模式 → 复用，别重写。
3. **.NET 标准库能做？** 用标准库。
4. **Windows 平台原生能力？** 用原生 API，别引第三方。
5. **已安装的 NuGet 依赖能解决？** 用现有依赖，不为几行代码加新包。
6. **能一行写完？** 就一行。
7. **只有以上都不行时**，才写最少工作的代码。

## 2. 复用优先（少造轮子）

- 能用 NuGet 包解决的不手写。
- 能用 Windows API / COM 的不引第三方。
- 能用 .NET 内置类型的不造新轮子。
- **加新依赖前必须在 PR 里说明理由**。

### 批准依赖清单

| 包 | 用途 |
|---|---|
| Microsoft.WindowsAppSDK | WinUI 3 框架 |
| Microsoft.Web.WebView2 | 渲染 PDF / Markdown / Monaco |
| Markdig | Markdown → HTML |
| Microsoft.Extensions.DependencyInjection | 服务注册 |
| Microsoft.Extensions.Logging | 日志 |
| Vanara.PInvoke.Shell32 | Shell_NotifyIcon P/Invoke |
| Vanara.PInvoke.User32 | RegisterHotKey P/Invoke |
| xunit + Moq | 测试 |

## 3. 精简代码

- **删除优于添加**。
- **无聊优于巧妙**。
- **最少文件**。
- **最短工作 diff 赢**——但前提是真正理解问题。
- 解释文字超过代码 → 删解释。

## 4. 重复必须抽象

- **改一个地方就要改全部**的代码 = 没抽象。
- 同类逻辑出现 **2 次以上** 必须抽象。
- **一个实现不建接口**，**一个产品不建工厂**，**不变的值不建配置**。

## 5. 安全与边界不能懒

以下**绝不简化**：
- 信任边界的输入校验
- 防数据丢失的错误处理
- 安全措施（路径遍历、注入）
- 无障碍基础
- 用户明确要求的功能

## 6. 测试

- 纯逻辑必须有 **单元测试**。
- 非平凡逻辑留 **一个** 可运行自检。
- 测试框架：xunit。Mock：Moq。
- YAGNI 也适用于测试。

## 7. 提交规范

- **多 commit**，每个 commit 一个完整小步。
- commit message 格式：`<type>: <简述>`。

## 8. 语言与输出

- 代码注释、变量名、日志：**英文**。
- 用户-facing 字符串：**中文**。
- 输出格式：`[code] → skipped: [X], add when [Y].`

## 9. 项目结构

```
winPreview/
├── src/
│   ├── winPreview/            # WinUI 3 主程序
│   ├── winPreview.Core/       # 纯逻辑（可单元测试）
│   └── winPreview.sln
├── tests/
│   └── winPreview.Core.Tests/
├── CLAUDE.md
├── LICENSE
└── README.md
```

## 10. 故意简化的标记

```csharp
// ponytail: global lock, per-account locks if throughput matters
```
