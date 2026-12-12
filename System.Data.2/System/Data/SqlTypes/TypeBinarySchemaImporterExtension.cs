using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeBinarySchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000171 RID: 369
	public sealed class TypeBinarySchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeBinarySchemaImporterExtension" /> class.</summary>
		// Token: 0x0600176D RID: 5997 RVA: 0x000A83BC File Offset: 0x000A77BC
		public TypeBinarySchemaImporterExtension()
			: base("binary", "System.Data.SqlTypes.SqlBinary", false)
		{
		}
	}
}
