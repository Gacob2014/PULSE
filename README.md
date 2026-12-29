# PULSE 1.01 — Razer Blade 风格轻量系统监控面板

常驻桌面的 Windows 系统监控小程序：黑灰金属底板、Razer 绿点缀、双环仪表与 60 秒趋势图，实时显示 CPU / GPU 占用与功耗、内存 / 显存、温度、风扇、FPS 与电池电量。

- 单文件绿色版：`PulseMonitor-1.01.exe`（约 205.5 KB，x64，无需安装、不联网、不写系统目录）
- 纯 C# + WPF（.NET Framework 4.8）自绘；`PULSE` 标识字使用 Agency FB，数字使用 Bahnschrift；程序图标与面板左上角仪表 Logo 同源
- 版本号写入 exe 文件属性，Windows 资源管理器属性 → 详细信息可直接查看

## 下载

- 可执行文件 `PulseMonitor-1.01.exe`（单文件绿色版，x64，约 205.5 KB，免安装、无需 .NET 运行时）见 [Releases](../../releases/latest)。
- 源码、预览截图、程序图标与捐助收款码都在本仓库中。

## 捐助支持

如果这些软件对你有帮助，欢迎自愿扫码打赏，请作者喝杯咖啡。打赏完全出于自愿，不影响软件的使用，也不改变本项目的许可条款。

| 微信赞赏 | 支付宝 |
| :---: | :---: |
| <img src="assets/donate/wechat.png" width="240" alt="微信赞赏码"> | <img src="assets/donate/alipay.png" width="240" alt="支付宝收款码"> |
| 微信扫一扫 | 支付宝扫一扫 |

## 预览

主面板（60 秒真实趋势，Razer 绿；应用常驻置顶，底栏 `战术模式` / `AUTO H` / `穿透模式` 三个文字开关，右侧 FPS 读数）：

![PULSE 主面板](preview.png)

设置窗口（从托盘菜单打开；348 px 宽：9 个主题色、2 条滑杆、4×2 监视内容、2×2 窗口行为含 自动隐藏 / 穿透模式 / 开机自启动 / 战术模式，右上角一键切换中 / 英文）：

![PULSE 设置窗口](preview-settings.png)

战术模式（纯正红最高饱和度的紧凑数字面板，背景与模块底板完全不可见，只保留各项读数；标题栏提供 `战/Tac` / `AH` / `穿/Th` 三个简化开关）：

![PULSE 战术模式](preview-tactical.png)

吸顶模式（宽度按可见项目自动收缩、统一两行栅格对齐、固定槽位 + 分组间距、无模块底板、无 PULSE 字样与风扇：CPU / GPU / FPS 统一 24 px 粗体与大号数字基线，标签统一 8.6 px、内存百分比 10.5 px、功耗 / 温度 / 电池读数 15.75 px SemiBold，内存 / 显存为能量格图形，右侧依次为 `战术模式` / `AUTO H` / `穿透模式` / 关闭）及其对应的战术模式：

![PULSE 吸顶模式](preview-topdock.png)

![PULSE 吸顶战术模式](preview-topdock-tactical.png)

英文界面：

![PULSE English UI](preview-english.png)

自动隐藏会把面板整体滑出屏幕边缘，并在边缘留下更窄的发光把手（侧边 16 DIP 宽，吸顶时为 72×16 DIP 的顶部横把），鼠标悬停把手即滑回展开。

## 快速开始

1. 双击 `PulseMonitor-1.01.exe`，面板默认出现在主屏右上角（始终置顶、自动隐藏关）。
2. 按住标题栏拖动面板；靠近屏幕四边会磁吸对齐，松手后记住位置与左右停靠方向。把面板拖到屏幕顶端且不触碰左右边缘会激活**吸顶模式**（横向数据条，拖到顶端居中附近会自动吸附屏幕正中），拖离顶端即恢复竖版。位置、主题、开关状态自动保存到同目录的 `PulseMonitor.cfg`。
3. 底栏左侧：**`战术模式`**（战术模式，亮起=开）、**`AUTO H`**（自动隐藏，亮起=开）、**`穿透模式`**（鼠标穿透，亮起=开）；右侧：**FPS** 读数。紧凑战术标题栏使用简化开关 `战` / `AH` / `穿`（英文 `Tac` / `AH` / `Th`），吸顶条提供完整的 `战术模式` / `AUTO H` / `穿透模式`。开启穿透后，主面板底栏按钮不响应鼠标，需从托盘菜单或设置窗口关闭。已开启的 `战术模式` / `AUTO H` 悬停会提示 `返回正常模式` / `停用自动隐藏`。
4. 标题栏右侧：电池（有电池时显示）与关闭按钮 ×（最小化到托盘）。
5. 右键点击托盘图标：显示面板 / 自动隐藏 / **穿透模式** / **自动启动** / **设置…** / 退出 PULSE（菜单随界面语言切换）。`自动启动` 勾选后每次登录 Windows 自动运行当前 exe，再次点击取消。左键单击托盘图标恢复面板。穿透模式开启后始终完全穿透鼠标（任何透明度下点击都直接落到下方窗口，自身不响应、也不拦截下方点击），同时联动取消自动隐藏；需要关闭时从托盘菜单或设置窗口再次点击「穿透模式」。有其它程序全屏（游戏 / 视频等）时 PULSE 会自动临时进入穿透模式并保持置顶，全屏退出后自动还原。
6. 再次双击 exe 只会唤起已有实例（单实例）。

> 首次运行不生成配置文件；改动任意选项后才会写出 `PulseMonitor.cfg`，删除该文件即可恢复默认。

## 功能与交互

| 项目 | 说明 |
| --- | --- |
| CPU 占用 | `GetSystemTimes` 差值，左侧圆环仪表；型号显示在占用率下方，右上角为实时功耗 |
| CPU 功耗 | Intel RAPL `Energy Meter` 计数器（`RAPL_Package0_PKG`，毫瓦换算为瓦），普通权限可用；无此计数器时显示 `--` |
| CPU 温度 / 风扇 | Razer EC HID（仅 Razer Blade 笔记本有效，风扇为 RPM）；台式机普通权限读不到时显示 `--` |
| GPU 占用 / 功耗 / 温度 / 显存 | NVIDIA NVML（`nvml.dll`），右环为占用率，型号在环内，右上角为实时功耗 |
| GPU 风扇 | NVML `nvmlDeviceGetFanSpeed`，以百分比显示；非 NVIDIA 时退回 Razer EC（RPM） |
| 内存 | `GlobalMemoryStatusEx`，分段条显示已用 / 总量 |
| 显存 | NVML，显示已用 / 总量；关闭 GPU 监视时该列自动隐藏 |
| 实时 FPS | DXGI Desktop Duplication 统计主屏每秒实际呈现帧数；读取线程仅在面板可见且开启 FPS 时运行 |
| 电池 | `GetSystemPowerStatus`；台式机无电池时该区域自动隐藏 |
| 实时负载趋势 | 最近 60 秒 CPU（绿色填充 + 辉线）与 GPU（银色细线）；三条水平参考线为 0.6 px 细线，透明度跟随「模块不透明度」；关闭的系列不绘制 |
| 主题色 | 9 个预设：Razer Green `#44D62C`、Synapse Cyan `#16D9FF`、Blade Blue `#3D7BFF`、Hyper Magenta `#FF2E88`、Chroma Violet `#9B5CFF`、Forge Orange `#FF6B2C`、Solar Amber `#FFB020`、Acid Yellow `#D8F02A`、Frost White `#E8EFF2`；也可拖动彩虹色相条自定义 |
| 背景不透明度 | 设置第一条滑杆，0%–100%（滚轮微调 ±2%）；控制窗口底板、光晕、边框与投影的浓淡，0% 时背景完全隐藏（自动隐藏把手背景固定为 80%，不受此滑杆影响） |
| 模块不透明度 | 设置第二条滑杆，0%–100%；控制 CPU / GPU / 内存 / 趋势图等卡片底板的透明度，同时带动仪表刻度、底轨、内存分段槽孔（表底）与趋势图三条水平参考线一起淡出；文字、符号、值弧与数据始终 100% 不透明；表底明度固定且暗于图标灰 |
| 战术模式 | 设置「窗口行为」2×2 阵列、主面板底栏、紧凑战术标题或吸顶条上的开关（任一处切换全局生效）：切换为约 188×183 DIP 的紧凑纯红数字读数窗（正红 `#FF0000`，无仪表、无图表、无卡片底板），背景、投影完全不可见，只显示 `PULSE`、`战术模式` / `AUTO H` / 关闭与各项参数的数字；同监视开关联动。吸顶状态下切换为横向纯红透明数字条。设置窗口「窗口行为」文字固定中性色、不会被染红；状态写入配置，退出后恢复进入前的透明度与布局 |
| 穿透模式 | 托盘菜单、设置窗口「窗口行为」、主面板底栏以及吸顶条上的 `穿透模式` 文字按钮均可开关（配置键 `ignoremouse`）。开启后强制置顶、联动取消自动隐藏，并始终是纯穿透：`WS_EX_TRANSPARENT | WS_EX_NOACTIVATE` + `WM_NCHITTEST → HTTRANSPARENT`，无论背景透明度、普通 / 战术 / 吸顶布局，所有鼠标输入都交给下方窗口；开启后主面板自身无法再点，退出只能通过托盘菜单或设置窗口。前台出现其它程序的全屏窗口时自动临时进入穿透模式（不写入手动配置），退出全屏后还原手动状态与自动隐藏 |
| 吸顶模式 | 把面板拖到屏幕顶端且左右边缘都不贴边时自动激活；界面变为按可见项目动态定宽的横向数据条（全项含电池约 689 DIP，无电池台式机约 645 DIP）并吸附顶端（顶部两角直角），条高固定 51 DIP，无 PULSE 字样、无模块底板、不显示风扇：CPU / GPU 占用率用大号粗体右对齐显示、右侧上下排列 `CPU` / `GPU` 与实时功耗，内存 / 显存是 8 格能量格图形（同一组紧凑间距），温度与电池为小号读数，`FPS` 标题固定并使用大号粗体数值。固定槽位：CPU / GPU 88 DIP（52 + 4 + 32）、内存 / 显存 58 DIP、温度 54 DIP、FPS 44 DIP、电池 28 DIP；分组间距：RAM↔VRAM 8 DIP、CPU↔GPU 12 DIP、其余组间与数据↔按钮 16 DIP。关闭监视项时对应槽位与间距一并回收并保持居中，条高不变；右侧依次为 `战术模式` / `AUTO H` / `穿透模式` / 关闭，统一 7 DIP 间距并垂直居中对齐；拖离顶端或拖到左右边缘恢复竖版；状态保存为 `topdock` |
| 语言 | 设置窗口右上角 `EN / 中` 一键切换中英文，主面板、紧凑战术读数、吸顶条、设置窗口、托盘菜单同步更新并记住选择（吸顶条 `FPS` 标题固定不变） |
| 监视内容开关 | 设置窗口 4×2 单词开关（CPU / GPU / 内存 / 显存 / 温度 / 风扇 / 帧率 / 电池）；关掉 CPU 或 GPU 时对应卡片、吸顶块、战术数字行与趋势线隐藏；关掉温度 / 风扇时对应列隐藏；关掉帧率时停止采样线程并隐藏读数。吸顶条不显示风扇，关闭风扇只影响主面板与战术读数；吸顶条中被关闭的监视项会连同槽位与间距一起收起，横条自动变窄并保持居中 |
| 置顶 | 始终置顶：面板启动即置顶，无需手动开关 |
| 自动隐藏 | 底栏 `AUTO H` 文字开关；鼠标离开约 0.8 秒后整个窗口向最近的左右屏幕边缘（吸顶时向上）滑出屏幕外，并显示发光点把手（侧边 16×96 DIP，吸顶为 72×16 DIP 顶部横把且上沿直角，均为三个光点）；把手底板固定为 80% 不透明度（光点与边框仍不透明）；悬停把手、托盘点按或打开设置都会从屏幕外滑回展开；折叠或最小化到托盘时暂停 FPS 采样并修剪工作集；手动开启穿透模式时会联动取消自动隐藏（全屏自动穿透临时取消，退出后还原） |
| 拖动与吸附 | 正常模式下面板内除 `战术模式` / `AUTO H` / `穿透模式` / 关闭等可点击按钮外，任意位置（标题栏、仪表、数值、卡片、趋势图、底栏空白）都可拖动窗口；紧凑战术面板任意空白处、吸顶数据条空白处也可拖动；距工作区边缘 22 DIP 内吸附并硬性限制在工作区内；设置对话框仍与主面板 / 屏幕边磁吸对齐 |
| 投影 | 主面板四周的柔和投影由纯矢量多层圆角阴影绘制（不依赖 GPU 着色器），浓淡随背景不透明度变化；战术模式下完全隐藏（紧凑读数窗无透明边距） |
| 型号显示 | CPU / GPU 清洗后的完整型号显示在环形仪表占用率下方；一行超出内圆弧可用宽度时自动分两行，并逐行按圆内弦宽缩放，避免压到弧线 |
| 托盘悬停提示 | 鼠标停留托盘图标时由 Windows 通知区域绘制原生悬停提示：第一行 `CPU 占用% 温度`，第二行 `GPU 占用% 温度`，百分号与温度之间空一格；系统自动处理深浅色主题、DPI 及任务栏 / 隐藏图标弹出区的避让；温度随监视开关显示，读不到时显示 `--` |
| 全屏置顶 / 自动穿透 | 800 ms 周期以 `HWND_TOPMOST` + `SWP_NOACTIVATE` 重申置顶，不抢焦点，让面板保持覆盖无边框 / 窗口化全屏游戏；同一周期检测前台全屏窗口（覆盖整块显示器且非桌面 / 任务栏 / 本进程），自动临时启用穿透模式并展开面板，退出全屏后还原原手动穿透与自动隐藏状态 |
| 开机自启动 | 写入 / 删除 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下的 `PulseMonitor` 值，带 `--autostart` 参数静默启动 |
| 最小化 / 关闭 | × 按钮 = 隐藏到托盘；退出只通过托盘菜单“退出 PULSE”，退出与设置变化都会保存配置 |
| 高分屏 | 按窗口所在显示器的工作区与 DPI 定位，支持多显示器 |

## 数据来源与适用范围

- **CPU 占用 / 内存 / 电池**：Win32 API，所有 Windows 机器可用。
- **CPU 功耗**：Windows `Energy Meter` 性能计数器（Intel RAPL，AMD 上为对应接口）。普通权限即可读取；如果系统没有该计数器则显示 `--`。
- **GPU 占用、温度、风扇百分比、功耗、显存**：调用系统目录的 NVIDIA `nvml.dll`，普通权限可用。仅 NVIDIA 显卡；非 NVIDIA 机器上 GPU 区域显示 `--`，其余功能不受影响。
- **CPU 温度、CPU 风扇转速（RPM）**：仅 Razer 笔记本 EC HID（PID `0x02E0`，report 长度 91）。
  - **台式机为什么是 `--`**：台式机 CPU 温度来自主板 SMBus / EC / ACPI 热区，Windows 普通权限不开放这些接口。实测本机（Lenovo 台式机，i7-10700F）中 `MSAcpi_ThermalZoneTemperature` 与 Lenovo WMI 硬件传感器类均返回“拒绝访问”，只有管理员权限才能调用，且不同厂商 WMI 的传感器编号没有公开标准。程序选择不安装内核驱动、不提权、不猜测编号、不伪造数据。
  - 台式机 GPU 风扇不需要主板接口：NVIDIA 驱动直接通过 NVML 提供风扇占空比（本机 RTX 2060 实测 33%–34%）。
- **FPS**：统计的是 Windows 主桌面“每秒呈现帧数”（DXGI Desktop Duplication 的 `AccumulatedFrames`），适合观察窗口化 / 无边框游戏、视频、桌面动画的实时帧率；桌面完全静止时显示 `0`，独占全屏游戏（绕过桌面合成）通常不计入。真正的逐游戏 FPS（如 RTSS / PresentMon）需要管理员级 ETW 或注入，本项目不采用。
- 面板本身为纯本地程序：无网络请求、无遥测、不收集任何数据。

## 资源占用

界面全部为静态矢量、每秒刷新一次；并做了两项针对性优化：

- **工作集修剪**：在启动数秒后、折叠到边缘、最小化到托盘、关闭设置窗口，以及每约 5 分钟调用一次 `EmptyWorkingSet`，把闲置页面交还系统。
- **按需采样**：FPS 线程只在面板可见且启用 FPS 时运行；折叠到把手或最小化到托盘时自动暂停；关闭某个监视开关后对应的采集（NVML / RAPL / 内存 / 电池）直接跳过。

本机实测（台式机 i7-10700F + RTX 2060 + 31.7 GB，2560×1440 @100%，Win11 Pro 26300，面板可见、FPS 开启）：

| 指标 | 实测值 |
| --- | --- |
| 稳态 CPU | 约 3%–4% 单核（约整机 16 线程的 0.2% 左右，含 FPS 桌面复制与投影重绘） |
| 工作集（修剪后） | 约 14–29 MB（系统按需回填） |
| 私有提交 | 约 132–138 MB（.NET / WPF 运行时与字体映射，属正常水平） |
| exe 体积 | 约 205.5 KB（图标外不嵌入多余资源） |

> 工作集是“当前物理内存中的部分”，被修剪后系统会在下次需要时自动换入，所以任务管理器里可能看到几 MB 到三十 MB 的波动。

## 配置文件

位置：`PulseMonitor-1.01.exe` 同目录的 `PulseMonitor.cfg`；若目录不可写则回退到 `%APPDATA%\PulseMonitor\PulseMonitor.cfg`。纯文本 `key=value`：

```ini
accent=#44D62C
hue=107
topmost=1
autohide=0
autostart=0
left=1376.67
top=16
dock=right
opacity=0.94
cardopacity=0.94
tactical=0
english=0
ignoremouse=0
topdock=0
showcpu=1
showgpu=1
showtemp=1
showfan=1
showram=1
showvram=1
showfps=1
showbattery=1
```

`opacity`（背景）与 `cardopacity`（模块）范围均为 0–1；`tactical` / `english` / `ignoremouse` / `topdock` 为 0 或 1；`dock` 为 `left` / `right`；`showvram` 仅在 `showgpu=1` 时生效。`topmost` 固定为 `1`（始终置顶）；`ignoremouse` 代表手动「穿透模式」状态（全屏自动穿透不会改写该键）。删除该文件即可恢复默认。

## 命令行参数

| 参数 | 作用 |
| --- | --- |
| `--autostart` | 由开机自启动拉起时使用：不抢焦点 |
| `--snapshot <png>` | 离屏渲染一张 2× 面板快照后退出，不写配置、不建托盘 |
| `--snapshot-dialog <png>` | 配合 `--snapshot --open-settings`：同时输出设置窗口快照 |
| `--snapshot-delay <ms>` | 配合 `--snapshot`：延迟采集后再截图（500–120000），例如 `64000` 可等趋势图填满 60 秒 |
| `--open-settings` | 启动后直接打开设置窗口；配合 `--snapshot` 时快照会包含设置窗口 |
| `--accent #RRGGBB` | 配合 `--snapshot`：指定快照主题色 |
| `--opacity 0–1` | 指定本次运行的背景不透明度（主要用于生成预览图） |
| `--card-opacity 0–1` | 指定本次运行的模块不透明度 |
| `--topdock` | 以吸顶（横向数据条）布局运行；配合 `--snapshot` 可生成吸顶预览图 |
| `--tactical` | 以战术模式（紧凑纯红数字界面，背景透明）运行；配合 `--snapshot` 生成快照 |
| `--english` | 配合 `--snapshot`：以英文界面生成快照 |

示例：`PulseMonitor-1.01.exe --snapshot preview.png --accent #44D62C --opacity 1 --card-opacity 0.94 --snapshot-delay 7000`

## 从源码构建

无需 Visual Studio 或 .NET SDK，只要 Windows 自带的 .NET Framework 4.x 编译器：

```powershell
# 在项目根目录执行，生成 PulseMonitor-1.01.exe
& .\build.ps1

# 可选：重新生成多尺寸图标（9 帧 ICO）与图标预览图
& .\tools\make-icon.ps1
```

`build.ps1` 调用 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`，参数为 `/target:winexe /platform:x64 /optimize+ /codepage:65001 /win32icon:assets\PulseMonitor.ico /win32manifest:src\app.manifest`；托盘悬停使用系统原生 `NotifyIcon.Text`，构建无需引用 `UIAutomationClient.dll` / `UIAutomationTypes.dll`。当前输出为 `PulseMonitor-1.01.exe`（约 205.5 KB），程序集 / 文件版本 `1.01` 写在程序集属性里。

## 目录结构

> 仓库内保留源码与素材；以下为完整发行目录的布局，编译产物（exe）通过 Releases 下载。

```
PulseMonitor-1.01.exe   绿色版主程序（约 205.5 KB，1.01）
PulseMonitor.cfg          运行后自动生成的配置（改动选项后才出现）
preview.png               主面板预览图（真实数据 + 负载曲线）
preview-settings.png      设置窗口预览图
preview-tactical.png      紧凑战术模式预览图
preview-topdock.png       吸顶模式预览图
preview-topdock-tactical.png  吸顶战术模式预览图
preview-english.png       英文界面预览图
build.ps1                 一键编译脚本
src\
  Program.cs              入口、命令行参数、单实例
  MainWindow.cs           主窗口：竖版 / 吸顶 / 战术三套布局、采样、透明度、拖拽吸附、滑出隐藏、穿透模式、全屏自动穿透、托盘联动
  SettingsWindow.cs       独立设置窗口：9 主题色、2 条滑杆、4×2 监视内容、2×2 窗口行为、战术模式、中英文切换
  Loc.cs                  中 / 英文本字典
  EdgeHandleWindow.cs     自动隐藏时的屏幕边缘发光把手（侧边窄把手 / 顶部横把手）
  Controls.cs             自绘控件：仪表 Logo、双环仪表（型号自动换行）、分段 / 能量格条、趋势图、战术模式 / AUTO H 文字开关、投影层、色相条等
  FpsReader.cs            DXGI Desktop Duplication 桌面帧率读取
  Sensors.cs              传感器读取（系统时间/内存/电源、RAPL、NVML、Razer HID、FPS 线程）
  Settings.cs             主题与配置存取、监视项、开机自启动
  TrayIcon.cs             系统托盘图标、深色右键菜单与原生悬停提示（CPU / GPU 占用 + 温度）
  Native.cs               Win32 P/Invoke 与工作集修剪
  app.manifest            asInvoker + 系统 DPI 感知 + Win10/11 兼容声明
assets\
  PulseMonitor.ico        多尺寸应用图标（仪表盘）
  icon-preview.png        256px 图标预览
tools\
  make-icon.ps1           图标与预览图生成脚本
assets\donate\
  wechat.png              微信赞赏码
  alipay.png              支付宝收款码
LICENSE                   版权与许可说明
```

## 已知限制

- 台式机普通权限下无法读取 CPU 温度与 CPU 风扇转速，界面显示 `--`（需管理员权限的厂商 WMI / 驱动）；GPU 温度、风扇百分比、功耗通过 NVML 正常读取。
- GPU 指标依赖 NVIDIA NVML；AMD / Intel 显卡不显示。
- 实时 FPS 为主桌面呈现帧率，不覆盖独占全屏游戏。
- 全屏游戏置顶针对 DWM 合成路径的无边框 / 窗口化全屏应用：通过周期重申 `HWND_TOPMOST` 保持可见且不抢焦点。采用独占全屏（Exclusive Fullscreen，直接接管显示输出、绕过桌面合成）的游戏由系统层面隔离其它窗口，普通 Win32 窗口无法覆盖，遇到时请把游戏切到「无边框全屏 / 窗口化全屏」；无边框全屏同样会被全屏检测识别并自动启用穿透模式。
- 穿透模式为纯鼠标穿透（`WS_EX_TRANSPARENT` + `HTTRANSPARENT`）；若想操作面板，请先通过托盘菜单或设置窗口关闭穿透模式。
- 全屏自动穿透每 800 ms 检测一次前台窗口，要求窗口覆盖所在显示器的完整区域（含任务栏）；仅最大化到工作区（不覆盖任务栏）的普通窗口不会触发。
- 吸顶模式仅在松手时判定：必须靠近屏幕顶端且左右两边都不贴边；拖到顶部两角仍是普通竖版贴角。
- 自动隐藏把手的停靠边由面板所在半屏决定（左半屏贴左缘，右半屏贴右缘），吸顶模式固定向上滑出并停在顶部中央附近。
- 不提供硬件超频、风扇曲线调节等写入类控制，全部为只读监视。
- 仅支持 64 位 Windows 10 / 11。

---

*PULSE 为独立编写的本地工具，仪表盘标记为原创图形，与 Razer 官方无关联；Razer、Razer Blade 为其各自权利人的商标。*

---

## 版权与许可

© 2026 **Gacob2014**. 保留所有权利（All rights reserved）。本仓库中的源代码、可执行文件、图标、文档与截图均为作者原创作品，未经书面许可不得复制、分发、修改或用于商业用途。详见 [LICENSE](LICENSE)。
