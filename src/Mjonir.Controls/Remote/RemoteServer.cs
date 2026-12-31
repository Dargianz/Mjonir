using System;
using Mjonir.Controls.Embedding;
using Mjonir.Controls.Remote.Server;
using Mjonir.Metadata;
using Mjonir.Remote.Protocol;

namespace Mjonir.Controls.Remote
{
    internal class RemoteServer : IDisposable
    {
        private EmbeddableControlRoot _topLevel;

        class EmbeddableRemoteServerTopLevelImpl : RemoteServerTopLevelImpl
        {
            public EmbeddableRemoteServerTopLevelImpl(IMjonirRemoteTransportConnection transport) : base(transport)
            {
            }
        }
        
        public RemoteServer(IMjonirRemoteTransportConnection transport)
        {
            _topLevel = new EmbeddableControlRoot(new EmbeddableRemoteServerTopLevelImpl(transport));
            _topLevel.Prepare();
            _topLevel.StartRendering();
            //TODO: Somehow react on closed connection?
        }

        public object? Content
        {
            get => _topLevel.Content;
            set => _topLevel.Content = value;
        }

        public void Dispose()
        {
            _topLevel.StopRendering();
            _topLevel.Dispose();
        }
    }
}
