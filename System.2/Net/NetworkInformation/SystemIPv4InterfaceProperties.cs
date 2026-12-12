using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FE RID: 766
	internal class SystemIPv4InterfaceProperties : IPv4InterfaceProperties
	{
		// Token: 0x06001B13 RID: 6931 RVA: 0x000813E0 File Offset: 0x0007F5E0
		internal SystemIPv4InterfaceProperties(FixedInfo fixedInfo, IpAdapterAddresses ipAdapterAddresses)
		{
			this.index = ipAdapterAddresses.index;
			this.routingEnabled = fixedInfo.EnableRouting;
			this.dhcpEnabled = (ipAdapterAddresses.flags & AdapterFlags.DhcpEnabled) > (AdapterFlags)0;
			this.haveWins = ipAdapterAddresses.firstWinsServerAddress != IntPtr.Zero;
			this.mtu = ipAdapterAddresses.mtu;
			this.GetPerAdapterInfo(ipAdapterAddresses.index);
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x0008144B File Offset: 0x0007F64B
		public override bool UsesWins
		{
			get
			{
				return this.haveWins;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x00081453 File Offset: 0x0007F653
		public override bool IsDhcpEnabled
		{
			get
			{
				return this.dhcpEnabled;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0008145B File Offset: 0x0007F65B
		public override bool IsForwardingEnabled
		{
			get
			{
				return this.routingEnabled;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00081463 File Offset: 0x0007F663
		public override bool IsAutomaticPrivateAddressingEnabled
		{
			get
			{
				return this.autoConfigEnabled;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0008146B File Offset: 0x0007F66B
		public override bool IsAutomaticPrivateAddressingActive
		{
			get
			{
				return this.autoConfigActive;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x00081473 File Offset: 0x0007F673
		public override int Mtu
		{
			get
			{
				return (int)this.mtu;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0008147B File Offset: 0x0007F67B
		public override int Index
		{
			get
			{
				return (int)this.index;
			}
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00081484 File Offset: 0x0007F684
		private void GetPerAdapterInfo(uint index)
		{
			if (index != 0U)
			{
				uint num = 0U;
				SafeLocalFree safeLocalFree = null;
				uint num2 = UnsafeNetInfoNativeMethods.GetPerAdapterInfo(index, SafeLocalFree.Zero, ref num);
				while (num2 == 111U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)num);
						num2 = UnsafeNetInfoNativeMethods.GetPerAdapterInfo(index, safeLocalFree, ref num);
						if (num2 == 0U)
						{
							IpPerAdapterInfo ipPerAdapterInfo = (IpPerAdapterInfo)Marshal.PtrToStructure(safeLocalFree.DangerousGetHandle(), typeof(IpPerAdapterInfo));
							this.autoConfigEnabled = ipPerAdapterInfo.autoconfigEnabled;
							this.autoConfigActive = ipPerAdapterInfo.autoconfigActive;
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (num2 != 0U)
				{
					throw new NetworkInformationException((int)num2);
				}
			}
		}

		// Token: 0x04001AB7 RID: 6839
		private bool haveWins;

		// Token: 0x04001AB8 RID: 6840
		private bool dhcpEnabled;

		// Token: 0x04001AB9 RID: 6841
		private bool routingEnabled;

		// Token: 0x04001ABA RID: 6842
		private bool autoConfigEnabled;

		// Token: 0x04001ABB RID: 6843
		private bool autoConfigActive;

		// Token: 0x04001ABC RID: 6844
		private uint index;

		// Token: 0x04001ABD RID: 6845
		private uint mtu;
	}
}
