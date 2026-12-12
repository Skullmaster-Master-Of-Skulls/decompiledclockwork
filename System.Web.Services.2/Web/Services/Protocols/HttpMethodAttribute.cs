using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Applying this attribute to an XML Web service client using HTTP-GET or HTTP-POST, sets the types that serialize the parameters sent to an XML Web service method and read the response from the XML Web service method. This class cannot be inherited.</summary>
	// Token: 0x020000DA RID: 218
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class HttpMethodAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.HttpMethodAttribute" /> class.</summary>
		// Token: 0x06000778 RID: 1912 RVA: 0x00039082 File Offset: 0x00037282
		public HttpMethodAttribute()
		{
			this.returnFormatter = null;
			this.parameterFormatter = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.HttpMethodAttribute" />.</summary>
		/// <param name="returnFormatter">Initializes the <see cref="P:System.Web.Services.Protocols.HttpMethodAttribute.ReturnFormatter" /> property to a <see cref="T:System.Type" /> that deserializes the response from an XML Web service method. </param>
		/// <param name="parameterFormatter">Initializes the <see cref="P:System.Web.Services.Protocols.HttpMethodAttribute.ParameterFormatter" /> property to a <see cref="T:System.Type" /> that serializes parameters sent from an XML Web service client to an XML Web service method. </param>
		// Token: 0x06000779 RID: 1913 RVA: 0x00039098 File Offset: 0x00037298
		public HttpMethodAttribute(Type returnFormatter, Type parameterFormatter)
		{
			this.returnFormatter = returnFormatter;
			this.parameterFormatter = parameterFormatter;
		}

		/// <summary>Gets or sets a <see cref="T:System.Type" /> that deserializes the response from an XML Web service method.</summary>
		/// <returns>A <see cref="T:System.Type" /> that deserializes the response from an XML Web service method. There is no default.</returns>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000390AE File Offset: 0x000372AE
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x000390B6 File Offset: 0x000372B6
		public Type ReturnFormatter
		{
			get
			{
				return this.returnFormatter;
			}
			set
			{
				this.returnFormatter = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Type" /> that serializes parameters sent from an XML Web service client to the XML Web service method.</summary>
		/// <returns>A <see cref="T:System.Type" /> that serializes parameters sent from an XML Web service client to an XML Web service method. There is no default.</returns>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000390BF File Offset: 0x000372BF
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x000390C7 File Offset: 0x000372C7
		public Type ParameterFormatter
		{
			get
			{
				return this.parameterFormatter;
			}
			set
			{
				this.parameterFormatter = value;
			}
		}

		// Token: 0x040004F3 RID: 1267
		private Type returnFormatter;

		// Token: 0x040004F4 RID: 1268
		private Type parameterFormatter;
	}
}
