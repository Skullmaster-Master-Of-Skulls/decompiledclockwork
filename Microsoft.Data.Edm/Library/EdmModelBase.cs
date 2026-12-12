using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Internal;
using Microsoft.Data.Edm.Library.Annotations;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents an EDM model.
	/// </summary>
	// Token: 0x02000174 RID: 372
	public abstract class EdmModelBase : EdmElement, IEdmModel, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmModelBase" /> class.
		/// </summary>
		/// <param name="referencedModels">Models to which this model refers.</param>
		/// <param name="annotationsManager">Annotations manager for the model to use.</param>
		// Token: 0x06000815 RID: 2069 RVA: 0x00015E2C File Offset: 0x0001402C
		protected EdmModelBase(IEnumerable<IEdmModel> referencedModels, EdmDirectValueAnnotationsManager annotationsManager)
		{
			EdmUtil.CheckArgumentNull<IEnumerable<IEdmModel>>(referencedModels, "referencedModels");
			EdmUtil.CheckArgumentNull<EdmDirectValueAnnotationsManager>(annotationsManager, "annotationsManager");
			this.referencedModels = new List<IEdmModel>(referencedModels);
			this.referencedModels.Add(EdmCoreModel.Instance);
			this.annotationsManager = annotationsManager;
		}

		/// <summary>
		/// Gets the collection of schema elements that are contained in this model.
		/// </summary>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000816 RID: 2070
		public abstract IEnumerable<IEdmSchemaElement> SchemaElements { get; }

		/// <summary>
		/// Gets the collection of vocabulary annotations that are contained in this model.
		/// </summary>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00015EA6 File Offset: 0x000140A6
		public virtual IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations
		{
			get
			{
				return Enumerable.Empty<IEdmVocabularyAnnotation>();
			}
		}

		/// <summary>
		/// Gets the collection of models referred to by this model.
		/// </summary>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00015EAD File Offset: 0x000140AD
		public IEnumerable<IEdmModel> ReferencedModels
		{
			get
			{
				return this.referencedModels;
			}
		}

		/// <summary>
		/// Gets the model's annotations manager.
		/// </summary>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00015EB5 File Offset: 0x000140B5
		public IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager
		{
			get
			{
				return this.annotationsManager;
			}
		}

		/// <summary>
		/// Searches for an entity container with the given name in this model and returns null if no such entity container exists.
		/// </summary>
		/// <param name="name">The name of the entity container being found.</param>
		/// <returns>The requested entity container, or null if no such entity container exists.</returns>
		// Token: 0x0600081A RID: 2074 RVA: 0x00015EC0 File Offset: 0x000140C0
		public IEdmEntityContainer FindDeclaredEntityContainer(string name)
		{
			IEdmEntityContainer edmEntityContainer;
			if (!this.containersDictionary.TryGetValue(name, out edmEntityContainer))
			{
				return null;
			}
			return edmEntityContainer;
		}

		/// <summary>
		/// Searches for a type with the given name in this model and returns null if no such type exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the type being found.</param>
		/// <returns>The requested type, or null if no such type exists.</returns>
		// Token: 0x0600081B RID: 2075 RVA: 0x00015EE0 File Offset: 0x000140E0
		public IEdmSchemaType FindDeclaredType(string qualifiedName)
		{
			IEdmSchemaType edmSchemaType;
			this.schemaTypeDictionary.TryGetValue(qualifiedName, out edmSchemaType);
			return edmSchemaType;
		}

		/// <summary>
		/// Searches for a value term with the given name in this model and returns null if no such value term exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the value term being found.</param>
		/// <returns>The requested value term, or null if no such value term exists.</returns>
		// Token: 0x0600081C RID: 2076 RVA: 0x00015F00 File Offset: 0x00014100
		public IEdmValueTerm FindDeclaredValueTerm(string qualifiedName)
		{
			IEdmValueTerm edmValueTerm;
			this.valueTermDictionary.TryGetValue(qualifiedName, out edmValueTerm);
			return edmValueTerm;
		}

		/// <summary>
		/// Searches for a function with the given name in this model and returns null if no such function exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the function being found.</param>
		/// <returns>A group of functions sharing the specified qualified name, or an empty enumerable if no such function exists.</returns>
		// Token: 0x0600081D RID: 2077 RVA: 0x00015F20 File Offset: 0x00014120
		public IEnumerable<IEdmFunction> FindDeclaredFunctions(string qualifiedName)
		{
			object obj;
			if (!this.functionDictionary.TryGetValue(qualifiedName, out obj))
			{
				return Enumerable.Empty<IEdmFunction>();
			}
			List<IEdmFunction> list = obj as List<IEdmFunction>;
			if (list != null)
			{
				return list;
			}
			return new IEdmFunction[] { (IEdmFunction)obj };
		}

		/// <summary>
		/// Searches for vocabulary annotations specified by this model or a referenced model for a given element.
		/// </summary>
		/// <param name="element">The annotated element.</param>
		/// <returns>The vocabulary annotations for the element.</returns>
		// Token: 0x0600081E RID: 2078 RVA: 0x00015F60 File Offset: 0x00014160
		public virtual IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
		{
			return Enumerable.Empty<IEdmVocabularyAnnotation>();
		}

		/// <summary>
		/// Finds a list of types that derive directly from the supplied type.
		/// </summary>
		/// <param name="baseType">The base type that derived types are being searched for.</param>
		/// <returns>A list of types that derive directly from the base type.</returns>
		// Token: 0x0600081F RID: 2079
		public abstract IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType);

		/// <summary>
		/// Adds a schema element to this model.
		/// </summary>
		/// <param name="element">The element to register.</param>
		// Token: 0x06000820 RID: 2080 RVA: 0x00015F67 File Offset: 0x00014167
		protected void RegisterElement(IEdmSchemaElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmSchemaElement>(element, "element");
			RegistrationHelper.RegisterSchemaElement(element, this.schemaTypeDictionary, this.valueTermDictionary, this.functionDictionary, this.containersDictionary);
		}

		/// <summary>
		/// Adds a model reference to this model.
		/// </summary>
		/// <param name="model">The model to reference.</param>
		// Token: 0x06000821 RID: 2081 RVA: 0x00015F93 File Offset: 0x00014193
		protected void AddReferencedModel(IEdmModel model)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			this.referencedModels.Add(model);
		}

		// Token: 0x0400040B RID: 1035
		private readonly EdmDirectValueAnnotationsManager annotationsManager;

		// Token: 0x0400040C RID: 1036
		private readonly Dictionary<string, IEdmEntityContainer> containersDictionary = new Dictionary<string, IEdmEntityContainer>();

		// Token: 0x0400040D RID: 1037
		private readonly Dictionary<string, IEdmSchemaType> schemaTypeDictionary = new Dictionary<string, IEdmSchemaType>();

		// Token: 0x0400040E RID: 1038
		private readonly Dictionary<string, IEdmValueTerm> valueTermDictionary = new Dictionary<string, IEdmValueTerm>();

		// Token: 0x0400040F RID: 1039
		private readonly Dictionary<string, object> functionDictionary = new Dictionary<string, object>();

		// Token: 0x04000410 RID: 1040
		private readonly List<IEdmModel> referencedModels;
	}
}
