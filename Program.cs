using System;
using System.Diagnostics;
using Sharprompt;
using Spectre.Console;

namespace SimpleMediaDownloaderLite;

class Program {
  static readonly string[] menuItems = {
    "Download media from link",
    "Exit"
  };

  static readonly string[] formats = {
    "WAV",
    "MP3",
    "MP4"
  };

  static ProcessStartInfo startInfo = new ProcessStartInfo {
    FileName = "yt-dlp",
    Arguments = "-U",
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    UseShellExecute = false,
    CreateNoWindow = true
  };

  static void Main(string[] args) {
    Prompt.Symbols.Prompt = new Symbol("•", "•");
    Prompt.Symbols.Done = new Symbol("•", "•");
    Prompt.Symbols.Error = new Symbol("•", "•");

    Console.WriteLine("Checking and updating yt-dlp...");

    try {
      using Process? process = Process.Start(startInfo);
      if (process != null) {
        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();

        if (process.ExitCode == 0) {
          if (output.ToLower().Contains("yt-dlp is up to date")) {
            AnsiConsole.MarkupLine("[green]• yt-dlp is already up to date![/]");
          }
          else {
            AnsiConsole.MarkupLine("[green]• yt-dlp is has been updated to the latest![/]");
          }
        }
        else {
          AnsiConsole.MarkupLine($"[red]Exit Code: {process.ExitCode}[/]");
        }
        if (!string.IsNullOrEmpty(error)) {
          Console.WriteLine(error);
        }
      }
    }
    catch (Exception exception) {
      AnsiConsole.MarkupLine($"[red]Failed to run binary: {exception.Message}[/]");
    }

    while (true) {
      Console.WriteLine();

      string selectedItem = Prompt.Select(new SelectOptions<string>{
        Message = "What would you like to do?",
        Items = menuItems,
        DefaultValue = menuItems[0]
      });

      switch (selectedItem) {
        case "Download media from link": {
          DownloadMedia();
          break;
        }
        case "Exit": {
          AnsiConsole.MarkupLine("[green]• Goodbye![/]");
          return;
        }
      }
    }
  }

  static void DownloadMedia() {
    string? mediaLink;
    do {
      mediaLink = Prompt.Input<string>("Input URL of media (YouTube, SoundCloud, Vimeo, Twitch, X/Twitter, Instagram, etc...)");
      if (!IsValidLink(mediaLink)) {
        AnsiConsole.MarkupLine("[red]Invalid input![/]");
      }
    }
    while (!IsValidLink(mediaLink));

    if (mediaLink.Contains("&")) {
      mediaLink = mediaLink.Split("&")[0];
    }

    string selectedFormat = Prompt.Select(new SelectOptions<string>{
      Message = "Select your format",
      Items = formats,
      DefaultValue = formats[0]
    });

    Console.WriteLine($"Downloading video as {selectedFormat}...");

    string? arguments = null;
    switch (selectedFormat) {
      case "WAV": {
        arguments = $"-f bestaudio -x --audio-format wav --no-mtime {mediaLink}";
        break;
      }
      case "MP3": {
        arguments = $"-f bestaudio -x --audio-format mp3 --no-mtime {mediaLink}";
        break;
      }
      case "MP4": {
        arguments = $"-f \"bestvideo[ext=mp4][height<=1080]+bestaudio[ext=m4a]/best[ext=mp4]/best\" --no-mtime {mediaLink}";
        break;
      }
      default: {
        Console.Error.WriteLine("Format not known!");
        break;
      }
    }

    startInfo = new ProcessStartInfo {
      FileName = "yt-dlp",
      Arguments = arguments,
      RedirectStandardOutput = true,
      RedirectStandardError = true,
      UseShellExecute = false,
      CreateNoWindow = true
    };

    try {
      using Process? process = Process.Start(startInfo);
      if (process != null) {
        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();

        if (process.ExitCode == 0) {
          AnsiConsole.MarkupLine("[green]• Download has been successful![/]");
        }
        else {
          AnsiConsole.MarkupLine($"[red]Exit Code: {process.ExitCode}[/]");
        }
        if (!string.IsNullOrEmpty(error)) {
          Console.WriteLine(error);
        }
      }
    }
    catch (Exception exception) {
      AnsiConsole.MarkupLine($"[red]Failed to run binary: {exception.Message}[/]");
    }
  }

  static bool IsValidLink(string? url) {
    if (string.IsNullOrWhiteSpace(url)) {
      return false;
    }

    return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
  }

}
