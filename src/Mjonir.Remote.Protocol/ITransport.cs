using System;
using System.Threading.Tasks;

namespace Mjonir.Remote.Protocol
{
    public interface IMjonirRemoteTransportConnection : IDisposable
    {
        Task Send(object data);
        event Action<IMjonirRemoteTransportConnection, object> OnMessage;
        event Action<IMjonirRemoteTransportConnection, Exception> OnException;
        void Start();
    }
}
