using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents an EDM value term.
	/// </summary>
	// Token: 0x020001A6 RID: 422
	public class EdmValueTerm : EdmNamedElement, IEdmValueTerm, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.Edm.Library.EdmValueTerm" /> class.
		/// The new value term will be of the nullable primitive <paramref name="type" />.
		/// </summary>
		/// <param name="namespaceName">Namespace of the term.</param>
		/// <param name="name">Name of the term.</param>
		/// <param name="type">Type of the term.</param>
		// Token: 0x06000923 RID: 2339 RVA: 0x000188B5 File Offset: 0x00016AB5
		public EdmValueTerm(string namespaceName, string name, EdmPrimitiveTypeKind type)
			: this(namespaceName, name, EdmCoreModel.Instance.GetPrimitive(type, true))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmValueTerm" /> class.
		/// </summary>
		/// <param name="namespaceName">Namespace of the term.</param>
		/// <param name="name">Name of the term.</param>
		/// <param name="type">Type of the term.</param>
		// Token: 0x06000924 RID: 2340 RVA: 0x000188CB File Offset: 0x00016ACB
		public EdmValueTerm(string namespaceName, string name, IEdmTypeReference type)
			: base(name)
		{
			EdmUtil.CheckArgumentNull<string>(namespaceName, "namespaceName");
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			this.namespaceName = namespaceName;
			this.type = type;
		}

		/// <summary>
		/// Gets the namespace of this term.
		/// </summary>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x000188FA File Offset: 0x00016AFA
		public string Namespace
		{
			get
			{
				return this.namespaceName;
			}
		}

		/// <summary>
		/// Gets the kind of this term.
		/// </summary>
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00018902 File Offset: 0x00016B02
		public EdmTermKind TermKind
		{
			get
			{
				return EdmTermKind.Value;
			}
		}

		/// <summary>
		/// Gets the type of this term.
		/// </summary>
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00018905 File Offset: 0x00016B05
		public IEdmTypeReference Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Gets the schema element kind of this term.
		/// </summary>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001890D File Offset: 0x00016B0D
		public EdmSchemaElementKind SchemaElementKind
		{
			get
			{
				return EdmSchemaElementKind.ValueTerm;
			}
		}

		// Token: 0x04000474 RID: 1140
		private readonly string namespaceName;

		// Token: 0x04000475 RID: 1141
		private readonly IEdmTypeReference type;
	}
}
