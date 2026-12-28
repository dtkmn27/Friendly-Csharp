using System.IO;
using SC.Basics;
namespace SC.IO{
    public class SCFile{
    public static string ReadAllTextInFile(string path){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return "";
        }
    return File.ReadAllText(path);
    }
    public static void WriteTextAtEndOfFile(string path, ReadOnlySpan<char> text){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.AppendAllText(path, text);
    }
    public static void WriteInFileAndOverwrite(string path, string? text){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.WriteAllText(path, text);
    }
    public static void WriteInFileAndOverwrite(string path, ReadOnlySpan<char> text){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.WriteAllText(path, text);
    }
    public static bool Exists(string path){
        if(string.IsNullOrWhiteSpace(path)){
            return false;
        }
        if(File.Exists(path)){
            return true;
        }
        return false;
    }
    public static void Copy(string source, string destination){
        if(string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.Copy(source, destination);
    }
    public static void WriteSeveralLines(string path, string[] lines){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.WriteAllLines(path, lines);
    }
    public static void WriteSeveralLines(string path, List<string> lines){
        if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.WriteAllLines(path, lines);
    }
    public static void MoveFile(string source, string destination){
        if(string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.Move(source, destination);
    }
    public static void RenameFile(string oldName, string newName){
        if(string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.Move(oldName, newName);
    }
    public static void Duplicate(string source, string destination){
        if(string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
        }
        File.Copy(source, destination);
    }
    }
    public class SCFolders{
        public static bool Exists(string path){
            if(string.IsNullOrWhiteSpace(path)){
                return false;
            }
            if(Directory.Exists(path)){
                return true;
            }
            return false;
        }
        public static void CreateFolder(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
            }
            Directory.CreateDirectory(path);
        }
        public static void DeleteFolder(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
            }
            Directory.Delete(path);
        }
        public static void DeleteFolderAndContents(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
            }
            Directory.Delete(path, true);
        }
        public static void MoveFolder(string source, string destination){
            if(string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return;
            }
            Directory.Move(source, destination);
        }
        public static string[] GetFilesFromFolder(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return Array.Empty<string>();
            }
            return Directory.GetFiles(path);
        }
        public static string[] GetFoldersFromFolder(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return Array.Empty<string>();
            }
            return Directory.GetDirectories(path);
        }
        public static string[] GetEntriesFromFolder(string path){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return Array.Empty<string>();
            }
            return Directory.GetFileSystemEntries(path);
        }
        public static string[] GetEntriesFromFolder(string path, string pattern){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return Array.Empty<string>();
            }
            return Directory.GetFileSystemEntries(path, pattern);
        }
        public static string[] GetEntriesFromFolder(string path, string pattern, SearchOption option){
            if(string.IsNullOrWhiteSpace(path)){
            SCLanguage.ShowNullError();
            SCLanguage.ExecuteCode(0);
            return Array.Empty<string>();
            }
            return Directory.GetFileSystemEntries(path, pattern, option);
        }
    }
}