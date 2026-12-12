using System;

namespace System.Net.Configuration
{
	// Token: 0x02000347 RID: 839
	internal sealed class SmtpSpecifiedPickupDirectoryElementInternal
	{
		// Token: 0x06001E11 RID: 7697 RVA: 0x0008D407 File Offset: 0x0008B607
		internal SmtpSpecifiedPickupDirectoryElementInternal(SmtpSpecifiedPickupDirectoryElement element)
		{
			this.pickupDirectoryLocation = element.PickupDirectoryLocation;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x0008D41B File Offset: 0x0008B61B
		internal string PickupDirectoryLocation
		{
			get
			{
				return this.pickupDirectoryLocation;
			}
		}

		// Token: 0x04001C98 RID: 7320
		private string pickupDirectoryLocation;
	}
}
