using System;

namespace System.Data.Design
{
	/// <summary>Generates internal mappings to .NET Framework types for XML schema element declarations. Expands upon <see cref="T:System.Data.Design.TypedDataSetSchemaImporterExtension" /> to provide additional functionality for typed datasets created for .NET Framework version 3.5.</summary>
	// Token: 0x02000274 RID: 628
	public class TypedDataSetSchemaImporterExtensionFx35 : TypedDataSetSchemaImporterExtension
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Design.TypedDataSetSchemaImporterExtensionFx35" /> class.</summary>
		// Token: 0x06001804 RID: 6148 RVA: 0x0008909C File Offset: 0x0008729C
		public TypedDataSetSchemaImporterExtensionFx35()
			: base(TypedDataSetGenerator.GenerateOption.LinqOverTypedDatasets)
		{
		}
	}
}
