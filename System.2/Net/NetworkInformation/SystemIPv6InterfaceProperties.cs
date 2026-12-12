using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FF RID: 767
	internal class SystemIPv6InterfaceProperties : IPv6InterfaceProperties
	{
		// Token: 0x06001B1C RID: 6940 RVA: 0x0008151C File Offset: 0x0007F71C
		internal SystemIPv6InterfaceProperties(uint index, uint mtu, uint[] zoneIndices)
		{
			this.index = index;
			this.mtu = mtu;
			this.zoneIndices = zoneIndices;
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00081539 File Offset: 0x0007F739
		public override int Index
		{
			get
			{
				return (int)this.index;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x00081541 File Offset: 0x0007F741
		public override int Mtu
		{
			get
			{
				return (int)this.mtu;
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00081549 File Offset: 0x0007F749
		public override long GetScopeId(ScopeLevel scopeLevel)
		{
			if (scopeLevel < ScopeLevel.None || scopeLevel >= (ScopeLevel)this.zoneIndices.Length)
			{
				throw new ArgumentOutOfRangeException("scopeLevel");
			}
			return (long)((ulong)this.zoneIndices[(int)scopeLevel]);
		}

		// Token: 0x04001ABE RID: 6846
		private uint index;

		// Token: 0x04001ABF RID: 6847
		private uint mtu;

		// Token: 0x04001AC0 RID: 6848
		private uint[] zoneIndices;
	}
}
