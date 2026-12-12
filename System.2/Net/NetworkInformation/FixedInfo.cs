using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F7 RID: 759
	internal struct FixedInfo
	{
		// Token: 0x06001AB1 RID: 6833 RVA: 0x00080C18 File Offset: 0x0007EE18
		internal FixedInfo(FIXED_INFO info)
		{
			this.info = info;
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x00080C21 File Offset: 0x0007EE21
		internal string HostName
		{
			get
			{
				return this.info.hostName;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x00080C2E File Offset: 0x0007EE2E
		internal string DomainName
		{
			get
			{
				return this.info.domainName;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x00080C3B File Offset: 0x0007EE3B
		internal NetBiosNodeType NodeType
		{
			get
			{
				return this.info.nodeType;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x00080C48 File Offset: 0x0007EE48
		internal string ScopeId
		{
			get
			{
				return this.info.scopeId;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x00080C55 File Offset: 0x0007EE55
		internal bool EnableRouting
		{
			get
			{
				return this.info.enableRouting;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00080C62 File Offset: 0x0007EE62
		internal bool EnableProxy
		{
			get
			{
				return this.info.enableProxy;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x00080C6F File Offset: 0x0007EE6F
		internal bool EnableDns
		{
			get
			{
				return this.info.enableDns;
			}
		}

		// Token: 0x04001A9C RID: 6812
		internal FIXED_INFO info;
	}
}
