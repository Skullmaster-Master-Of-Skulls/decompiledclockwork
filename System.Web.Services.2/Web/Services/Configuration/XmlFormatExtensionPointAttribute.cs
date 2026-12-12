using System;

namespace System.Web.Services.Configuration
{
	/// <summary>Specifies the XML namespace and XML namespace prefix to use for a service description format extension within a service description. This class cannot be inherited.</summary>
	// Token: 0x02000027 RID: 39
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class XmlFormatExtensionPointAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionPointAttribute" /> class.</summary>
		/// <param name="memberName">The member of the class that implements the service description format extension that can have a service description format extension associated with it.</param>
		// Token: 0x06000113 RID: 275 RVA: 0x00004E72 File Offset: 0x00003072
		public XmlFormatExtensionPointAttribute(string memberName)
		{
			this.name = memberName;
		}

		/// <summary>Specifies that the member of the class that implements the service description format extension can have a service description format extension associated with it.</summary>
		/// <returns>The member of the class that implements the service description format extension that can have a service description format extension associated with it.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00004E88 File Offset: 0x00003088
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00004E9E File Offset: 0x0000309E
		public string MemberName
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the member of the class that implements the service description format extension specified in the <see cref="P:System.Web.Services.Configuration.XmlFormatExtensionPointAttribute.MemberName" /> property can accept raw XML elements.</summary>
		/// <returns>
		///     <see langword="true" /> if the member of the class that implements the service description format extension specified in the <see cref="P:System.Web.Services.Configuration.XmlFormatExtensionPointAttribute.MemberName" /> property can accept raw XML elements; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00004EA7 File Offset: 0x000030A7
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00004EAF File Offset: 0x000030AF
		public bool AllowElements
		{
			get
			{
				return this.allowElements;
			}
			set
			{
				this.allowElements = value;
			}
		}

		// Token: 0x0400023C RID: 572
		private string name;

		// Token: 0x0400023D RID: 573
		private bool allowElements = true;
	}
}
