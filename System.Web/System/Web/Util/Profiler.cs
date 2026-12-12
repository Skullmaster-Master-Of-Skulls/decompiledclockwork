using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000214 RID: 532
	internal class Profiler
	{
		// Token: 0x060019B1 RID: 6577 RVA: 0x00050480 File Offset: 0x0004E680
		internal Profiler()
		{
			this._requestsToProfile = 10;
			this._outputMode = TraceMode.SortByTime;
			this._localOnly = true;
			this._mostRecent = false;
			this._requests = new Queue(this._requestsToProfile);
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000504B6 File Offset: 0x0004E6B6
		// (set) Token: 0x060019B3 RID: 6579 RVA: 0x000504BE File Offset: 0x0004E6BE
		internal bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				this._isEnabled = value;
				this._oldEnabled = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x000504CE File Offset: 0x0004E6CE
		// (set) Token: 0x060019B5 RID: 6581 RVA: 0x000504F3 File Offset: 0x0004E6F3
		internal bool PageOutput
		{
			get
			{
				return this._pageOutput && (!this._localOnly || HttpContext.Current.Request.IsLocal);
			}
			set
			{
				this._pageOutput = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x000504FC File Offset: 0x0004E6FC
		// (set) Token: 0x060019B7 RID: 6583 RVA: 0x00050504 File Offset: 0x0004E704
		internal TraceMode OutputMode
		{
			get
			{
				return this._outputMode;
			}
			set
			{
				this._outputMode = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x0005050D File Offset: 0x0004E70D
		// (set) Token: 0x060019B9 RID: 6585 RVA: 0x00050515 File Offset: 0x0004E715
		internal bool LocalOnly
		{
			get
			{
				return this._localOnly;
			}
			set
			{
				this._localOnly = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0005051E File Offset: 0x0004E71E
		// (set) Token: 0x060019BB RID: 6587 RVA: 0x00050526 File Offset: 0x0004E726
		internal bool MostRecent
		{
			get
			{
				return this._mostRecent;
			}
			set
			{
				this._mostRecent = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x0005052F File Offset: 0x0004E72F
		internal bool IsConfigEnabled
		{
			get
			{
				return this._oldEnabled;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00050537 File Offset: 0x0004E737
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x0005053F File Offset: 0x0004E73F
		internal int RequestsToProfile
		{
			get
			{
				return this._requestsToProfile;
			}
			set
			{
				if (value > 10000)
				{
					value = 10000;
				}
				this._requestsToProfile = value;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x00050557 File Offset: 0x0004E757
		internal int RequestsRemaining
		{
			get
			{
				return this._requestsToProfile - this._requests.Count;
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x0005056B File Offset: 0x0004E76B
		internal void Reset()
		{
			this._requests = new Queue(this._requestsToProfile);
			if (this._requestsToProfile != 0)
			{
				this._isEnabled = this._oldEnabled;
				return;
			}
			this._isEnabled = false;
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0005059A File Offset: 0x0004E79A
		internal void StartRequest(HttpContext context)
		{
			context.Trace.VerifyStart();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x000505A8 File Offset: 0x0004E7A8
		internal void EndRequest(HttpContext context)
		{
			context.Trace.EndRequest();
			if (!this.IsEnabled)
			{
				return;
			}
			Queue requests = this._requests;
			lock (requests)
			{
				this._requests.Enqueue(context.Trace.GetData());
				if (this.MostRecent && this._requests.Count > this._requestsToProfile)
				{
					this._requests.Dequeue();
				}
			}
			if (!this.MostRecent && this._requests.Count >= this._requestsToProfile)
			{
				this.EndProfiling();
			}
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x00050654 File Offset: 0x0004E854
		internal void EndProfiling()
		{
			this._isEnabled = false;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0005065D File Offset: 0x0004E85D
		internal IList GetData()
		{
			return this._requests.ToArray();
		}

		// Token: 0x040017E2 RID: 6114
		private int _requestsToProfile;

		// Token: 0x040017E3 RID: 6115
		private Queue _requests;

		// Token: 0x040017E4 RID: 6116
		private bool _pageOutput;

		// Token: 0x040017E5 RID: 6117
		private bool _isEnabled;

		// Token: 0x040017E6 RID: 6118
		private bool _oldEnabled;

		// Token: 0x040017E7 RID: 6119
		private bool _localOnly;

		// Token: 0x040017E8 RID: 6120
		private bool _mostRecent;

		// Token: 0x040017E9 RID: 6121
		private TraceMode _outputMode;
	}
}
