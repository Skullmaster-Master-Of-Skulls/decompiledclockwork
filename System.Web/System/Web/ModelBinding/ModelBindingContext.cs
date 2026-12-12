using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides the context in which a model binder functions.</summary>
	// Token: 0x02000640 RID: 1600
	public class ModelBindingContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelBindingContext" /> class.</summary>
		// Token: 0x06004F2E RID: 20270 RVA: 0x00112EFD File Offset: 0x001110FD
		public ModelBindingContext()
			: this(null)
		{
			this.ValidateRequest = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelBindingContext" /> class by using an existing instance of the class.</summary>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06004F2F RID: 20271 RVA: 0x00112F0D File Offset: 0x0011110D
		public ModelBindingContext(ModelBindingContext bindingContext)
		{
			if (bindingContext != null)
			{
				this.ModelBinderProviders = bindingContext.ModelBinderProviders;
				this.ModelState = bindingContext.ModelState;
				this.ValueProvider = bindingContext.ValueProvider;
				this.ValidateRequest = bindingContext.ValidateRequest;
			}
		}

		/// <summary>Gets or sets the model.</summary>
		/// <returns>The model.</returns>
		/// <exception cref="T:System.InvalidOperationException">Model metadata must be set before accessing this property.</exception>
		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06004F30 RID: 20272 RVA: 0x00112F48 File Offset: 0x00111148
		// (set) Token: 0x06004F31 RID: 20273 RVA: 0x00112F5B File Offset: 0x0011115B
		public object Model
		{
			get
			{
				this.EnsureModelMetadata();
				return this.ModelMetadata.Model;
			}
			set
			{
				this.EnsureModelMetadata();
				this.ModelMetadata.Model = value;
			}
		}

		/// <summary>Gets or sets a collection of model-binder providers.</summary>
		/// <returns>The collection of model-binder providers. If the collection does not exist yet, a new collection of model-binder providers is created and returned.</returns>
		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06004F32 RID: 20274 RVA: 0x00112F6F File Offset: 0x0011116F
		// (set) Token: 0x06004F33 RID: 20275 RVA: 0x00112F8A File Offset: 0x0011118A
		public ModelBinderProviderCollection ModelBinderProviders
		{
			get
			{
				if (this._modelBinderProviders == null)
				{
					this._modelBinderProviders = global::System.Web.ModelBinding.ModelBinderProviders.Providers;
				}
				return this._modelBinderProviders;
			}
			set
			{
				this._modelBinderProviders = value;
			}
		}

		/// <summary>Gets or sets metadata for the model.</summary>
		/// <returns>Metadata for the model.</returns>
		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06004F34 RID: 20276 RVA: 0x00112F93 File Offset: 0x00111193
		// (set) Token: 0x06004F35 RID: 20277 RVA: 0x00112F9B File Offset: 0x0011119B
		public ModelMetadata ModelMetadata
		{
			get
			{
				return this._modelMetadata;
			}
			set
			{
				this._modelMetadata = value;
			}
		}

		/// <summary>Gets or sets the name of the model.</summary>
		/// <returns>The name of the model.</returns>
		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06004F36 RID: 20278 RVA: 0x00112FA4 File Offset: 0x001111A4
		// (set) Token: 0x06004F37 RID: 20279 RVA: 0x00112FBF File Offset: 0x001111BF
		public string ModelName
		{
			get
			{
				if (this._modelName == null)
				{
					this._modelName = string.Empty;
				}
				return this._modelName;
			}
			set
			{
				this._modelName = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether client input is validated.</summary>
		/// <returns>
		///     <see langword="true" /> if client input is validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06004F38 RID: 20280 RVA: 0x00112FC8 File Offset: 0x001111C8
		// (set) Token: 0x06004F39 RID: 20281 RVA: 0x00112FD0 File Offset: 0x001111D0
		public bool ValidateRequest { get; set; }

		/// <summary>Gets or sets the model state.</summary>
		/// <returns>The model state, or a new instance of <see cref="T:System.Web.ModelBinding.ModelStateDictionary" /> if the model state does not exist yet.</returns>
		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06004F3A RID: 20282 RVA: 0x00112FD9 File Offset: 0x001111D9
		// (set) Token: 0x06004F3B RID: 20283 RVA: 0x00112FF4 File Offset: 0x001111F4
		public ModelStateDictionary ModelState
		{
			get
			{
				if (this._modelState == null)
				{
					this._modelState = new ModelStateDictionary();
				}
				return this._modelState;
			}
			set
			{
				this._modelState = value;
			}
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		/// <exception cref="T:System.InvalidOperationException">Model metadata must be set before accessing this property.</exception>
		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06004F3C RID: 20284 RVA: 0x00112FFD File Offset: 0x001111FD
		public Type ModelType
		{
			get
			{
				this.EnsureModelMetadata();
				return this.ModelMetadata.ModelType;
			}
		}

		/// <summary>Gets metadata for properties of the model.</summary>
		/// <returns>Metadata for properties of the model.</returns>
		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06004F3D RID: 20285 RVA: 0x00113010 File Offset: 0x00111210
		public IDictionary<string, ModelMetadata> PropertyMetadata
		{
			get
			{
				if (this._propertyMetadata == null)
				{
					this._propertyMetadata = this.ModelMetadata.Properties.ToDictionary<ModelMetadata, string>((ModelMetadata m) => m.PropertyName, StringComparer.OrdinalIgnoreCase);
				}
				return this._propertyMetadata;
			}
		}

		/// <summary>Gets or sets the validation node.</summary>
		/// <returns>The validation node, or a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidationNode" /> class if the validation node does not exist yet.</returns>
		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06004F3E RID: 20286 RVA: 0x00113065 File Offset: 0x00111265
		// (set) Token: 0x06004F3F RID: 20287 RVA: 0x0011308C File Offset: 0x0011128C
		public ModelValidationNode ValidationNode
		{
			get
			{
				if (this._validationNode == null)
				{
					this._validationNode = new ModelValidationNode(this.ModelMetadata, this.ModelName);
				}
				return this._validationNode;
			}
			set
			{
				this._validationNode = value;
			}
		}

		/// <summary>Gets or sets the value provider.</summary>
		/// <returns>The value provider.</returns>
		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06004F40 RID: 20288 RVA: 0x00113095 File Offset: 0x00111295
		// (set) Token: 0x06004F41 RID: 20289 RVA: 0x0011309D File Offset: 0x0011129D
		public IValueProvider ValueProvider
		{
			get
			{
				return this._valueProvider;
			}
			set
			{
				this._valueProvider = value;
			}
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06004F42 RID: 20290 RVA: 0x001130A6 File Offset: 0x001112A6
		internal IUnvalidatedValueProvider UnvalidatedValueProvider
		{
			get
			{
				return (this.ValueProvider as IUnvalidatedValueProvider) ?? new ModelBindingContext.UnvalidatedValueProviderWrapper(this.ValueProvider);
			}
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x001130C2 File Offset: 0x001112C2
		private void EnsureModelMetadata()
		{
			if (this.ModelMetadata == null)
			{
				throw Error.ModelBindingContext_ModelMetadataMustBeSet();
			}
		}

		// Token: 0x04002A65 RID: 10853
		private ModelBinderProviderCollection _modelBinderProviders;

		// Token: 0x04002A66 RID: 10854
		private ModelMetadata _modelMetadata;

		// Token: 0x04002A67 RID: 10855
		private string _modelName;

		// Token: 0x04002A68 RID: 10856
		private ModelStateDictionary _modelState;

		// Token: 0x04002A69 RID: 10857
		private Dictionary<string, ModelMetadata> _propertyMetadata;

		// Token: 0x04002A6A RID: 10858
		private ModelValidationNode _validationNode;

		// Token: 0x04002A6B RID: 10859
		private IValueProvider _valueProvider;

		// Token: 0x02000A1B RID: 2587
		private sealed class UnvalidatedValueProviderWrapper : IValueProvider, IUnvalidatedValueProvider
		{
			// Token: 0x06006DF8 RID: 28152 RVA: 0x00188B5D File Offset: 0x00186D5D
			public UnvalidatedValueProviderWrapper(IValueProvider backingProvider)
			{
				this._backingProvider = backingProvider;
			}

			// Token: 0x06006DF9 RID: 28153 RVA: 0x00188B6C File Offset: 0x00186D6C
			public ValueProviderResult GetValue(string key, bool skipValidation)
			{
				return this.GetValue(key);
			}

			// Token: 0x06006DFA RID: 28154 RVA: 0x00188B75 File Offset: 0x00186D75
			public bool ContainsPrefix(string prefix)
			{
				return this._backingProvider.ContainsPrefix(prefix);
			}

			// Token: 0x06006DFB RID: 28155 RVA: 0x00188B83 File Offset: 0x00186D83
			public ValueProviderResult GetValue(string key)
			{
				return this._backingProvider.GetValue(key);
			}

			// Token: 0x04003A9C RID: 15004
			private readonly IValueProvider _backingProvider;
		}
	}
}
