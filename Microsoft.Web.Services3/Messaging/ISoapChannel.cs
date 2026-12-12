using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x02000096 RID: 150
	public interface ISoapChannel
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004CA RID: 1226
		SoapChannelCapabilities Capabilities { get; }

		// Token: 0x060004CB RID: 1227
		void Close();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060004CC RID: 1228
		// (remove) Token: 0x060004CD RID: 1229
		event EventHandler Closed;

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004CE RID: 1230
		bool IsClosed { get; }
	}
}
