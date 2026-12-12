using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007AD RID: 1965
	[Serializable]
	internal class HostingEnvironmentException : Exception
	{
		// Token: 0x06005DA0 RID: 23968 RVA: 0x001448C2 File Offset: 0x00142AC2
		protected HostingEnvironmentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._details = info.GetString("_details");
		}

		// Token: 0x06005DA1 RID: 23969 RVA: 0x001448DD File Offset: 0x00142ADD
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("_details", this._details);
		}

		// Token: 0x06005DA2 RID: 23970 RVA: 0x001448F8 File Offset: 0x00142AF8
		internal HostingEnvironmentException(string message, string details)
			: base(message)
		{
			this._details = details;
		}

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x06005DA3 RID: 23971 RVA: 0x00144908 File Offset: 0x00142B08
		internal string Details
		{
			get
			{
				if (this._details == null)
				{
					return string.Empty;
				}
				return this._details;
			}
		}

		// Token: 0x0400312E RID: 12590
		private string _details;
	}
}
