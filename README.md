# simple-media-downloader-lite

A super lightweight console app that simplifies downloading media using yt-dlp - this was made for non-technical users that wish to download online media to formats like `mp3`, `wav` and `mp4`.

This project was originally based on my Python script that I personally used to quickly download videos / audio.

### How to use
#### Using Releases
1. Ensure that you have [Deno](https://deno.com/) installed to ensure support for YouTube.
2. Download the application from `Releases` and extract contents.
3. Run the executable.
#### Using Source Code
1. Ensure that you have [Deno](https://deno.com/) installed to ensure support for YouTube.
2. Download the latest version of [yt-dlp](https://github.com/yt-dlp/yt-dlp/releases) and place the binary at root.
3. Download [ffmpeg](https://ffmpeg.org/download.html) and place the binary at root.
4. Run the application by `dotnet run` (.NET dependencies will be restored automatically - if not, use `dotnet restore`).
