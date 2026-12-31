using System.Threading.Tasks;
using Android.Content;
using Mjonir.Android.Platform.Specific.Helpers;
using Mjonir.Input;

namespace Mjonir.Android.Platform
{
    internal class DataTransferToClipDataWrapper(IDataTransfer dataTransfer)
    {
        public Task<ClipData?> GetClipData() => ClipDataHelper.GetClipData(dataTransfer, this);
    }
}
