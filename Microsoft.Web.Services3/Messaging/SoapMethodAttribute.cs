using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B8 RID: 184
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class SoapMethodAttribute : Attribute
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x000186D6 File Offset: 0x000176D6
		public SoapMethodAttribute(string soapAction)
		{
			if (soapAction == null)
			{
				throw new ArgumentNullException("soapAction");
			}
			this._action = soapAction;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x000186F3 File Offset: 0x000176F3
		public string SoapAction
		{
			get
			{
				return this._action;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x000186FB File Offset: 0x000176FB
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00018703 File Offset: 0x00017703
		public string ResponseAction
		{
			get
			{
				return this._responseAction;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ResponseAction");
				}
				this._responseAction = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0001871A File Offset: 0x0001771A
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00018722 File Offset: 0x00017722
		public string UniqueMethodName
		{
			get
			{
				return this._uniqueMethodName;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("UniqueMethodName");
				}
				this._uniqueMethodName = value;
			}
		}

		// Token: 0x040004F7 RID: 1271
		private string _action;

		// Token: 0x040004F8 RID: 1272
		private string _responseAction;

		// Token: 0x040004F9 RID: 1273
		private string _uniqueMethodName;
	}
}
