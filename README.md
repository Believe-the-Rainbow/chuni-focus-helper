# ChuniFocusHelper

A tiny, single-purpose Windows helper: **hide the mouse cursor while a game window is focused,
and mute only that application's audio session when it is not focused.**

It was written for one person's own local setup and is published **only as a personal backup**
so the author can download it again after changing computers.

> **Read the disclaimer before using anything in this repository.**
> You are responsible for how you use it and for complying with the laws and terms that apply to you.

---

## Disclaimer / Legal notice

**1. No affiliation.**
This project is not affiliated with, authorised by, endorsed by, sponsored by, or in any way
connected to SEGA, SEGA Corporation, Wahlap Technology (华立科技), or any other developer,
publisher, distributor or rights holder of any game, music, character, or service. The author is
an individual hobbyist and has no relationship with any of them.

**2. Trademarks and copyright belong to their owners.**
CHUNITHM, SEGA, and all related titles, names, logos, characters, artwork, music, charts,
voices and other content are the property of their respective rights holders and are used here
only as plain textual references needed to describe what this utility does. No ownership of any
of that material is claimed, implied, or transferred by this repository.

**3. This repository contains none of that material.**
There is no game code, no game data, no artwork, no music, no chart, no patch, no key, no dump,
no link to any of the above, and no configuration belonging to any third party. The repository
contains exactly two things written by the author: a single C# source file and the executable
compiled from it, plus a build script and this documentation.

**4. What the program actually does (and does not do).**
It is a desktop utility. It reads the class name of the current foreground window, shows or
hides a small always-on-top window of its own, sets the cursor of its own window, and calls the
public Windows Core Audio API to mute or unmute an audio session that belongs to another process
on the same machine. It does not decrypt, unpack, hook, inject into, patch, modify, emulate, or
reverse-engineer any game or service; it does not touch network traffic; it does not read or
write any file of any other application.

**5. Not a circumvention tool and not for unauthorised use.**
Nothing here is intended to bypass any protection, licence check, authentication, copy control
or access restriction, and it must not be used for that. It does not grant access to anything.
If you do not already have the legal right to run the software you are using it alongside, this
utility is not for you and you must not use it.

**6. Personal use, no support, no warranty.**
This is a personal scratch build, shared for archival reasons. It is not a product, not a
service, not a recommendation, and not a reference implementation. There is no support, no
roadmap, no guarantee of correctness, and no promise that it works on your machine, your
Windows build, your display configuration, or your audio device. It is provided "AS IS",
without warranty of any kind, express or implied. To the maximum extent permitted by law the
author is not liable for any damage, data loss, hearing damage, hardware fault, account action,
or other consequence arising from its use or misuse.

**7. The author knows this is not the best possible approach.**
The author is fully aware that this script is limited, inelegant, and that other approaches —
including approaches the author has not used, evaluated, or even knows about — may be better,
safer, or more complete. This is a small self-made convenience tool, not a claim of good
engineering, and not a statement that other solutions are worse. Nothing here should be read as
an endorsement or criticism of any other project.

**8. Known defects and unfinished parts — stated openly.**
This is knowingly incomplete. See [Known limitations](#known-limitations--unfinished-parts).
It may hang, mis-detect the foreground window, fail to hide the cursor, fail to mute, leave audio
muted if the process is killed by another program, conflict with overlay or capture software,
or behave differently after a Windows update. It has not been code-signed, fuzz-tested,
reviewed by anyone else, or tested on more than a couple of machines.

**9. Privacy.**
The program keeps a plain-text log next to the executable. That log contains timestamps, process
IDs, window class names and window titles of whatever window happened to be in the foreground.
Window titles can contain personal information (document names, web page titles). Do not share
the log without checking it first.

**10. Takedown.**
If any rights holder believes this repository infringes their rights, open an issue and it will
be removed promptly and without argument.

**11. Scope of the licence.**
The MIT licence in this repository applies only to the author's own source code and to nothing
else. It grants no rights whatsoever to any third-party software, content, trademark or service.

---

## 免责声明（中文）

1. **无任何关联。** 本项目与世嘉（SEGA）、华立科技，
   以及任何游戏、音乐、角色或服务的开发商、发行商、代理方均**没有任何关系**，未获其授权、
   认可、赞助或支持。作者只是普通个人爱好者。
2. **版权归各自权利人所有。** CHUNITHM、SEGA 及相关的一切名称、标识、角色、美术、音乐、
   谱面、语音等内容，版权均属于各自权利人。本项目仅在必要范围内以文字形式提及这些名称，
   用于说明工具用途，**不主张任何权利**。
3. **仓库内不含任何上述内容。** 没有游戏程序、数据、美术、音乐、谱面、补丁、密钥、
   任何形式的转储文件，也不包含指向它们的链接。仓库里只有作者本人写的**一个 C# 源文件**
   及其编译产物，外加构建脚本和说明文档。
4. **程序实际行为。** 它只做四件事：读取当前前台窗口的类名、显示/隐藏自己的一个小窗口、
   设置自己窗口的光标、通过 Windows 公开的 Core Audio 接口把**本机上另一个进程的音频会话**
   静音或取消静音。它**不**解密、不注入、不钩取、不修改、不模拟、不逆向任何游戏或服务，
   不接触网络流量，也不读写其他程序的任何文件。
5. **不是破解工具。** 本项目不用于、也不得用于绕过任何保护、授权校验、验证、
   复制控制或访问限制；它本身不提供任何访问能力。如果你并不具备合法运行配套软件的
   权利，请不要使用本工具。
6. **自用、无支持、无担保。** 这是个人随手写的小工具，仅为存档目的公开，**不是产品、
   不是服务、不是推荐、也不是参考实现**，没有任何技术支持与更新承诺。程序按
   "现状（AS IS）"提供，不附带任何明示或默示担保。在法律允许的最大范围内，作者不对使用
   或误用造成的任何损失、数据损坏、听力损伤、硬件故障、账号处罚或其他后果负责。
7. **作者清楚它的水平有限。** 作者完全明白这个脚本很粗糙、很受限，也明白（包括作者从未
   使用、评估甚至并不了解的）其他方案可能更好、更安全、更完整。它只是一个自用的小工具，
   既不构成对自身工程水平的自夸，也不构成对其他任何方案的评价。
8. **已知缺陷与未完成之处**：见下方章节，公开列明。
9. **隐私。** 程序会在同目录写一个纯文本日志，内容包含时间、进程 ID、前台窗口的类名和标题；
   窗口标题可能包含个人信息，分享日志前请自行检查。
10. **下架。** 若任何权利人认为本仓库侵犯其权益，提出 issue 即会立即删除，不再争辩。
11. **授权范围。** 仓库中的 MIT 许可**仅适用于作者本人编写的源码**，不授予任何第三方软件、
    内容、商标或服务的任何权利。

---

## What it does

| When | Behaviour |
|---|---|
| The target game window is in the foreground | A top-most, no-activate, almost-transparent overlay of its own covers the game window and the cursor is set to `NULL` → **the mouse cursor disappears** |
| You switch to another window | The overlay is removed (**the cursor comes back**) and **only the game's audio session is muted**; other applications keep their sound |
| The target process exits | The helper exits by itself |

## Safety mechanisms

- **Watchdog**: if the target disappears, the overlay is removed and the helper exits.
- **Panic hotkey**: `Ctrl + Alt + Q` removes the overlay and quits, in any state.
- **6-hour self-destruct**, so an orphaned invisible overlay cannot live forever.
- Every normal exit path **unmutes audio first**; every start **clears any leftover mute**.
- The overlay uses `WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW`: it never takes focus and never appears
  in the taskbar or Alt-Tab.
- It does **not** replace or modify system cursors (an early experiment did; that approach was
  abandoned because of exactly the side effects you would expect).

## Requirements

- Windows 10 / 11, x64
- .NET Framework 4.x (present by default on Windows 10/11)
- The game must be running **windowed / borderless**. In exclusive fullscreen a top-most window
  is hidden behind the game, so cursor hiding will not take effect (audio muting still works).

## Usage

### Quick start (the normal way)

1. **Put the executable somewhere permanent**, for example
   `D:\Tools\ChuniFocusHelper\ChuniFocusHelper.exe`. Do not run it from inside a ZIP archive.
2. **Start it before (or at the same time as) the game.** Double-click it; it has no window,
   no tray icon and no console — nothing appears to happen. That is normal.
   It is also fine to start it after the game; it will pick the game up on its next poll
   (within ~120 ms).
3. **Play.** Once the game window has focus the cursor disappears; the game keeps its sound.
4. **Alt-Tab away.** The cursor comes back immediately and only the game's audio is muted.
   Switch back and both revert.
5. **Stop it.** Press `Ctrl + Alt + Q`, or end `ChuniFocusHelper.exe` in Task Manager, or simply
   close the game — it exits by itself and restores the audio on the way out.

If you want it to start automatically with Windows, put a shortcut to the exe into
`shell:startup` (`Win+R` → `shell:startup` → paste shortcut).

### Command line

```
ChuniFocusHelper.exe                 :: watch the default target process
ChuniFocusHelper.exe someOtherApp    :: watch another process (debugging)
ChuniFocusHelper.exe --test          :: show the overlay for 6 seconds, then exit
ChuniFocusHelper.exe --reset         :: unmute every audio session on the default device
ChuniFocusHelper.exe --mute-device   :: fall back to muting the whole output device
```

### Checking that it works

It writes `ChuniFocusHelper.log` next to the executable. A healthy session looks like this:

```
start: watching 'chusanApp' test=False muteDevice=False
startup: cleared mute on 4 session(s)
overlay handle ok (hwnd=...)
entering main loop
hb: targetPid=0 fgPid=18272 byClass=True byPid=False focused=True overlay=False cls='...'
focused -> overlay shown 1920x1080
unfocused -> overlay hidden, mute=True
```

`mute=True` means an audio session was found and muted; `mute=False` means no session existed
(see the limitations below, and try `--mute-device`).

### If something is stuck

| Symptom | What to do |
|---|---|
| Cursor stays hidden after the game closed | Press `Ctrl+Alt+Q`. The overlay lives in that process, so killing it always restores the cursor. |
| Audio stays muted | Run `ChuniFocusHelper.exe --reset` (restarts also clear leftover mute). |
| Nothing happens at all | Check the log exists and has `hb:` lines; if `focused` stays `False`, the game's window class no longer matches (see limitations). |
| Two instances running | Only one is needed; kill both and start one again. |

### 快速上手（中文）

1. 把 `ChuniFocusHelper.exe` 放到一个固定的目录（别在压缩包里直接运行）。
2. **先启动它，再启动游戏**：双击即可，它没有窗口、没有托盘图标、也不弹控制台，
   看起来"什么都没发生"是正常的。游戏已经开着也没关系，它 0.1 秒内就会接管。
3. 游戏窗口获得焦点 → 光标消失、声音正常；切到别的窗口 → 光标恢复、只有游戏静音；
   切回来 → 自动复原。
4. 停止：按 `Ctrl + Alt + Q`，或在任务管理器结束 `ChuniFocusHelper.exe`，或直接关掉游戏
   （它会自己退出并解除静音）。
5. 想开机自启：`Win+R` 输入 `shell:startup`，把 exe 的快捷方式放进去。
6. 出问题先看同目录的 `ChuniFocusHelper.log`；卡住时按 `Ctrl+Alt+Q`，声音还闷着就运行
   `ChuniFocusHelper.exe --reset`。

## Build

Double-click `build.bat`, or:

```
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe ^
  /out:ChuniFocusHelper.exe /r:System.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  ChuniFocusHelper.cs
```

No Visual Studio is required; the source deliberately sticks to C# 5 so plain `csc` compiles it.

## How the foreground window is detected

Windows' managed process APIs proved unreliable on the machine this was written for (process
name lookups returning empty, process enumeration being filtered), so detection uses:

1. `GetForegroundWindow()` plus the window class name, and
2. a `CreateToolhelp32Snapshot` scan as a fallback.

## Known limitations / unfinished parts

This list is deliberately exhaustive; assume anything not listed is also untested.

- **Window class name is hard-coded.** If the game changes its window class, detection silently
  stops working. There is no configuration file, no UI, no tray icon.
- **Borderless/windowed only.** No effect in exclusive fullscreen for the cursor part.
- **Single target process, single instance.** No support for multiple games or multiple monitors
  with different scaling; the overlay is placed on the game window's rectangle only.
- **Audio mute depends on the game exposing an audio session.** If the application uses an
  exclusive-mode stream, no session exists and muting silently does nothing unless
  `--mute-device` is used, which mutes *everything* on that output device.
- **Mute state can be left behind** if the helper is killed by another tool (Task Manager,
  a launcher, an update). Mitigations: unmute-on-exit, unmute-on-start, and `--reset`. They are
  mitigations, not guarantees.
- **Global hotkey.** `Ctrl+Alt+Q` is registered system-wide and will be unavailable to other
  applications while the helper runs.
- **Not code-signed.** Windows SmartScreen will warn about the executable.
- **No installer / uninstaller / auto-update / localisation.** Copy it, run it, delete it.
- **Logging contains window titles** — see the privacy note above.
- **No automated tests, no CI, no code review.** It was written in a few hours against a single
  machine configuration and has only been exercised there.
- **May conflict** with other overlay, capture, or remote-desktop software.

## License

MIT for the author's own code only — see [LICENSE](LICENSE).
