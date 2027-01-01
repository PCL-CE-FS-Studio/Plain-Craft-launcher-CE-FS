**简体中文** | [English](README-EN.md) | [繁體中文](README-ZH_TW.md)

<div align="center">

<img src="Plain Craft Launcher 2/Images/icon.ico" alt="Logo" width="80" height="80">

# PCL CE FS

> **⚠️ 本项目基于 [PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE) 二次开发（基于 PCL CE 2.15.0 基线），非官方原版。请勿向官方仓库反馈本版本的问题！**

</div>

## 🌟 关于本版本

PCL CE FS 是基于 PCL CE 的社区修改版，在保留原版启动与下载功能的基础上，加入面向整合包 / 模组开发者的 Git 克隆与 Gradle 构建工具。

## ✨ 新增特性

### 🧰 开发者工具

下载页新增「开发者工具」分组，包含两个页面：

- **Git 克隆**：输入仓库地址即可一键拉取到本地，支持 HTTPS 与 SSH；出错时给出中文 / 英文修复提示（如 Git 权限问题）。SSH 克隆需先在「设置 → Git 与 SSH」中开启并生成密钥。
- **Gradle 构建**：选中整合包 / 模组项目根目录即可一键构建，无需手动敲命令。

### 🔨 Gradle 构建

- 自动挑选与目标 Gradle 版本兼容的 JDK（优先 21）
- 优先使用项目自带的 Gradle Wrapper；指定版本时按需下载对应 Gradle
- 可开启国内 Maven 镜像（阿里云 / 华为云），缓解国外源不可达问题
- 内置 MC 版本 / JDK / Gradle / 加载器对照表
- 实时日志、心跳提示、15 分钟静默超时、失败关键摘要
- 支持中途取消构建；构建中退出启动器会弹出确认

### 🌐 其他

- 界面支持简体中文 / English（其余语言持续补齐）
- 自动更新已停用，不会被官方版本覆盖

## 💻 系统要求

- Windows
- [.NET 10 Desktop Runtime](https://get.dot.net/10)
- 发布包提供 x64 与 ARM64 版本

## 🔒 许可证

- `Plain Craft Launcher 2/` 使用 [自定义许可证](https://github.com/PCL-Community/PCL-CE/blob/dev/Plain%20Craft%20Launcher%202/LICENCE)
- `其余所有目录` 使用 [Apache License 2.0](https://github.com/PCL-Community/PCL-CE/blob/dev/LICENSE)
- **本定制版修改部分** 遵循上述开源协议发布。

## 🔗 相关链接

- 🏠 **原版仓库**：[PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE)
- 📦 **本版本下载**：[GitHub Releases](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases) · [Gitee Releases](https://gitee.com/tangbaoer141213/PCL-CE-FS-laun/releases)
- 🐛 **问题反馈**：[GitHub Issues](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/issues)
- 💬 **讨论**：[GitHub Discussions](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/discussions)
- 📖 **贡献指南**：[CONTRIBUTING.md](CONTRIBUTING.md)

---

*基于 PCL CE 2.15.0 基线。维护者：Zoya 与 PCL CE FS 贡献者。*
