using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C4 RID: 196
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class SoapServiceAttribute : Attribute
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x0001A621 File Offset: 0x00019621
		public SoapServiceAttribute(string targetNamespace)
		{
			this._targetNamespace = targetNamespace;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001A630 File Offset: 0x00019630
		public string TargetNamespace
		{
			get
			{
				return this._targetNamespace;
			}
		}

		// Token: 0x0400050E RID: 1294
		private string _targetNamespace;
	}
}
