[简体中文](README.md) | [English](README-EN.md) | **繁體中文**

<div align="center">

<img src="Plain Craft Launcher 2/Images/icon.ico" alt="Logo" width="80" height="80">

# PCL CE FS

> **⚠️ 本專案基於 [PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE) 二次開發（基於 PCL CE 2.15.0 基線），非官方原版。請勿向官方儲存庫回饋本版本的問題！**

</div>

## 🌟 關於本版本

PCL CE FS 是基於 PCL CE 的社群修改版，在保留原版啟動與下載功能的基礎上，加入面向整合包 / 模組開發者的 Git 克隆與 Gradle 構建工具。

## ✨ 新增特性

### 🧰 開發者工具

下載頁新增「開發者工具」分組，包含兩個頁面：

- **Git 克隆**：輸入儲存庫位址即可一鍵拉取到本地，支援 HTTPS 與 SSH；出錯時給出中文 / 英文修復提示（如 Git 權限問題）。SSH 克隆需先在「設定 → Git 與 SSH」中開啟並產生金鑰。
- **Gradle 構建**：選取整合包 / 模組專案根目錄即可一鍵構建，無需手動輸入指令。

### 🔨 Gradle 構建

- 自動挑選與目標 Gradle 版本相容的 JDK（優先 21）
- 優先使用專案自帶的 Gradle Wrapper；指定版本時按需下載對應 Gradle
- 可開啟國內 Maven 鏡像（阿里雲 / 華為雲），緩解國外來源不可達問題
- 內建 MC 版本 / JDK / Gradle / 載入器對照表
- 即時日誌、心跳提示、15 分鐘靜默逾時、失敗關鍵摘要
- 支援中途取消構建；構建中退出啟動器會彈出確認

### 🌐 其他

- 介面支援簡體中文 / English（其餘語言持續補齊）
- 自動更新已停用，不會被官方版本覆蓋

## 💻 系統要求

- Windows
- [.NET 10 Desktop Runtime](https://get.dot.net/10)
- 發佈包提供 x64 與 ARM64 版本

## 🔒 授權條款

- `Plain Craft Launcher 2/` 使用 [自訂授權條款](https://github.com/PCL-Community/PCL-CE/blob/dev/Plain%20Craft%20Launcher%202/LICENCE)
- `其餘所有目錄` 使用 [Apache License 2.0](https://github.com/PCL-Community/PCL-CE/blob/dev/LICENSE)
- **本定製版修改部分** 遵循上述開源協議發佈。

## 🔗 相關連結

- 🏠 **原版儲存庫**：[PCL-Community/PCL-CE](https://github.com/PCL-Community/PCL-CE)
- 📦 **本版本下載**：[GitHub Releases](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases) · [Gitee Releases](https://gitee.com/tangbaoer141213/PCL-CE-FS-laun/releases)
- 🐛 **問題回饋**：[GitHub Issues](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/issues)
- 💬 **討論**：[GitHub Discussions](https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/discussions)
- 📖 **貢獻指南**：[CONTRIBUTING.md](CONTRIBUTING.md)

---

*基於 PCL CE 2.15.0 基線。維護者：Zoya 與 PCL CE FS 貢獻者。*
