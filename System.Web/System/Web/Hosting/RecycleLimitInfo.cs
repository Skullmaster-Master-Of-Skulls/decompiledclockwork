using System;

namespace System.Web.Hosting
{
	/// <summary>Describes the level of memory pressure detected.</summary>
	// Token: 0x02000785 RID: 1925
	public sealed class RecycleLimitInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.RecycleLimitInfo" /> class.</summary>
		/// <param name="currentPrivateBytes">Detected private bytes usage for the current process.</param>
		/// <param name="recycleLimit">The determined private bytes limit for the current process.</param>
		/// <param name="recycleLimitNearFrequency">An enum indicating how frequently the memory monitor perceives we are asking listeners to react to the approaching memory threshold.</param>
		// Token: 0x06005C43 RID: 23619 RVA: 0x0013F374 File Offset: 0x0013D574
		public RecycleLimitInfo(long currentPrivateBytes, long recycleLimit, RecycleLimitNotificationFrequency recycleLimitNearFrequency)
		{
			this._currentPB = currentPrivateBytes;
			this._recycleLimit = recycleLimit;
			this._recycleLimitNearFrequency = recycleLimitNearFrequency;
			this._requestGC = false;
		}

		/// <summary>Gets the detected private bytes usage for the current process.</summary>
		/// <returns>The detected private bytes usage for the current process.</returns>
		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x06005C44 RID: 23620 RVA: 0x0013F398 File Offset: 0x0013D598
		public long CurrentPrivateBytes
		{
			get
			{
				return this._currentPB;
			}
		}

		/// <summary>Gets the determined private bytes limit for the current process.</summary>
		/// <returns>The determined private bytes limit for the current process.</returns>
		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x06005C45 RID: 23621 RVA: 0x0013F3A0 File Offset: 0x0013D5A0
		public long RecycleLimit
		{
			get
			{
				return this._recycleLimit;
			}
		}

		/// <summary>Gets an enum that indicates how frequently the memory monitor perceives we are asking listeners to react to the approaching memory threshold. Subscribers tailor their reactions to the event to be more severe or benign based on this frequency.</summary>
		/// <returns>An enum that indicates how frequently listeners should react.</returns>
		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06005C46 RID: 23622 RVA: 0x0013F3A8 File Offset: 0x0013D5A8
		public RecycleLimitNotificationFrequency TrimFrequency
		{
			get
			{
				return this._recycleLimitNearFrequency;
			}
		}

		/// <summary>Sets a Boolean value returned to the source of the observable event that may be used to indicate whether the source of the event should induce a Garbage Collection after all observers have processed the event.</summary>
		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06005C47 RID: 23623 RVA: 0x0013F3B0 File Offset: 0x0013D5B0
		// (set) Token: 0x06005C48 RID: 23624 RVA: 0x0013F3B8 File Offset: 0x0013D5B8
		public bool RequestGC
		{
			get
			{
				return this._requestGC;
			}
			set
			{
				this._requestGC = this._requestGC || value;
			}
		}

		// Token: 0x04003091 RID: 12433
		private long _currentPB;

		// Token: 0x04003092 RID: 12434
		private long _recycleLimit;

		// Token: 0x04003093 RID: 12435
		private RecycleLimitNotificationFrequency _recycleLimitNearFrequency;

		// Token: 0x04003094 RID: 12436
		private bool _requestGC;
	}
}
