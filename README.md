# ResultScreenshot

基于 MelonLoader 的 maimai DX 单曲结算截图 Mod。默认按 **外圈 5 号键** 截图，仅保存到本地。

**已测试版本：** SDGB 1.60、SDEZ 1.70。其他版本尚未验证。

## 安装与使用

将 `ResultScreenshot.dll` 放入游戏目录的 `Mods` 文件夹。首次启动会生成 `UserData/ResultScreenshot.cfg`，修改后重启游戏生效。

每位玩家每首歌可截一次。`Screenshots` 目录下按时间和机位（`P1` / `P2`）保存同一帧的两张 PNG，均不含截图按钮和提示：

- `*_with_frame.png`：带上框，1080 × 1920。
- `*_no_frame.png`：仅主画面，1080 × 1080。

## 配置

```toml
[ResultScreenshot]
Mode = "Manual"

[ResultScreenshot_LocalSave]
Enabled = true
AutoDelete = false
RetentionDays = 7

[ResultScreenshot_HttpUpload]
Enabled = false
ServerUrl = ""
TimeoutSeconds = 10
```

- `Manual`：截图按钮随「跳过」出现，只接受外圈 5 号键。按下后按钮消失，完成后提示成功或失败。
- `Auto`：结算演出结束时自动截图，无按钮、无提示。
- `Off`：关闭截图。

本地保存和上传分别由各自的 `Enabled` 控制，可单独开启或同时开启，都关闭则不截图。**切换到 `Auto` 不会改变保存方式。**

**本地自动清理（默认关闭）**：将 `AutoDelete` 设为 `true`，用 `RetentionDays` 指定保留天数（默认 7 天，小于 1 不清理）。启用截图和本地保存时，游戏启动后及每隔 24 小时在后台检查一次，按最后修改时间删除过期截图。只处理 `Screenshots` 目录下符合本 Mod 命名格式的 PNG，不扫描子目录，不影响服务器文件。

## HTTP 上传

将 `ResultScreenshot_HttpUpload` 下的 `Enabled` 设为 `true`，并填写完整的 `ServerUrl`。上传包含玩家 ID 和截图，请使用可信的 HTTPS 接口，并在自动上传前告知玩家。

每次截图发送一个 `POST`（`application/json`），返回 `2xx` 即成功。超时范围 2～60 秒，不自动重试。同时保存和上传时，手动模式下两项都成功才提示成功。上传失败仍保留本地文件。错误见 `MelonLoader/Latest.log`。

<details>
<summary>查看请求体示例和字段说明</summary>

```json
{
  "userId": 0,
  "time": 1795900000,
  "track": 1,
  "playSide": 1,
  "musicId": 11956,
  "difficulty": 3,
  "data": "<带上框 PNG 的 Base64>",
  "dataNoFrame": "<无上框 PNG 的 Base64>"
}
```

`userId` 为无符号 64 位整数，游客或试玩为 `0`。`time` 为 Unix 秒，`track` 从 1 开始，`playSide` 为 1 或 2，宴谱的 `difficulty` 为 10。
</details>

## 构建

安装 .NET SDK（8 或更高版本），在仓库根目录运行以下命令。首次构建需联网还原依赖，无需安装游戏或手动准备 DLL。

```sh
dotnet build -c Release
```

构建完成后，只需将 `bin/ResultScreenshot.dll` 放入游戏的 `Mods` 目录。**不要复制 `obj` 下的 DLL，也不要用它们替换游戏文件。**

Windows 下也可运行 `.\build.ps1`。如需直接使用已安装游戏的 DLL 编译，可选用 `.\build.ps1 -GameDir '<游戏目录>'`。

默认使用**接口声明方式**构建：编译时引用 [`refs/`](refs/) 中的声明，运行时调用游戏 DLL 中的实现。
