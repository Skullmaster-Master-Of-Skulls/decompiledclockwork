using System;

namespace System.Net
{
	// Token: 0x020001A5 RID: 421
	internal struct WriteHeadersCallbackState
	{
		// Token: 0x0600104A RID: 4170 RVA: 0x000573F8 File Offset: 0x000555F8
		internal WriteHeadersCallbackState(HttpWebRequest request, ConnectStream stream)
		{
			this.request = request;
			this.stream = stream;
		}

		// Token: 0x04001366 RID: 4966
		internal HttpWebRequest request;

		// Token: 0x04001367 RID: 4967
		internal ConnectStream stream;
	}
}
