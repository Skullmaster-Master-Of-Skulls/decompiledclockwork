using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeVarImageSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000172 RID: 370
	public sealed class TypeVarImageSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeVarImageSchemaImporterExtension" /> class.</summary>
		// Token: 0x0600176E RID: 5998 RVA: 0x000A83DC File Offset: 0x000A77DC
		public TypeVarImageSchemaImporterExtension()
			: base("image", "System.Data.SqlTypes.SqlBinary", false)
		{
		}
	}
}
