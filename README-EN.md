[简体中文](README.md) | **English** | [繁體中文](README-ZH_TW.md)

<div align="center">

<img src="Plain Craft Launcher 2/Images/icon.ico" alt="Logo" width="80" height="80">

# PCL CE FS

> **⚠️ This is a community fork of [PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE) (based on the PCL CE 2.15.0 baseline), not an official build. Please do not report issues with this fork to the upstream repository!**

</div>

## 🌟 About

PCL CE FS is a community edition based on PCL CE. It keeps the original launcher and download features and adds Git clone and Gradle build tools for modpack / mod developers.

## ✨ Added Features

### 🧰 Developer Tools

A new "Developer Tools" group has been added to the Download page, containing two pages:

- **Git Clone**: enter a repository URL to clone it to a local folder in one click, with HTTPS and SSH support; failures show localized hints (e.g. Git permission issues). SSH cloning must first be enabled, and a key generated, in Settings → Git and SSH.
- **Gradle Build**: select a modpack / mod project root folder to build it in one click, with no manual commands.

### 🔨 Gradle Build

- Automatically picks a JDK compatible with the target Gradle version (prefers JDK 21)
- Prefers the project's own Gradle Wrapper; downloads the selected Gradle version on demand
- Optional mainland-China Maven mirrors (Alibaba Cloud / Huawei Cloud) to work around unreachable overseas repositories
- Built-in MC version / JDK / Gradle / loader reference table
- Live log, heartbeat hints, 15-minute silence timeout, and a key failure summary
- Supports cancelling a build mid-way; exiting the launcher during a build asks for confirmation

### 🌐 Other

- UI available in Simplified Chinese / English (other languages are being added)
- Auto-update is disabled, so the launcher will not be overwritten by official updates

## 💻 Requirements

- Windows
- [.NET 10 Desktop Runtime](https://get.dot.net/10)
- Builds are provided for x64 and ARM64

## 🔒 License

- `Plain Craft Launcher 2/` uses the [Custom License](https://github.com/PCL-Community/PCL-CE/blob/dev/Plain%20Craft%20Launcher%202/LICENCE)
- `All other directories` use [Apache License 2.0](https://github.com/PCL-Community/PCL-CE/blob/dev/LICENSE)
- Modifications made in this fork are released under the licenses above.

## 🔗 Links

- 🏠 **Upstream repository**: [PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE)
- 📦 **Download**: [GitHub Releases](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases) · [Gitee Releases](https://gitee.com/tangbaoer141213/PCL-CE-FS-laun/releases)
- 🐛 **Issues**: [GitHub Issues](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/issues)
- 💬 **Discussions**: [GitHub Discussions](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/discussions)
- 📖 **Contributing**: [CONTRIBUTING.md](CONTRIBUTING.md)

---

*Based on the PCL CE 2.15.0 baseline. Maintained by Zoya and PCL CE FS contributors.*
