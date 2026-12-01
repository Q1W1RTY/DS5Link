<a id="readme"></a>
<div align="center">

<img src="assets/readme/header-generated.png" width="100%" alt="DS5Link — Your DualSense. Wirelessly.">

<p align="center"><a href="https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe"><img src="assets/readme/nav/download.svg" height="36" alt="Download"></a> <a href="#quick-start"><img src="assets/readme/nav/quick-start.svg" height="36" alt="Quick start"></a> <a href="#screenshots"><img src="assets/readme/nav/screenshots.svg" height="36" alt="Screenshots"></a> <a href="docs/releases/CHANGELOG.md"><img src="assets/readme/nav/changelog.svg" height="36" alt="Changelog"></a> <a href="https://github.com/Q1W1RTY/DS5Link/issues"><img src="assets/readme/nav/issues.svg" height="36" alt="Report an issue"></a></p>

[![Latest release](assets/readme/nav/release.svg)](https://github.com/Q1W1RTY/DS5Link/releases/latest) ![Windows 11 x64](https://img.shields.io/badge/Windows-11%20x64-0078D4?style=flat-square) ![DualSense](https://img.shields.io/badge/controller-DualSense-30363d?style=flat-square)

**English** · [Русский ↓](#russian)

</div>

## DualSense on Windows

DS5Link lets supported Windows games use DualSense features over Bluetooth. Choose PS5 mode for native DualSense features or Xbox mode for games that expect an XInput controller. From the system tray you can toggle emulation, reconnect the controller and save diagnostics.

| Mode | Connection | What you get |
| :--- | :--- | :--- |
| **PS5** | Bluetooth | Virtual USB DualSense, native triggers, HD haptics and controller audio in supported games |
| **Xbox** | Bluetooth or USB | Xbox 360 / XInput compatibility and standard rumble |

<a id="quick-start"></a>
## Installation and connection

You need Windows 11 x64, one standard DualSense and a Bluetooth adapter for PS5 mode. Installation requires administrator rights. DualSense Edge is not supported.

1. **[Download DS5Link-Setup.exe](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe)** and run it.
2. Let setup check the bundled drivers, then install or repair any missing dependencies. Restart Windows if prompted.
3. For **Bluetooth**, hold **Create + PS** until the lightbar flashes, pair the controller in Windows, then choose **PS5** or **Xbox** in DS5Link.
4. For a **USB** connection, choose **Xbox** in DS5Link or turn emulation off to use the physical DualSense directly.

[Installation guide (Русский)](docs/user/INSTALL.md) · [Installer SHA-256](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/SHA256.txt) · [All releases](https://github.com/Q1W1RTY/DS5Link/releases)

Already installed? Use **Update** in the main window and confirm the Windows prompt.

## Controller settings

- **Game profiles** — apply settings when the matching game's executable is in the foreground. Import and export profiles as JSON.
- **Controller input** — bind touchpad clicks and gestures to keys, remap buttons, and calibrate sticks with independent deadzones and a live preview.
- **Mouse control** — move the cursor with the touchpad or aim with the gyro while holding L2. Sensitivity is adjustable per profile.
- **Adaptive triggers** — tune L2 and R2 separately or use a preset. Preview effects for three seconds when the game isn't controlling the trigger.
- **Lighting** — solid colors, pulse, rainbow and battery-level indication. Choose **Game controlled** to show the battery level until the game sets a color.
- **Audio → haptics** — use a Windows audio output or capture only the active profiled game's audio. Adjust sensitivity, strength and noise gate.

## App settings

Open **App settings** in the main window to choose a dark, light or gradient theme, set the opacity of both windows, enable startup with Windows, adjust Bluetooth auto-disconnect or open diagnostics.

Games retain priority over manual effects on the channels they control. Audio → haptics is available in PS5 mode over Bluetooth.

<a id="screenshots"></a>
## Interface screenshots

Interface previews from the 0.1.66 codebase with sample controller data. Open any image to see it at full size.

<table>
<tr><th>Main window</th><th>Connection diagnostics</th></tr>
<tr>
<td align="center" valign="top"><a href="assets/readme/main-en.png"><img src="assets/readme/main-en.png" height="250" alt="DS5Link main window: controller status, PS5 and Xbox modes"></a></td>
<td align="center" valign="top"><a href="assets/readme/diagnostics-en.png"><img src="assets/readme/diagnostics-en.png" height="250" alt="Connection metrics, recent events and diagnostic export"></a></td>
</tr>
<tr><th>Touchpad settings</th><th>Lighting in the light theme</th></tr>
<tr>
<td align="center" valign="top"><a href="assets/readme/input-en.png"><img src="assets/readme/input-en.png" height="250" alt="Touchpad keyboard bindings and mouse controls"></a></td>
<td align="center" valign="top"><a href="assets/readme/effects-en.png"><img src="assets/readme/effects-en.png" height="250" alt="Lightbar color, brightness and animation settings in the light theme"></a></td>
</tr>
</table>

<details>
<summary>Installer & tray menu</summary>
<br>
Earlier screenshots of the installer and tray menu.
<table>
<tr><th>Guided setup</th><th>Tray controls</th></tr>
<tr>
<td align="center" valign="top"><a href="docs/design/setup.png"><img src="docs/design/setup.png" width="360" alt="DS5Link installer and dependency checks"></a></td>
<td align="center" valign="top"><a href="docs/design/tray.png"><img src="docs/design/tray.png" width="190" alt="DS5Link tray menu"></a></td>
</tr>
</table>
</details>

## Troubleshooting

- Native DualSense features depend on game support. If Steam Input interferes, disable it for that game. Close other controller emulators such as DSX before testing.
- Windows may select DualSense as the default audio device. Choose your usual speakers, headphones or microphone again if needed.
- The app installer is unsigned. Bundled drivers use their own signed installers.
- To report a problem, open **App settings → Diagnostics → Save ZIP**. Include your DS5Link version, the game, the selected mode, the connection type and the steps to reproduce the issue.

## Build and development

The controller engine is based on **[vDS](https://github.com/hurryman2212/vds)**, with **[usbip-win2](https://github.com/vadimgrn/usbip-win2)**, **[HidHide](https://github.com/nefarius/HidHide)** and **[ViGEmBus](https://github.com/nefarius/ViGEmBus)**.

[Build & test (Русский)](docs/development/BUILD.md) · [Architecture (Русский)](docs/architecture/ARCHITECTURE.md) · [Changelog](docs/releases/CHANGELOG.md) · [Issues](https://github.com/Q1W1RTY/DS5Link/issues)

---

<a id="russian"></a>
## Русский

[↑ English](#readme) · **[Скачать](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe)** · [Скриншоты](#screenshots) · [Инструкция](docs/user/INSTALL.md) · [Сообщить о проблеме](https://github.com/Q1W1RTY/DS5Link/issues)

**DS5Link — возможности проводного DualSense по Bluetooth на Windows.** В PS5-режиме приложение создаёт виртуальный USB DualSense для нативных курков, HD haptics и звука в поддерживаемых играх. Xbox-режим даёт совместимость с Xbox 360 / XInput по Bluetooth и USB.

### Быстрый старт

Нужны **Windows 11 x64**, один обычный DualSense и Bluetooth-адаптер для PS5-режима. Для установки требуются права администратора. DualSense Edge этим профилем не поддерживается.

1. **[Скачайте DS5Link-Setup.exe](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe)** и запустите его.
2. Установщик проверит комплект драйверов. Установите или восстановите недостающие компоненты и перезагрузите Windows, если мастер попросит.
3. Для подключения по **Bluetooth** удерживайте **Create + PS**, пока подсветка не замигает. Добавьте контроллер в параметрах Windows, затем выберите **PS5** или **Xbox** в DS5Link.
4. При подключении по **USB** выберите **Xbox** в DS5Link или выключите эмуляцию, чтобы пользоваться обычным DualSense напрямую.

[Подробная инструкция](docs/user/INSTALL.md) · [SHA-256 установщика](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/SHA256.txt) · [Все релизы](https://github.com/Q1W1RTY/DS5Link/releases)

Если DS5Link уже установлен, нажмите **Обновить** в главном окне и подтвердите запрос Windows.

### Что умеет

- **Профили игр** — настройки применяются, когда окно нужной игры на переднем плане. Профили можно импортировать и экспортировать в JSON.
- **Управление** — привязка клавиш к нажатиям и жестам тачпада, переназначение кнопок, калибровка стиков, отдельные мёртвые зоны и предпросмотр ввода.
- **Управление мышью** — перемещение курсора тачпадом или гироскопом при удержании L2. Чувствительность сохраняется в профиле.
- **Адаптивные курки** — отдельная настройка L2 и R2, пресеты и трёхсекундный тест курка, которым в этот момент не управляет игра.
- **Подсветка** — постоянный цвет, пульсация, радуга и индикация заряда. В режиме **«Управляет игра»** подсветка показывает заряд, пока игра не задаст цвет.
- **Звук → haptics** — отдача от выбранного выхода Windows или только от звука активной игры из профиля. В режиме PS5 по Bluetooth можно настроить чувствительность, силу и порог тишины.

Игра имеет приоритет над ручными эффектами для каналов, которыми она управляет.

В главном окне откройте **«Настройки приложения»**, чтобы выбрать тёмную, светлую или градиентную тему, настроить непрозрачность обоих окон, автозапуск и автоотключение по Bluetooth или открыть диагностику. [Скриншоты интерфейса](#screenshots)

### Если что-то не работает

- Нативные функции DualSense зависят от поддержки игры. Если мешает Steam Input, отключите его для этой игры. Перед проверкой закройте другие эмуляторы, например DSX.
- Windows может выбрать DualSense основным звуковым устройством. При необходимости верните привычный выход или микрофон в параметрах звука.
- Установщик приложения без подписи издателя. Установщики драйверов подписаны отдельно.
- Чтобы сообщить о проблеме, откройте **«Настройки приложения» → «Диагностика»** и сохраните ZIP. Укажите версию DS5Link, игру, выбранный режим, тип подключения и шаги, на которых возникает сбой.

[Сборка и тесты](docs/development/BUILD.md) · [Архитектура](docs/architecture/ARCHITECTURE.md) · [История изменений](docs/releases/CHANGELOG.md)

<div align="center">

**[Download / Скачать](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe)** · [Releases](https://github.com/Q1W1RTY/DS5Link/releases) · [Issues](https://github.com/Q1W1RTY/DS5Link/issues)

</div>
