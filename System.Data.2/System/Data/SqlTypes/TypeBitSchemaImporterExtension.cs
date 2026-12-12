using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeBitSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000179 RID: 377
	public sealed class TypeBitSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeBitSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001775 RID: 6005 RVA: 0x000A84BC File Offset: 0x000A78BC
		public TypeBitSchemaImporterExtension()
			: base("bit", "System.Data.SqlTypes.SqlBoolean")
		{
		}
	}
}
