using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.Security
{
	// Token: 0x02000346 RID: 838
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[Serializable]
	public class MembershipPasswordException : Exception
	{
		// Token: 0x060028B7 RID: 10423 RVA: 0x000B2A99 File Offset: 0x000B1A99
		public MembershipPasswordException(string message)
			: base(message)
		{
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000B2AA2 File Offset: 0x000B1AA2
		protected MembershipPasswordException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x000B2AAC File Offset: 0x000B1AAC
		public MembershipPasswordException()
		{
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x000B2AB4 File Offset: 0x000B1AB4
		public MembershipPasswordException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
