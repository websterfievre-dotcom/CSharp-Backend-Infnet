using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleFileIO.Io
{
    public static class FileSystemManager
    {

        public static List<string> GetDrives()
        {
            List<string> drives = new List<string>();

            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in allDrives)
            {
                drives.Add(drive.Name);
            }

            return drives;
        }

        public static List<string> GetFolders(string rootFolder)
        {
            List<string> foldersFound = new List<string>();

            try
            {
                EnumerationOptions options = new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    RecurseSubdirectories = true,
                    MaxRecursionDepth = 1,
                };

                string fullPath = Path.GetFullPath(rootFolder);
                List<string> folders = new(Directory.GetDirectories(fullPath,"*", options));

                foreach (string folder in folders)
                {
                    DirectoryInfo folderInfo = new(folder);
                    string displayText = $"{folderInfo.FullName} / {folderInfo.CreationTime}";
                    foldersFound.Add(displayText);
                }

                foldersFound.Sort();
                return foldersFound;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<string> GetFiles(string rootFolder)
        {
            List<string> filesFound = new List<string>();

            try
            {
                EnumerationOptions options = new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    RecurseSubdirectories = true,
                    MaxRecursionDepth = 1,
                };

                string fullPath = Path.GetFullPath(rootFolder);
                List<string> files = new(Directory.GetFiles(fullPath, "*", options));
                
                foreach (string file in files)
                {
                    FileInfo fileInfo = new(file);
                    string displayText = $"Arquivo: {fileInfo.FullName} / Último acesso: {fileInfo.LastAccessTime}";
                    filesFound.Add(displayText);
                }

                filesFound.Sort();
                return filesFound;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<string> GetFiles(string rootFolder, string pattern)
        {
            List<string> filesFound = new List<string>();

            try
            {
                EnumerationOptions options = new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    RecurseSubdirectories = true,
                    MaxRecursionDepth = 1,
                };

                string fullPath = Path.GetFullPath(rootFolder);
                List<string> files = new(Directory.GetFiles(fullPath, pattern, options));

                foreach (string file in files)
                {
                    FileInfo fileInfo = new(file);
                    string displayText = $"Arquivo: {fileInfo.FullName} / Último acesso: {fileInfo.LastAccessTime}";
                    filesFound.Add(displayText);
                }

                filesFound.Sort();
                return filesFound;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void CopiarArquivo(string origin, string target)
        {
            try
            {
                if (File.Exists(origin))
                {
                    File.Copy(origin, target, overwrite: true);
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Erro: O arquivo de origem não foi encontrado. Detalhes: {ex.Message}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Erro: A pasta de origem ou de destino não existe. Detalhes: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Erro: Acesso negado. Você não tem permissão para ler a origem ou gravar no destino. Detalhes: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erro de I/O: Ocorreu um problema físico ou o arquivo está bloqueado. Detalhes: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        public static void DeleteFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("Aviso: O arquivo já não existia no diretório.");
                    return;
                }

                File.Delete(path);
                Console.WriteLine("Arquivo excluído com sucesso!");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Você não tem permissão para deletar este arquivo ou ele é apenas leitura (Read-Only). Detalhes: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erro de I/O: O arquivo não pôde ser deletado porque está sendo usado por outro programa.\nDetalhes: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado ao excluir: {ex.Message}");
            }
        }

        public static void DeleteDirectory(string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Console.WriteLine("Aviso: O diretório informado não existe.");
                    return;
                }

                Directory.Delete(folderPath, recursive: true);
                Console.WriteLine("Diretório e todo o seu conteúdo foram excluídos!");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Acesso negado ou arquivos 'Somente Leitura detectados'. Detalhes: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Não foi possível deletar porque um arquivo ou subpasta está sendo usado por outro processo. Detalhes: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        public static void CompressFolder(string source, string target)
        {
            try
            {
                if (!Directory.Exists(source))
                {
                    Console.WriteLine("Erro: A pasta de origem não existe.");
                    return;
                }

                string zipFolder = Path.GetDirectoryName(target) ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(zipFolder))
                {
                    Directory.CreateDirectory(zipFolder);
                }

                if (File.Exists(target))
                {
                    File.Delete(target);
                }

                ZipFile.CreateFromDirectory(source, target, CompressionLevel.Optimal, false);
                Console.WriteLine("Pasta compactada com sucesso!");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Erro: Permissão negada para ler a pasta ou gravar o arquivo ZIP.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erro de I/O: Um arquivo pode estar travado ou o disco está cheio. Detalhes: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        public static void ExtractZipFile(string zipPath, string targetPath)
        {
            try
            {
                ZipFile.ExtractToDirectory(zipPath, targetPath, overwriteFiles: true);
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Erro: Um dos caminhos fornecidos está nulo.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Erro: O arquivo ZIP de origem não foi encontrado.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Erro: Permissão negada para ler o ZIP ou gravar na pasta de destino.");
            }
            catch (InvalidDataException)
            {
                Console.WriteLine("Erro: O arquivo não é um ZIP válido ou está corrompido.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erro de I/O (disco cheio, arquivo em uso, etc): {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        public static void ReadZipFileContents(string zipPath)
        {

            using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Read))
            {
                Console.WriteLine($"--- Arquivos dentro de: {Path.GetFileName(zipPath)} ---");

                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (!string.IsNullOrEmpty(entry.Name))
                    {
                        Console.WriteLine(entry.FullName);
                    }
                }
            }
        }

        #region Streams

        public static void CreateTextFile(string path, string contents)
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, contents);
            }
            else
            {
                string appendContents = Environment.NewLine + contents;
                File.AppendAllText(path, appendContents);
            }
        }

        public static string GetTextFileContents(string path)
        {
            string contents = string.Empty;

            if (File.Exists(path))
            {
                contents = File.ReadAllText(path);
            }

            return contents;
        }

        #endregion
    }
}
