using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NAudio.Wave; // Для музыки

namespace SptLauncher.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly Window _mainWindow;
    
    // Для музыки
    private WaveOutEvent? _outputDevice;
    private AudioFileReader? _audioFile;
    private bool _isMusicPlaying = false;

    [ObservableProperty]
    private string _sptPath = string.Empty;

    [ObservableProperty]
    private string _status = "Готов";

    private Process? _serverProcess;
    private Process? _launcherProcess;

    public MainWindowViewModel(Window mainWindow)
    {
        _mainWindow = mainWindow;
        PlayBackgroundMusic();
    }

    private void PlayBackgroundMusic()
    {
        string musicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "music.mp3");
        if (!File.Exists(musicPath)) 
        {
            Status = "Музыка не найдена";
            return;
        }

        try
        {
            _outputDevice = new WaveOutEvent();
            _audioFile = new AudioFileReader(musicPath);
            _outputDevice.Init(_audioFile);
            
            // Зацикливаем
            _outputDevice.PlaybackStopped += (s, e) =>
            {
                if (_isMusicPlaying && _audioFile != null && _outputDevice != null)
                {
                    _audioFile.Position = 0;
                    _outputDevice.Play();
                }
            };
            
            _outputDevice.Play();
            _isMusicPlaying = true;
        }
        catch (Exception ex)
        {
            Status = $"Ошибка музыки: {ex.Message}";
        }
    }

    private void StopBackgroundMusic()
    {
        if (_isMusicPlaying)
        {
            _outputDevice?.Stop();
            _isMusicPlaying = false;
        }
    }

    private void ResumeBackgroundMusic()
    {
        if (!_isMusicPlaying && _audioFile != null && _outputDevice != null)
        {
            _audioFile.Position = 0;
            _outputDevice.Play();
            _isMusicPlaying = true;
        }
    }

    [RelayCommand]
    private async Task BrowseAsync()
    {
        var topLevel = TopLevel.GetTopLevel(_mainWindow);
        if (topLevel?.StorageProvider is not { CanPickFolder: true } storageProvider) return;

        var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Выберите папку с SPT",
            AllowMultiple = false
        });

        if (folders.Count >= 1)
        {
            SptPath = folders[0].Path.LocalPath;
            Status = "Папка выбрана";
        }
    }

    [RelayCommand]
    private void StartServer()
    {
        if (string.IsNullOrWhiteSpace(SptPath)) { Status = "Укажи папку!"; return; }
        
        string exePath = Path.Combine(SptPath, "SPT.Server.exe");
        if (!File.Exists(exePath)) { Status = "SPT.Server.exe не найден!"; return; }

        try
        {
            // Останавливаем музыку перед запуском игры
            StopBackgroundMusic();

            _serverProcess = new Process
            {
                StartInfo = new ProcessStartInfo(exePath)
                {
                    WorkingDirectory = SptPath,
                    UseShellExecute = true
                }
            };
            _serverProcess.Start();
            Status = "Сервер запущен";
        }
        catch (Exception ex)
        {
            Status = $"Ошибка: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StartLauncher()
    {
        if (string.IsNullOrWhiteSpace(SptPath)) { Status = "Укажи папку!"; return; }
        
        string[] possibleNames = { "SPT.Launcher.exe", "Aki.Launcher.exe" };
        string? exePath = null;

        foreach (var name in possibleNames)
        {
            string path = Path.Combine(SptPath, name);
            if (File.Exists(path)) { exePath = path; break; }
        }

        if (exePath == null) { Status = "Лаунчер не найден!"; return; }

        try
        {
            // Останавливаем музыку перед запуском лаунчера
            StopBackgroundMusic();

            _launcherProcess = new Process
            {
                StartInfo = new ProcessStartInfo(exePath)
                {
                    WorkingDirectory = SptPath,
                    UseShellExecute = true
                }
            };
            _launcherProcess.Start();
            Status = "Лаунчер запущен";
        }
        catch (Exception ex)
        {
            Status = $"Ошибка: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopServer()
    {
        if (_serverProcess is { HasExited: false })
        {
            _serverProcess.Kill();
            Status = "Сервер остановлен";
            
            // Возобновляем музыку, если игра закрыта
            ResumeBackgroundMusic();
        }
        else
        {
            Status = "Сервер не запущен";
        }
    }

    public void Cleanup()
    {
        try { _serverProcess?.Kill(); } catch { }
        try { _launcherProcess?.Kill(); } catch { }
        
        // Останавливаем музыку
        try 
        { 
            _outputDevice?.Stop();
            _outputDevice?.Dispose();
            _audioFile?.Dispose();
        } 
        catch { }
    }
}