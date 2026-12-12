using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// RequiredServerVersionAttribute decorates classes, methods, properties, enum values with the first Exchange version 
	/// in which they appeared.
	/// </summary>
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
	internal sealed class RequiredServerVersionAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RequiredServerVersionAttribute" /> class.
		/// </summary>
		/// <param name="version">The Exchange version.</param>
		// Token: 0x06000004 RID: 4 RVA: 0x000020EF File Offset: 0x000010EF
		internal RequiredServerVersionAttribute(ExchangeVersion version)
		{
			this.version = version;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <value>The name of the XML element.</value>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020FE File Offset: 0x000010FE
		internal ExchangeVersion Version
		{
			get
			{
				return this.version;
			}
		}

		/// <summary>
		/// Exchange version.
		/// </summary>
		// Token: 0x04000002 RID: 2
		private ExchangeVersion version;
	}
}
