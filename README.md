# winPreview

A macOS Quick Look clone for Windows. Press **Shift+Space** in Explorer to preview files instantly.

## Features

- PDF, Markdown, code (Monaco Editor), images, plain text
- Syntax highlighting for 40+ languages
- Left/right arrow to navigate siblings
- Esc to close
- System tray icon

## Build

```bash
git clone https://github.com/Gowin-liuyin/winPreview.git
cd winPreview
dotnet restore
dotnet build src/winPreview.sln
dotnet test tests/winPreview.Core.Tests
```

## Run

```bash
dotnet run --project src/winPreview
```

## License

MIT
