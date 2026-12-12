using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeNumericSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000174 RID: 372
	public sealed class TypeNumericSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeNumericSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001770 RID: 6000 RVA: 0x000A841C File Offset: 0x000A781C
		public TypeNumericSchemaImporterExtension()
			: base("numeric", "System.Data.SqlTypes.SqlDecimal", false)
		{
		}
	}
}
