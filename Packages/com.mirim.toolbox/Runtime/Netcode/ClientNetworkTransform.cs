using Unity.Netcode.Components;
using UnityEngine;

namespace Mirim.Toolbox.Netcode
{
    public class ClientNetworkTransform : NetworkTransform
    {
        public bool serverAuthoritative = false;
        protected override bool OnIsServerAuthoritative()
        {
            return serverAuthoritative;
        }
    }
}
