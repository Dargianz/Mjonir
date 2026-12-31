using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;

namespace Mjonir.Browser.Interop;

internal static partial class StorageHelper
{
    [JSImport("Caniuse.hasNativeFilePicker", MjonirModule.MainModuleName)]
    public static partial bool HasNativeFilePicker();

    [JSImport("StorageProvider.selectFolderDialog", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> SelectFolderDialog(JSObject? startIn, bool preferPolyfill);

    [JSImport("StorageProvider.openFileDialog", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> OpenFileDialog(JSObject? startIn, bool multiple,
        [JSMarshalAs<JSType.Array<JSType.Any>>] object[]? types, bool excludeAcceptAllOption, bool preferPolyfill);

    [JSImport("StorageProvider.saveFileDialog", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> SaveFileDialog(JSObject? startIn, string? suggestedName,
        [JSMarshalAs<JSType.Array<JSType.Any>>] object[]? types, bool excludeAcceptAllOption, bool preferPolyfill);

    [JSImport("StorageItem.createWellKnownDirectory", MjonirModule.StorageModuleName)]
    public static partial JSObject CreateWellKnownDirectory(string wellKnownDirectory);
    
    [JSImport("StorageProvider.openBookmark", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> OpenBookmark(string key);

    [JSImport("StorageItem.saveBookmark", MjonirModule.StorageModuleName)]
    public static partial Task<string?> SaveBookmark(JSObject item);

    [JSImport("StorageItem.deleteBookmark", MjonirModule.StorageModuleName)]
    public static partial Task DeleteBookmark(JSObject item);

    [JSImport("StorageItem.getProperties", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> GetProperties(JSObject item);

    [JSImport("StorageItem.openWrite", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject> OpenWrite(JSObject item);

    [JSImport("StorageItem.openRead", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject> OpenRead(JSObject item);
    
    [JSImport("StorageItem.createFromHandle", MjonirModule.StorageModuleName)]
    public static partial JSObject? StorageItemFromHandle(JSObject handle);

    [JSImport("StorageItem.getItemsIterator", MjonirModule.StorageModuleName)]
    [return: JSMarshalAs<JSType.Object>]
    public static partial JSObject? GetItemsIterator(JSObject item);

    [JSImport("StorageItems.itemsArray", MjonirModule.StorageModuleName)]
    public static partial JSObject[] ItemsArray(JSObject item);
    
    [JSImport("StorageItems.filesToItemsArray", MjonirModule.StorageModuleName)]
    public static partial JSObject[] FilesToItemsArray(JSObject item);

    [JSImport("StorageProvider.createAcceptType", MjonirModule.StorageModuleName)]
    public static partial JSObject CreateAcceptType(string description, string[] mimeTypes, string[]? extensions);

    [JSImport("StorageItem.deleteAsync", MjonirModule.StorageModuleName)]
    public static partial Task DeleteAsync(JSObject fileHandle);
    
    [JSImport("StorageItem.moveAsync", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> MoveAsync(JSObject fileHandle, JSObject destinationFolder);
    
    [JSImport("StorageItem.createFile", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> CreateFile(JSObject folderHandle, string name);
    
    [JSImport("StorageItem.createFolder", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> CreateFolder(JSObject folderHandle, string name);

    [JSImport("StorageItem.getFile", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> GetFile(JSObject folderHandle, string name);

    [JSImport("StorageItem.getFolder", MjonirModule.StorageModuleName)]
    public static partial Task<JSObject?> GetFolder(JSObject folderHandle, string name);
}
