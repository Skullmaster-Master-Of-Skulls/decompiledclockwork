using System;
using System.Configuration;
using System.Net.Mail;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x02000343 RID: 835
	internal sealed class SmtpSectionInternal
	{
		// Token: 0x06001DEB RID: 7659 RVA: 0x0008CE84 File Offset: 0x0008B084
		internal SmtpSectionInternal(SmtpSection section)
		{
			this.deliveryMethod = section.DeliveryMethod;
			this.deliveryFormat = section.DeliveryFormat;
			this.from = section.From;
			this.network = new SmtpNetworkElementInternal(section.Network);
			this.specifiedPickupDirectory = new SmtpSpecifiedPickupDirectoryElementInternal(section.SpecifiedPickupDirectory);
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x0008CEDD File Offset: 0x0008B0DD
		internal SmtpDeliveryMethod DeliveryMethod
		{
			get
			{
				return this.deliveryMethod;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x0008CEE5 File Offset: 0x0008B0E5
		internal SmtpDeliveryFormat DeliveryFormat
		{
			get
			{
				return this.deliveryFormat;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0008CEED File Offset: 0x0008B0ED
		internal SmtpNetworkElementInternal Network
		{
			get
			{
				return this.network;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x0008CEF5 File Offset: 0x0008B0F5
		internal string From
		{
			get
			{
				return this.from;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0008CEFD File Offset: 0x0008B0FD
		internal SmtpSpecifiedPickupDirectoryElementInternal SpecifiedPickupDirectory
		{
			get
			{
				return this.specifiedPickupDirectory;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x0008CF05 File Offset: 0x0008B105
		internal static object ClassSyncObject
		{
			get
			{
				if (SmtpSectionInternal.classSyncObject == null)
				{
					Interlocked.CompareExchange(ref SmtpSectionInternal.classSyncObject, new object(), null);
				}
				return SmtpSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0008CF24 File Offset: 0x0008B124
		internal static SmtpSectionInternal GetSection()
		{
			object obj = SmtpSectionInternal.ClassSyncObject;
			SmtpSectionInternal smtpSectionInternal;
			lock (obj)
			{
				SmtpSection smtpSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.SmtpSectionPath) as SmtpSection;
				if (smtpSection == null)
				{
					smtpSectionInternal = null;
				}
				else
				{
					smtpSectionInternal = new SmtpSectionInternal(smtpSection);
				}
			}
			return smtpSectionInternal;
		}

		// Token: 0x04001C81 RID: 7297
		private SmtpDeliveryMethod deliveryMethod;

		// Token: 0x04001C82 RID: 7298
		private SmtpDeliveryFormat deliveryFormat;

		// Token: 0x04001C83 RID: 7299
		private string from;

		// Token: 0x04001C84 RID: 7300
		private SmtpNetworkElementInternal network;

		// Token: 0x04001C85 RID: 7301
		private SmtpSpecifiedPickupDirectoryElementInternal specifiedPickupDirectory;

		// Token: 0x04001C86 RID: 7302
		private static object classSyncObject;
	}
}
