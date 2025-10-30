// 預設輸出資料夾
using System.Text;

const string OutputPath = "C:\\Personal\\測試資料\\容量測試";
Console.OutputEncoding = Encoding.UTF8;

// 檢查資料夾是否存在，不存在建立一個新的
if (!Directory.Exists(OutputPath))
{
    Directory.CreateDirectory(OutputPath);
    Console.WriteLine("已建立新資料夾: [容量測試]");
}

Console.Write("請輸入要產生的檔案大小（單位：MB）：");
var inputSize = Console.ReadLine();

if (string.IsNullOrEmpty(inputSize) || !int.TryParse(inputSize, out int size))
{
    Console.WriteLine("輸入無效，請輸入正整數。");
    return;
}

// 計算實際位元組(Mb)
var totalBytes = (long)size * 1024 * 1024;

// 產生檔案
var fullPath = $"{OutputPath}\\測試檔案_{size}Mb.xlsx";
using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
{
    stream.SetLength(totalBytes);
}

Console.WriteLine($"已建立測試檔案：{fullPath}");
Console.WriteLine($"檔案大小：約 {totalBytes} MB");