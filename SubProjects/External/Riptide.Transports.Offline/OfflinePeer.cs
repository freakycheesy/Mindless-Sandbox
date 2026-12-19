using System;
using System.Collections.Generic;
using System.Text;

namespace Riptide.Transports.Offline
{
    public abstract class OfflinePeer
    {
        protected internal abstract void Send(byte[] dataBuffer, int amount);
    }
}
