using System;
using System.ComponentModel;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides data for the <see cref="E:System.Net.NetworkInformation.Ping.PingCompleted" /> event.</summary>
	// Token: 0x020002E9 RID: 745
	public class PingCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001A0D RID: 6669 RVA: 0x0007E874 File Offset: 0x0007CA74
		internal PingCompletedEventArgs(PingReply reply, Exception error, bool cancelled, object userToken)
			: base(error, cancelled, userToken)
		{
			this.reply = reply;
		}

		/// <summary>Gets an object that contains data that describes an attempt to send an Internet Control Message Protocol (ICMP) echo request message and receive a corresponding ICMP echo reply message.</summary>
		/// <returns>A <see cref="T:System.Net.NetworkInformation.PingReply" /> object that describes the results of the ICMP echo request.</returns>
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x0007E887 File Offset: 0x0007CA87
		public PingReply Reply
		{
			get
			{
				return this.reply;
			}
		}

		// Token: 0x04001A55 RID: 6741
		private PingReply reply;
	}
}
