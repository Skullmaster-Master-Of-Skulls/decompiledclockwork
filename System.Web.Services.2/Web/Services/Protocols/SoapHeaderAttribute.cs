using System;

namespace System.Web.Services.Protocols
{
	/// <summary>This attribute is applied to an XML Web service method or an XML Web service client to specify a SOAP header that the XML Web service method or XML Web service client can process. This class cannot be inherited.</summary>
	// Token: 0x02000109 RID: 265
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class SoapHeaderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapHeaderAttribute" /> class, setting the member of the XML Web service class representing the SOAP header contents.</summary>
		/// <param name="memberName">The member of the XML Web service class representing the SOAP header contents. The <see cref="P:System.Web.Services.Protocols.SoapHeaderAttribute.MemberName" /> property will be set to the value of this parameter. </param>
		// Token: 0x0600091D RID: 2333 RVA: 0x0004040D File Offset: 0x0003E60D
		public SoapHeaderAttribute(string memberName)
		{
			this.memberName = memberName;
		}

		/// <summary>Gets or sets the member of the XML Web service class representing the SOAP header contents.</summary>
		/// <returns>The member of the XML Web service class representing the SOAP header contents. There is no default.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0004042A File Offset: 0x0003E62A
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x00040440 File Offset: 0x0003E640
		public string MemberName
		{
			get
			{
				if (this.memberName != null)
				{
					return this.memberName;
				}
				return string.Empty;
			}
			set
			{
				this.memberName = value;
			}
		}

		/// <summary>Gets or sets whether the SOAP header is intended for the XML Web service or the XML Web service client or both.</summary>
		/// <returns>The intended recipient of the SOAP header. The default is <see cref="F:System.Web.Services.Protocols.SoapHeaderDirection.In" />, which means the intended recipient is just the XML Web service.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00040449 File Offset: 0x0003E649
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x00040451 File Offset: 0x0003E651
		public SoapHeaderDirection Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		/// <summary>This member is obsolete and has no functionality.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value.</returns>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0004045A File Offset: 0x0003E65A
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x00040462 File Offset: 0x0003E662
		[Obsolete("This property will be removed from a future version. The presence of a particular header in a SOAP message is no longer enforced", false)]
		public bool Required
		{
			get
			{
				return this.required;
			}
			set
			{
				this.required = value;
			}
		}

		// Token: 0x04000590 RID: 1424
		private string memberName;

		// Token: 0x04000591 RID: 1425
		private SoapHeaderDirection direction = SoapHeaderDirection.In;

		// Token: 0x04000592 RID: 1426
		private bool required = true;
	}
}
