using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeNTextSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200016F RID: 367
	public sealed class TypeNTextSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeNTextSchemaImporterExtension" /> class.</summary>
		// Token: 0x0600176B RID: 5995 RVA: 0x000A837C File Offset: 0x000A777C
		public TypeNTextSchemaImporterExtension()
			: base("ntext", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
