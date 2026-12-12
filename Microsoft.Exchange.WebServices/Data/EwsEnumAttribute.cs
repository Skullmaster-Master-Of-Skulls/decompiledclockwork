using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// EwsEnumAttribute decorates enum values with the name that should be used for the
	/// enumeration value in the schema.
	/// If this is used to decorate an enumeration, be sure to add that enum type to the dictionary in EwsUtilities.cs
	/// </summary>
	// Token: 0x02000003 RID: 3
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
	internal sealed class EwsEnumAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsEnumAttribute" /> class.
		/// </summary>
		/// <param name="schemaName">Thename used in the protocol for the enum.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000010D8
		internal EwsEnumAttribute(string schemaName)
		{
			this.schemaName = schemaName;
		}

		/// <summary>
		/// Gets the name of the name used for the enum in the protocol.
		/// </summary>
		/// <value>The name of the name used for the enum in the protocol.</value>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020E7 File Offset: 0x000010E7
		internal string SchemaName
		{
			get
			{
				return this.schemaName;
			}
		}

		/// <summary>
		/// The name for the enum value used in the server protocol
		/// </summary>
		// Token: 0x04000001 RID: 1
		private string schemaName;
	}
}
