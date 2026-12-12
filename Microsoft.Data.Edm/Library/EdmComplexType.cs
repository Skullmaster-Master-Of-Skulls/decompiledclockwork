using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a definition of an EDM complex type.
	/// </summary>
	// Token: 0x020001CB RID: 459
	public class EdmComplexType : EdmStructuredType, IEdmComplexType, IEdmStructuredType, IEdmSchemaType, IEdmType, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmComplexType" /> class.
		/// </summary>
		/// <param name="namespaceName">The namespace this type belongs to.</param>
		/// <param name="name">The name of this type within its namespace.</param>
		// Token: 0x06000AD8 RID: 2776 RVA: 0x00020030 File Offset: 0x0001E230
		public EdmComplexType(string namespaceName, string name)
			: this(namespaceName, name, null, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmComplexType" /> class.
		/// Note: Complex type inheritance is not supported in EDM version 3.0 and above.
		/// </summary>
		/// <param name="namespaceName">The namespace this type belongs to.</param>
		/// <param name="name">The name of this type within its namespace.</param>
		/// <param name="baseType">The base type of this complex type.</param>
		/// <param name="isAbstract">Denotes whether this complex type is abstract.</param>
		// Token: 0x06000AD9 RID: 2777 RVA: 0x0002003C File Offset: 0x0001E23C
		public EdmComplexType(string namespaceName, string name, IEdmComplexType baseType, bool isAbstract)
			: base(isAbstract, false, baseType)
		{
			EdmUtil.CheckArgumentNull<string>(namespaceName, "namespaceName");
			EdmUtil.CheckArgumentNull<string>(name, "name");
			this.namespaceName = namespaceName;
			this.name = name;
		}

		/// <summary>
		/// Gets the schema element kind of this element.
		/// </summary>
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0002006E File Offset: 0x0001E26E
		public EdmSchemaElementKind SchemaElementKind
		{
			get
			{
				return EdmSchemaElementKind.TypeDefinition;
			}
		}

		/// <summary>
		/// Gets the namespace of this element.
		/// </summary>
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00020071 File Offset: 0x0001E271
		public string Namespace
		{
			get
			{
				return this.namespaceName;
			}
		}

		/// <summary>
		/// Gets the name of this element.
		/// </summary>
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00020079 File Offset: 0x0001E279
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the kind of this type.
		/// </summary>
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00020081 File Offset: 0x0001E281
		public override EdmTypeKind TypeKind
		{
			get
			{
				return EdmTypeKind.Complex;
			}
		}

		/// <summary>
		/// Gets the kind of this term.
		/// </summary>
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00020084 File Offset: 0x0001E284
		public EdmTermKind TermKind
		{
			get
			{
				return EdmTermKind.Type;
			}
		}

		// Token: 0x0400051E RID: 1310
		private readonly string namespaceName;

		// Token: 0x0400051F RID: 1311
		private readonly string name;
	}
}
