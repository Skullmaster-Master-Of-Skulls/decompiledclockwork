using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeVarCharSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200016C RID: 364
	public sealed class TypeVarCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeVarCharSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001768 RID: 5992 RVA: 0x000A831C File Offset: 0x000A771C
		public TypeVarCharSchemaImporterExtension()
			: base("varchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
