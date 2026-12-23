<a id="readme"></a>
<div align="center">

<img src="assets/readme/header-generated.png" width="100%" alt="DS5Link — Your DualSense. Wirelessly.">

<p align="center"><a href="https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe"><img src="assets/readme/nav/download.svg" height="36" alt="Download"></a> <a href="#quick-start"><img src="assets/readme/nav/quick-start.svg" height="36" alt="Quick start"></a> <a href="#screenshots"><img src="assets/readme/nav/screenshots.svg" height="36" alt="Screenshots"></a> <a href="docs/releases/CHANGELOG.md"><img src="assets/readme/nav/changelog.svg" height="36" alt="Changelog"></a> <a href="https://github.com/Q1W1RTY/DS5Link/issues"><img src="assets/readme/nav/issues.svg" height="36" alt="Report an issue"></a></p>

[![Latest release](assets/readme/nav/release.svg)](https://github.com/Q1W1RTY/DS5Link/releases/latest) ![Windows 11 x64](https://img.shields.io/badge/Windows-11%20x64-0078D4?style=flat-square) ![DualSense](https://img.shields.io/badge/controller-DualSense-30363d?style=flat-square)

**English** · [Русский ↓](#russian)

</div>

## Which mode should I use?

Some PC games only enable adaptive triggers and HD haptics when the DualSense is plugged in. **PS5 mode** lets you play those games over Bluetooth. Windows sees a USB DualSense while the controller stays wireless.

| What you want to do | Connection | Select in DS5Link |
| --- | --- | --- |
| Use the game's DualSense effects and controller audio | Bluetooth | **PS5** |
| Play a game that expects an Xbox 360 controller (XInput) | Bluetooth or USB | **Xbox** |
| Use a wired DualSense directly | USB | **Off** |

Xbox mode supports standard rumble. In PS5 mode, the effects you get depend on what the game supports on PC.

<a id="quick-start"></a>
## Quick start

You'll need **Windows 11 x64** and one standard DualSense. DualSense Edge isn't supported.

1. Close DSX or any other controller emulator. [Download DS5Link-Setup.exe](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe) and run it. Setup needs administrator access and includes the drivers. Restart Windows if prompted.
2. For Bluetooth, unplug the USB cable. Hold **Create + PS** until the lightbar flashes, then go to **Settings → Bluetooth & devices → Add device → Bluetooth** and select the controller. If it's already paired, just press **PS**.
3. Open DS5Link from the Start menu. Emulation is off until you select a mode. Choose **PS5** or **Xbox**, wait for the controller to connect, then launch the game.

**Updating?** Save your game first. Click **Update** in DS5Link or run the new installer. The controller will disconnect briefly. Your profiles stay in place.

The DS5Link installer is unsigned. The bundled drivers have their own signatures. [Installer SHA-256](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/SHA256.txt) · [Release notes](https://github.com/Q1W1RTY/DS5Link/releases/latest)

## Set up a game profile

Open **Controller settings → Profiles** and select the game's own `.exe`. If you start the game through a launcher, you can find the right file in Task Manager while the game is running. The new profile copies your current settings and takes effect when the game window is active.

- **Touchpad and mouse.** Bind the left and right clicks separately, assign keys to swipes, or use the pad as a mouse. For gyro aiming, hold L2.
- **Sticks and buttons.** Calibrate the sticks, set each deadzone and remap buttons. You can also assign an extra button press near the end of the trigger travel.
- **Triggers and lighting.** Test an L2 or R2 effect for three seconds. Set the lightbar to **Game controlled** to show battery level until the game picks a color.
- **Audio → haptics.** In PS5 mode, choose **Game profile audio only** to keep browser audio and Windows notifications out of the vibration.

Changes save automatically. Export your profiles before importing another set. Import replaces all game profiles and the general settings.

## Common questions

**Why does the game show Xbox buttons in PS5 mode?** Steam Input may be translating the controls. Open the game's **Properties → Controller** in Steam, disable Steam Input for that game and relaunch it.

**Why did my trigger settings stop working?** Games take priority over manual effects. After you quit the game, click **Reconnect** to use your settings again.

**Why did the sound move to the controller?** Windows may have switched audio devices. Select your usual output and microphone under **Settings → System → Sound**.

**How do I reconnect after an idle timeout?** Press **PS**. You can set separate desktop and game timers under **App settings → Auto-disconnect**. Closing the window keeps DS5Link in the tray. Choose **Exit** there to stop emulation and quit.

**Still stuck?** Press **F12** in DS5Link and click **Save ZIP**. [Open an issue](https://github.com/Q1W1RTY/DS5Link/issues) with your version, game, mode, connection type and steps to reproduce the problem. Review the ZIP before attaching it.

<a id="screenshots"></a>
## Screenshots

DS5Link 0.1.66 with sample controller data. Click an image to enlarge it.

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

## Build and development

The controller engine is based on **[vDS](https://github.com/hurryman2212/vds)**, with **[usbip-win2](https://github.com/vadimgrn/usbip-win2)**, **[HidHide](https://github.com/nefarius/HidHide)** and **[ViGEmBus](https://github.com/nefarius/ViGEmBus)**.

[Build & test (Русский)](docs/development/BUILD.md) · [Architecture (Русский)](docs/architecture/ARCHITECTURE.md) · [Changelog](docs/releases/CHANGELOG.md) · [Issues](https://github.com/Q1W1RTY/DS5Link/issues)

---

<a id="russian"></a>
## DS5Link на русском

[English ↑](#readme) · [Скачать установщик](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe) · [Что нового](https://github.com/Q1W1RTY/DS5Link/releases/latest) · [Скриншоты](#screenshots)

Если в игре на ПК адаптивные курки и тактильная отдача работают только по кабелю, попробуйте режим **PS5**. Геймпад подключается по Bluetooth, а игра видит проводной DualSense.

| Задача | Подключение | Что выбрать в DS5Link |
| --- | --- | --- |
| Использовать эффекты DualSense и звук через геймпад | Bluetooth | **PS5** |
| Играть через XInput (Xbox 360) | Bluetooth или USB | **Xbox** |
| Подключить DualSense напрямую | USB | **Выкл** |

В режиме Xbox работает обычная вибрация. Для игровых эффектов DualSense нужна их поддержка в ПК-версии игры.

### Первое подключение

Нужны **Windows 11 x64** и один обычный DualSense. DualSense Edge не поддерживается.

1. Закройте DSX и другие эмуляторы геймпада. Запустите [DS5Link-Setup.exe](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/DS5Link-Setup.exe) и подтвердите запрос прав администратора. Драйверы уже в комплекте. Если мастер попросит перезагрузить компьютер, сделайте это до запуска игры.
2. Для подключения по Bluetooth отсоедините кабель. Удерживайте **Create + PS**, пока подсветка не замигает. Откройте **Параметры → Bluetooth и устройства → Добавить устройство → Bluetooth** и выберите геймпад. Если он уже сопряжён, достаточно нажать **PS**.
3. Запустите DS5Link из меню «Пуск». После первой установки эмуляция выключена. Выберите **PS5** или **Xbox**, дождитесь подключения и запустите игру.

**Обновление.** Сохраните игру, затем нажмите **«Обновить»** в главном окне или запустите новый установщик. Геймпад ненадолго отключится. Профили сохранятся.

Установщик DS5Link пока без подписи издателя. У драйверов есть свои подписи. [Контрольная сумма SHA-256](https://github.com/Q1W1RTY/DS5Link/releases/latest/download/SHA256.txt) · [Подробная инструкция](docs/user/INSTALL.md)

### Настройки для отдельной игры

Откройте **«Настройки контроллера» → «Профили»** и укажите `.exe` самой игры. Если вы обычно запускаете её через лаунчер, нужный файл можно найти в диспетчере задач во время игры. Новый профиль копирует выбранные настройки и включается, когда окно игры активно.

- **Тачпад и мышь.** Назначьте разные клавиши на левый и правый клик, добавьте жесты или управляйте курсором с тачпада. Для прицеливания гироскопом удерживайте L2.
- **Стики и кнопки.** Откалибруйте стики, настройте мёртвые зоны и переназначьте кнопки. На дожим L2 или R2 можно повесить ещё одно действие.
- **Курки и подсветка.** Для каждого курка есть трёхсекундный тест. В режиме «Управляет игра» цвет подсветки показывает заряд, пока игра не задаст свой цвет.
- **Звук → haptics.** В режиме PS5 выберите «Только звук игры из профиля», чтобы геймпад не вибрировал от музыки в браузере и уведомлений Windows.

Изменения сохраняются автоматически. Перед импортом чужих профилей экспортируйте свои. Импорт заменяет все профили игр и общие настройки.

### Частые вопросы

**Почему в режиме PS5 игра показывает кнопки Xbox?** Иногда так происходит из-за Steam Input. В Steam откройте свойства игры, перейдите в раздел «Контроллер», отключите Steam Input для этой игры и запустите её заново.

**Почему перестали работать мои настройки курков?** У эффектов игры есть приоритет. После выхода из игры нажмите «Переподключить», чтобы вернуть свои настройки.

**Куда пропал звук после подключения?** Windows могла переключить звук на геймпад. В разделе **Параметры → Система → Звук** снова выберите наушники или колонки и проверьте микрофон.

**Как вернуться в игру после автоотключения?** Нажмите **PS**. В разделе **«Настройки приложения» → «Автоотключение»** можно задать разные интервалы для игры и рабочего стола. Крестик сворачивает DS5Link в трей. Чтобы остановить эмуляцию и закрыть программу, выберите «Выход» в трее.

**Проблема осталась?** Нажмите **F12** в главном окне и выберите **«Сохранить ZIP»**. В [сообщении об ошибке](https://github.com/Q1W1RTY/DS5Link/issues) укажите версию DS5Link, игру, режим, способ подключения и действия, после которых возникает сбой. Перед публикацией проверьте содержимое архива.

### Разработка

[Сборка и тесты](docs/development/BUILD.md) · [Архитектура](docs/architecture/ARCHITECTURE.md) · [История изменений](docs/releases/CHANGELOG.md)
