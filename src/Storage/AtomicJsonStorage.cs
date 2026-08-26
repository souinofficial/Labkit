using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LabKit.Storage
{
    public static class AtomicJsonStorage
    {
        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        public static async Task<T?> ReadAsync<T>(string filePath) where T : class
        {
            if (!File.Exists(filePath)) return null;

            await _fileLock.WaitAsync();
            try
            {
                string json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LabKit.Storage] Error reading {filePath}: {ex.Message}");
                return null;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public static async Task<bool> WriteAsync<T>(string filePath, T data, Formatting formatting = Formatting.Indented)
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string tempPath = $"{filePath}.tmp_{Guid.NewGuid():N}";
            string json = JsonConvert.SerializeObject(data, formatting);

            await _fileLock.WaitAsync();
            try
            {
                await File.WriteAllTextAsync(tempPath, json, Encoding.UTF8);

                if (File.Exists(filePath)) File.Delete(filePath);
                File.Move(tempPath, filePath);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LabKit.Storage] Error writing {filePath}: {ex.Message}");
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
                return false;
            }
            finally
            {
                _fileLock.Release();
            }
        }
    }
}
