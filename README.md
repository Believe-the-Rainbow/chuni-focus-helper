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

**4. What the program actually does — described precisely.**
It is a desktop utility. It (a) reads the **window class name and the window title** of the
current foreground window, (b) shows or hides a small always-on-top window of its own, sized to
that window's rectangle, (c) sets the cursor of **its own** window, and (d) calls the public
Windows Core Audio interface to mute or unmute **an audio session belonging to another process on
the same machine** — the one application named on the command line, default target only.
It does not decrypt, unpack, hook, inject into, patch, modify, emulate, or reverse-engineer any
game or service; it does not touch network traffic; it does not read or write any file belonging
to another application; it does not replace or modify system-wide cursors.

**5. Not a circumvention tool, and no statement here is a permission.**
Nothing here is intended to bypass any protection, licence check, authentication, copy control or
access restriction, and it must not be used for that. It does not grant access to anything.
**No statement in this repository should be read as confirmation that using this utility is
permitted by any game's terms of service, by any operator's policies, or by any anti-cheat or
fair-play rule**; that is a question the user must answer for themselves before using it.

**6. Personal use, no support, no warranty — subject to non-excludable law.**
This is a personal scratch build, shared for archival reasons. It is not a product, not a
service, not a recommendation, and not a reference implementation. There is no support, no
roadmap, no guarantee of correctness, and no promise that it works on your machine, your Windows
version, your display configuration, or your audio device. It is provided "AS IS", without
warranty of any kind, express or implied. **Nothing in this disclaimer excludes or limits any
liability that cannot lawfully be excluded or limited under applicable law** (for example
liability for wilful misconduct or for death or personal injury caused by negligence, where such
exclusion is not permitted); subject to that, the author is not liable for any damage, data loss,
hearing damage, hardware fault, account action, or other consequence arising from the use or
misuse of this software.

**7. The author knows this is not the best possible approach.**
The author is fully aware that this script is limited, inelegant, and that other approaches —
including approaches the author has not used, evaluated, or even knows about — may be better,
safer, or more complete. This is a small self-made convenience tool, not a claim of good
engineering, and not a statement that other solutions are worse. Nothing here should be read as
an endorsement or criticism of any other project.

**8. Known defects and unfinished parts — stated openly.**
This is knowingly incomplete. See [Known limitations](#known-limitations--unfinished-parts).
It may hang, mis-detect the foreground window, fail to hide the cursor, fail to mute, or behave
differently after a Windows update. It has not been code-signed, fuzz-tested, reviewed by anyone
else, or tested on more than a couple of machines.

**9. Privacy — what is logged, and what is not.**
The program writes a plain-text log next to the executable. The log contains: timestamps, process
IDs, the foreground window's class name, the foreground window's **title**, and state-change
messages. Window titles can contain personal information (document names, page titles, chat
names); check the file before sharing it. **The program contains no networking code and does not
transmit, upload or report any of this information anywhere.** It also does not read the contents
of any file other than the audio session list provided by Windows.

**10. Audio side effects — stated explicitly.**
- Muting applies **only to the audio session of the target application**; other applications keep
  their own mute state and volume.
- On startup the program clears any leftover mute **belonging to the target application only**.
  It deliberately does not touch the mute state of anything else.
- `--mute-device` is the exception the user can opt into: it mutes the **whole default output
  device**, which also silences everything else playing on that device — do not use it during a
  call, a recording, or a stream.
- `--reset` unmutes **every** audio session on the default device. It is an explicit recovery
  command, never run automatically.
- If the helper is killed by another program while the game is muted, the game may stay muted
  until it is restarted, the helper is restarted, or `--reset` is used.

**11. Modified, redistributed or third-party builds are not the author's.**
The author makes no representation or warranty of any kind regarding versions of this software
that have been modified, recompiled, bundled, or redistributed by anyone else, and is not
responsible for their behaviour or for any consequences of using them.

**12. Takedown / contact.**
If any rights holder has a concern about this repository, they may contact the author through
GitHub or by any other reasonable means. The author will review the concern and act promptly,
including removing the repository if that is appropriate. This is a statement of intent, not a
waiver of any party's rights or of the author's right to verify a claim before acting.

**13. Scope of the licence.**
The MIT licence in this repository applies only to the author's own source code and to nothing
else. It grants no rights whatsoever to any third-party software, content, trademark or service.

---

## 免责声明（中文）

1. **无任何关联。** 本项目与世嘉（SEGA）、华立科技，以及任何游戏、音乐、角色或服务的开发商、
   发行商、代理方均**没有任何关系**，未获其授权、认可、赞助或支持。作者只是普通个人爱好者。
2. **版权归各自权利人所有。** CHUNITHM、SEGA 及相关的一切名称、标识、角色、美术、音乐、
   谱面、语音等内容，版权均属于各自权利人。本项目仅在必要范围内以文字形式提及这些名称，
   用于说明工具用途，**不主张任何权利**。
3. **仓库内不含任何上述内容。** 没有游戏程序、数据、美术、音乐、谱面、补丁、密钥、
   任何形式的转储文件，也不包含指向它们的链接。仓库里只有作者本人写的**一个 C# 源文件**
   及其编译产物，外加构建脚本和说明文档。
4. **程序的实际行为（准确描述）。** 它只做四件事：读取当前前台窗口的**类名与标题**；
   显示/隐藏一个属于自己的、覆盖游戏窗口的小窗口；设置**自己窗口**的光标；
   通过 Windows 公开的 Core Audio 接口把**本机上指定进程的音频会话**静音或取消静音。
   它**不**解密、不注入、不钩取、不修改、不模拟、不逆向任何游戏或服务，不接触网络流量，
   不读写其他程序的任何文件，也**不会**修改系统级光标。
5. **不是破解工具，且本仓库的任何文字都不构成许可。** 本项目不用于、也不得用于绕过任何
   保护、授权校验、验证、复制控制或访问限制，本身不提供任何访问能力。
   **本仓库中的任何声明均不代表本工具已获得任何游戏的服务条款、运营政策或反作弊/公平
   竞技规则所允许的使用资格**，这一点必须由使用者自行判断。
6. **自用、无支持、无担保（法律禁止排除的责任除外）。** 这是个人随手写的小工具，仅为存档
   目的公开，**不是产品、不是服务、不是推荐、也不是参考实现**，没有技术支持与更新承诺。
   程序按"现状（AS IS）"提供，不附带任何明示或默示担保。
   **本免责声明不排除或限制适用法律明确规定不得排除或限制的任何责任**（例如故意或重大
   过失、以及法律规定不得免除的人身损害责任等）；在此前提下，作者不对使用或误用造成的
   任何损失、数据损坏、听力损伤、硬件故障、账号处罚或其他后果负责。
7. **作者清楚它的水平有限。** 作者完全明白这个脚本很粗糙、很受限，也明白（包括作者从未
   使用、评估甚至并不了解的）其他方案可能更好、更安全、更完整。它只是一个自用的小工具，
   既不构成对自身工程水平的自夸，也不构成对其他任何方案的评价。
8. **已知缺陷与未完成之处**：见下方章节，公开列明。
9. **隐私：记什么、不记什么。** 程序会在同目录写一个纯文本日志，内容包含：时间戳、进程 ID、
   前台窗口的**类名与标题**、状态变化记录。窗口标题可能包含个人信息（文档名、网页标题、
   聊天对象等），分享前请自行检查。**程序不含任何联网代码，不会把上述信息发送、上传或
   上报到任何地方**；除 Windows 提供的音频会话列表外，它也不读取任何其他程序的文件内容。
10. **音频相关的副作用（明确说明）。**
    - 静音**只作用于目标程序的音频会话**，其他程序的静音状态与音量不受影响。
    - 启动时只清理**目标程序自己**可能残留的静音，刻意不碰其它程序的静音状态。
    - `--mute-device` 是用户主动选择的例外：它会静音**整个默认输出设备**，同时也会让该设备上
      其它声音静音——通话、录音、直播时请不要使用。
    - `--reset` 会解除默认设备上**所有**音频会话的静音，它是显式的救急命令，绝不会自动执行。
    - 若助手在游戏被静音期间被其它程序强制结束，游戏可能保持静音，直到重启游戏、重启助手
      或执行 `--reset`。
11. **第三方修改 / 二次分发与本作者无关。** 对任何经他人修改、重新编译、打包或再分发的版本，
    作者不作任何陈述或保证，也不对其行为及后果负责。
12. **下架与联系。** 若任何权利人对本仓库存在异议，可通过 GitHub 或其他合理方式联系作者；
    作者将审查相关意见并及时处理，包括在适当情况下删除仓库。本条为意向声明，不构成任何
    一方权利的放弃，也不代表作者放弃在核实前先行确认的权利。
13. **授权范围。** 仓库中的 MIT 许可**仅适用于作者本人编写的源码**，不授予任何第三方软件、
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
- Every normal exit path **unmutes the target's audio first**; every start **clears leftover mute
  on the target application only** (never on other applications).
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
   It is also fine to start it after the game; it will pick the game up on its next poll.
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
ChuniFocusHelper.exe --reset         :: unmute EVERY audio session on the default device
ChuniFocusHelper.exe --mute-device   :: fall back to muting the whole output device
```

### Checking that it works

It writes `ChuniFocusHelper.log` next to the executable. A healthy session looks like this:

```
start: watching 'chusanApp' test=False muteDevice=False
startup: cleared mute on 1 target session(s)
overlay handle ok (hwnd=...)
entering main loop
hb: targetPid=0 fgPid=18272 byClass=True byPid=False focused=True overlay=False cls='...' title='...'
focused -> overlay shown 1920x1080
unfocused -> overlay hidden, mute=True
```

`mute=True` means an audio session was found and muted; `mute=False` means no session existed
(see the limitations below, and try `--mute-device`).

### If something is stuck

| Symptom | What to do |
|---|---|
| Cursor stays hidden after the game closed | Press `Ctrl+Alt+Q`. The overlay lives in that process, so killing it always restores the cursor. |
| Audio stays muted | Run `ChuniFocusHelper.exe --reset` (restarting the helper also clears the target's leftover mute). |
| Nothing happens at all | Check the log exists and has `hb:` lines; if `focused` stays `False`, the game's window class no longer matches (see limitations). |
| Two instances running | Only one is needed; kill both and start one again. |

### 快速上手（中文）

1. 把 `ChuniFocusHelper.exe` 放到一个固定的目录（别在压缩包里直接运行）。
2. **先启动它，再启动游戏**：双击即可，它没有窗口、没有托盘图标、也不弹控制台，
   看起来"什么都没发生"是正常的。游戏已经开着也没关系，它下一次轮询就会接管。
3. 游戏窗口获得焦点 → 光标消失、声音正常；切到别的窗口 → 光标恢复、只有游戏静音；
   切回来 → 自动复原。
4. 停止：按 `Ctrl + Alt + Q`，或在任务管理器结束 `ChuniFocusHelper.exe`，或直接关掉游戏
   （它会自己退出并解除静音）。
5. 想开机自启：`Win+R` 输入 `shell:startup`，把 exe 的快捷方式放进去。
6. 出问题先看同目录的 `ChuniFocusHelper.log`；卡住时按 `Ctrl+Alt+Q`，声音还闷着就运行
   `ChuniFocusHelper.exe --reset`（注意：它会解除**所有**程序的静音）。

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

1. `GetForegroundWindow()` plus the window class name and title, and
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
  a launcher, an update). Mitigations: unmute-on-exit, target-only unmute-on-start, `--reset`.
  They are mitigations, not guarantees.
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
