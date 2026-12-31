using System;
using System.Threading.Tasks;
using Mjonir.Remote.Protocol;

namespace Mjonir.DesignerSupport.Remote
{
    class DetachableTransportConnection : IMjonirRemoteTransportConnection
    {
        private IMjonirRemoteTransportConnection _inner;

        public DetachableTransportConnection(IMjonirRemoteTransportConnection inner)
        {
            _inner = inner;
            _inner.OnMessage += FireOnMessage;
        }

        public void Dispose()
        {
            if (_inner != null)
                _inner.OnMessage -= FireOnMessage;
            _inner = null;
        }

        public void FireOnMessage(IMjonirRemoteTransportConnection transport, object obj) => OnMessage?.Invoke(transport, obj);

        public Task Send(object data)
        {
            return _inner?.Send(data);
        }

        public event Action<IMjonirRemoteTransportConnection, object> OnMessage;

        public event Action<IMjonirRemoteTransportConnection, Exception> OnException
        {
            add {}
            remove {}
        }

        public void Start() => _inner?.Start();
    }
}
