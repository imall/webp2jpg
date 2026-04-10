using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

if (args.Length == 0)
{
    Console.WriteLine("用法：webp2jpg <檔案或資料夾> [選項]");
    Console.WriteLine("  --quality <1-100>   JPG 品質 (預設 85)");
    Console.WriteLine("  --recursive         遞迴處理子資料夾");
    return;
}

int quality = 85;
bool recursive = false;
var inputs = new List<string>();

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--quality" && i + 1 < args.Length)
        quality = int.Parse(args[++i]);
    else if (args[i] == "--recursive")
        recursive = true;
    else
        inputs.Add(args[i]);
}

var files = new List<string>();

foreach (var input in inputs)
{
    if (File.Exists(input))
    {
        files.Add(input);
    }
    else if (Directory.Exists(input))
    {
        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        files.AddRange(Directory.GetFiles(input, "*.webp", option));
    }
    else
    {
        // 支援 glob 模式，例如 *.webp
        var dir = Path.GetDirectoryName(input) ?? ".";
        var pattern = Path.GetFileName(input);
        files.AddRange(Directory.GetFiles(dir, pattern));
    }
}

if (files.Count == 0)
{
    Console.WriteLine("找不到任何 .webp 檔案");
    return;
}

var encoder = new JpegEncoder { Quality = quality };
int success = 0, fail = 0;

foreach (var file in files)
{
    var outputPath = Path.ChangeExtension(file, ".jpg");
    try
    {
        using var image = await Image.LoadAsync(file);
        await image.SaveAsync(outputPath, encoder);
        Console.WriteLine($"✓  {Path.GetFileName(file)} → {Path.GetFileName(outputPath)}");
        success++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗  {Path.GetFileName(file)}：{ex.Message}");
        fail++;
    }
}

Console.WriteLine($"\n完成：{success} 成功，{fail} 失敗（品質={quality}）");