# SPT Launcher

**SPT Launcher** is a lightweight, modern, and stylish custom launcher for Single Player Tarkov (SPT). Built with Avalonia UI and .NET, it allows you to launch the SPT Server and the official game launcher with a single click, while enjoying a custom dark-themed interface and background music.

**SPT Launcher** — это легковесный, современный и стильный кастомный лаунчер для Single Player Tarkov (SPT). Написан на Avalonia UI и .NET. Позволяет запускать сервер и официальный лаунчер игры в один клик, с темным интерфейсом и фоновой музыкой.



## ✨ Features / Особенности

*   🚀 **One-Click Launch:** Start both SPT.Server.exe and SPT.Launcher.exe with a single button press.
*   🎨 **Modern UI:** Dark theme with customizable background image and smooth animations.
*   🎵 **Background Music:** Immersive audio experience that automatically stops when the game launches.
*   🛡️ **Safe Cleanup:** Automatically kills the server process when you close the launcher, preventing memory leaks.
*   💻 **Cross-Platform:** Built on Avalonia UI, works on Windows, Linux, and macOS (Self-contained build).

## 🛠️ Installation / Установка

1.  Go to the [Releases](https://github.com/kriowertuk/SptLauncher/releases) page.
2.  Download the latest `SptLauncher-Setup.exe` (or the `.zip` archive).
3.  Run the installer and follow the on-screen instructions.
4.  Launch **SPT Launcher** from your desktop or Start Menu.
5.  Click **"Выбрать папку"** (Browse) and select the folder where your `SPT.Server.exe` is located.
6.  Click **"Запустить Server"** and then **"Запустить Launcher"**.

## 🧑‍💻 Build from Source / Сборка из исходников

If you want to build the launcher yourself:

```bash
git clone https://github.com/kriowertuk/SptLauncher.git
cd SptLauncher
dotnet restore
dotnet build
dotnet run
