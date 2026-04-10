# webp2jpg

將 WebP 圖片批次轉換為 JPG 格式的命令列工具，支援單檔、資料夾與 glob 模式。

## 功能

- 轉換單一 `.webp` 檔案
- 批次轉換整個資料夾下的 `.webp` 檔案
- 支援遞迴處理子資料夾
- 可自訂 JPG 輸出品質
- 支援 glob 模式（如 `*.webp`）

## 使用方式

```
webp2jpg <檔案或資料夾> [選項]
```

### 選項

| 選項 | 說明 | 預設值 |
|------|------|--------|
| `--quality <1-100>` | JPG 輸出品質 | `85` |
| `--recursive` | 遞迴處理子資料夾 | 否 |

### 範例

```bash
# 轉換單一檔案
webp2jpg image.webp

# 轉換資料夾內所有 webp（不含子資料夾）
webp2jpg C:\Photos

# 遞迴轉換資料夾及所有子資料夾
webp2jpg C:\Photos --recursive

# 指定輸出品質
webp2jpg C:\Photos --quality 90

# 使用 glob 模式
webp2jpg "C:\Photos\*.webp" --quality 75
```

## 建置

需要 [.NET 10 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet build
```

## 發佈（單一執行檔）

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

發佈後的執行檔位於 `bin\Release\net10.0\win-x64\publish\`。

## 相依套件

- [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) 3.1.12
