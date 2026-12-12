using System;
using System.Collections;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D2 RID: 210
	public sealed class SoapTcpTransportOptions : ICloneable
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x0001D4AC File Offset: 0x0001C4AC
		public object Clone()
		{
			return new SoapTcpTransportOptions
			{
				DefaultPort = this._defaultPort,
				ExclusiveAddressUse = this._exclusiveUse,
				NoDelay = this._noDelay,
				InboundConnectionLimit = this._outboundLimit,
				OutboundConnectionLimit = this._inboundLimit,
				IdleTimeout = this._idleTimeout,
				ReceiveTimeout = this._receiveTimeout,
				SendTimeout = this._sendTimeout
			};
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001D520 File Offset: 0x0001C520
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0001D528 File Offset: 0x0001C528
		public int InboundConnectionLimit
		{
			get
			{
				return this._inboundLimit;
			}
			set
			{
				if (value < -1 || value == 0)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("WSE828", new object[] { value }));
				}
				this._inboundLimit = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0001D564 File Offset: 0x0001C564
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0001D56C File Offset: 0x0001C56C
		public int OutboundConnectionLimit
		{
			get
			{
				return this._outboundLimit;
			}
			set
			{
				if (value < -1 || value == 0)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("WSE829", new object[] { value }));
				}
				this._outboundLimit = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001D5A8 File Offset: 0x0001C5A8
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0001D5B0 File Offset: 0x0001C5B0
		public bool DefaultAllow
		{
			get
			{
				return this._defaultAllow;
			}
			set
			{
				this._defaultAllow = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0001D5B9 File Offset: 0x0001C5B9
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0001D5C1 File Offset: 0x0001C5C1
		public int DefaultPort
		{
			get
			{
				return this._defaultPort;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("DefaultPort");
				}
				this._defaultPort = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0001D5D9 File Offset: 0x0001C5D9
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0001D5E1 File Offset: 0x0001C5E1
		public bool ExclusiveAddressUse
		{
			get
			{
				return this._exclusiveUse;
			}
			set
			{
				this._exclusiveUse = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0001D5EA File Offset: 0x0001C5EA
		public ArrayList HostsAllow
		{
			get
			{
				return this._hostsAllow;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0001D5F2 File Offset: 0x0001C5F2
		public ArrayList HostsDeny
		{
			get
			{
				return this._hostsDeny;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001D5FA File Offset: 0x0001C5FA
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0001D602 File Offset: 0x0001C602
		public int IdleTimeout
		{
			get
			{
				return this._idleTimeout;
			}
			set
			{
				if (value < 30000 && value != -1)
				{
					throw new ArgumentOutOfRangeException("IdleTimeout", SR.GetString("WSE812"));
				}
				this._idleTimeout = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0001D62C File Offset: 0x0001C62C
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0001D634 File Offset: 0x0001C634
		public bool NoDelay
		{
			get
			{
				return this._noDelay;
			}
			set
			{
				this._noDelay = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001D63D File Offset: 0x0001C63D
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001D648 File Offset: 0x0001C648
		public int ReceiveTimeout
		{
			get
			{
				return this._receiveTimeout;
			}
			set
			{
				if (value < 10000 && value != -1)
				{
					throw new ArgumentOutOfRangeException("ReceiveTimeout", SR.GetString("WSE830", new object[] { "ReceiveTimeout", "10000", value }));
				}
				this._receiveTimeout = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0001D69E File Offset: 0x0001C69E
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0001D6A8 File Offset: 0x0001C6A8
		public int SendTimeout
		{
			get
			{
				return this._sendTimeout;
			}
			set
			{
				if (value < 10000 && value != -1)
				{
					throw new ArgumentOutOfRangeException("SendTimeout", SR.GetString("WSE830", new object[] { "SendTimeout", "10000", value }));
				}
				this._sendTimeout = value;
			}
		}

		// Token: 0x04000553 RID: 1363
		private bool _defaultAllow = true;

		// Token: 0x04000554 RID: 1364
		private int _defaultPort = 8081;

		// Token: 0x04000555 RID: 1365
		private bool _exclusiveUse = true;

		// Token: 0x04000556 RID: 1366
		private ArrayList _hostsAllow = new ArrayList();

		// Token: 0x04000557 RID: 1367
		private ArrayList _hostsDeny = new ArrayList();

		// Token: 0x04000558 RID: 1368
		private int _idleTimeout = 120000;

		// Token: 0x04000559 RID: 1369
		private int _receiveTimeout = 90000;

		// Token: 0x0400055A RID: 1370
		private int _sendTimeout = 90000;

		// Token: 0x0400055B RID: 1371
		private bool _noDelay = true;

		// Token: 0x0400055C RID: 1372
		private int _inboundLimit = 16;

		// Token: 0x0400055D RID: 1373
		private int _outboundLimit = 16;
	}
}
