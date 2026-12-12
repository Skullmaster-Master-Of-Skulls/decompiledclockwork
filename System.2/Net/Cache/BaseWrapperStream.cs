using System;
using System.IO;

namespace System.Net.Cache
{
	// Token: 0x0200031A RID: 794
	internal abstract class BaseWrapperStream : Stream, IRequestLifetimeTracker
	{
		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001C3D RID: 7229 RVA: 0x0008660A File Offset: 0x0008480A
		protected Stream WrappedStream
		{
			get
			{
				return this.m_WrappedStream;
			}
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00086612 File Offset: 0x00084812
		public BaseWrapperStream(Stream wrappedStream)
		{
			this.m_WrappedStream = wrappedStream;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00086624 File Offset: 0x00084824
		public void TrackRequestLifetime(long requestStartTimestamp)
		{
			IRequestLifetimeTracker requestLifetimeTracker = this.m_WrappedStream as IRequestLifetimeTracker;
			requestLifetimeTracker.TrackRequestLifetime(requestStartTimestamp);
		}

		// Token: 0x04001B7A RID: 7034
		private Stream m_WrappedStream;
	}
}
