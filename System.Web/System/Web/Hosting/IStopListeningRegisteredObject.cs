using System;

namespace System.Web.Hosting
{
	/// <summary>[Supported in the .NET Framework 4.5.1 and later versions] Listens for GL_STOP_LISTENING notifications from IIS.</summary>
	// Token: 0x0200079A RID: 1946
	public interface IStopListeningRegisteredObject : IRegisteredObject
	{
		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions] Stops listening for new requests.</summary>
		// Token: 0x06005CA0 RID: 23712
		void StopListening();
	}
}
