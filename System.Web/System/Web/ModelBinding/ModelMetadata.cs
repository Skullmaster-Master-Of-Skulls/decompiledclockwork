using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for metadata for a model. </summary>
	// Token: 0x02000659 RID: 1625
	public class ModelMetadata
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelMetadata" /> class.</summary>
		/// <param name="provider">The provider object.</param>
		/// <param name="containerType">The type of the container, or <see langword="null" /> to create metadata for the model type.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property, or <see langword="null" /> to create metadata for the model type.</param>
		// Token: 0x06004FC1 RID: 20417 RVA: 0x00114684 File Offset: 0x00112884
		public ModelMetadata(ModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			this.Provider = provider;
			this._containerType = containerType;
			this._isRequired = !TypeHelpers.TypeAllowsNullValue(modelType);
			this._modelAccessor = modelAccessor;
			this._modelType = modelType;
			this._propertyName = propertyName;
		}

		/// <summary>Gets a collection that contains additional metadata about the model.</summary>
		/// <returns>A collection that contains additional metadata about the model.</returns>
		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06004FC2 RID: 20418 RVA: 0x00114726 File Offset: 0x00112926
		public virtual Dictionary<string, object> AdditionalValues
		{
			get
			{
				return this._additionalValues;
			}
		}

		/// <summary>Gets the type of the container. </summary>
		/// <returns>The type of the container, or <see langword="null" /> if there is no container.</returns>
		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06004FC3 RID: 20419 RVA: 0x0011472E File Offset: 0x0011292E
		public Type ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		/// <summary>Gets or sets a value that determines whether empty strings that are submitted in forms should be converted to <see langword="null" />.</summary>
		/// <returns>
		///     <see langword="true" /> if empty strings should be converted to <see langword="null" />; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06004FC4 RID: 20420 RVA: 0x00114736 File Offset: 0x00112936
		// (set) Token: 0x06004FC5 RID: 20421 RVA: 0x0011473E File Offset: 0x0011293E
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				return this._convertEmptyStringToNull;
			}
			set
			{
				this._convertEmptyStringToNull = value;
			}
		}

		/// <summary>Gets or sets the name of the data type.</summary>
		/// <returns>The name of the data type.</returns>
		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06004FC6 RID: 20422 RVA: 0x00114747 File Offset: 0x00112947
		// (set) Token: 0x06004FC7 RID: 20423 RVA: 0x0011474F File Offset: 0x0011294F
		public virtual string DataTypeName { get; set; }

		/// <summary>Gets or sets text that describes the model.</summary>
		/// <returns>The description text.</returns>
		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06004FC8 RID: 20424 RVA: 0x00114758 File Offset: 0x00112958
		// (set) Token: 0x06004FC9 RID: 20425 RVA: 0x00114760 File Offset: 0x00112960
		public virtual string Description { get; set; }

		/// <summary>Gets or sets a format string that should be applied when the model is displayed in display mode (as opposed to in edit mode).</summary>
		/// <returns>The format string.</returns>
		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06004FCA RID: 20426 RVA: 0x00114769 File Offset: 0x00112969
		// (set) Token: 0x06004FCB RID: 20427 RVA: 0x00114771 File Offset: 0x00112971
		public virtual string DisplayFormatString { get; set; }

		/// <summary>Gets or sets the text to use in UI when the name of the model is displayed. </summary>
		/// <returns>The text to use as the name of the model.</returns>
		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06004FCC RID: 20428 RVA: 0x0011477A File Offset: 0x0011297A
		// (set) Token: 0x06004FCD RID: 20429 RVA: 0x00114782 File Offset: 0x00112982
		public virtual string DisplayName { get; set; }

		/// <summary>Gets or sets the format string to use in UI in edit mode.</summary>
		/// <returns>The format string.</returns>
		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06004FCE RID: 20430 RVA: 0x0011478B File Offset: 0x0011298B
		// (set) Token: 0x06004FCF RID: 20431 RVA: 0x00114793 File Offset: 0x00112993
		public virtual string EditFormatString { get; set; }

		/// <summary>Gets or sets a value that determines whether surrounding HTML should be hidden.</summary>
		/// <returns>
		///     <see langword="true" /> if surrounding HTML should be hidden; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06004FD0 RID: 20432 RVA: 0x0011479C File Offset: 0x0011299C
		// (set) Token: 0x06004FD1 RID: 20433 RVA: 0x001147A4 File Offset: 0x001129A4
		public virtual bool HideSurroundingHtml { get; set; }

		/// <summary>Gets a value that specifies whether the model is a complex type.</summary>
		/// <returns>
		///     <see langword="true" /> if the model is a complex type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06004FD2 RID: 20434 RVA: 0x001147AD File Offset: 0x001129AD
		public virtual bool IsComplexType
		{
			get
			{
				return !TypeDescriptor.GetConverter(this.ModelType).CanConvertFrom(typeof(string));
			}
		}

		/// <summary>Gets a value that specifies whether the model is a nullable value type.</summary>
		/// <returns>
		///     <see langword="true" /> if the model is a nullable value type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06004FD3 RID: 20435 RVA: 0x001147CC File Offset: 0x001129CC
		public bool IsNullableValueType
		{
			get
			{
				return TypeHelpers.IsNullableValueType(this.ModelType);
			}
		}

		/// <summary>Gets or sets a value that specifies whether the model can be updated.</summary>
		/// <returns>
		///     <see langword="true" /> if the model is read-only; otherwise, <see langword="false" /> The default is <see langword="false" />.</returns>
		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x06004FD4 RID: 20436 RVA: 0x001147D9 File Offset: 0x001129D9
		// (set) Token: 0x06004FD5 RID: 20437 RVA: 0x001147E1 File Offset: 0x001129E1
		public virtual bool IsReadOnly { get; set; }

		/// <summary>Gets or sets a value that specifies whether the property is required.</summary>
		/// <returns>
		///     <see langword="true" /> if the property is required; otherwise, <see langword="false" />. The default is <see langword="true" /> for non-nullable value types and <see langword="false" /> for all other types.</returns>
		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x06004FD6 RID: 20438 RVA: 0x001147EA File Offset: 0x001129EA
		// (set) Token: 0x06004FD7 RID: 20439 RVA: 0x001147F2 File Offset: 0x001129F2
		public virtual bool IsRequired
		{
			get
			{
				return this._isRequired;
			}
			set
			{
				this._isRequired = value;
			}
		}

		/// <summary>Gets or sets the model object.</summary>
		/// <returns>The model object.</returns>
		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06004FD8 RID: 20440 RVA: 0x001147FB File Offset: 0x001129FB
		// (set) Token: 0x06004FD9 RID: 20441 RVA: 0x00114823 File Offset: 0x00112A23
		public object Model
		{
			get
			{
				if (this._modelAccessor != null)
				{
					this._model = this._modelAccessor();
					this._modelAccessor = null;
				}
				return this._model;
			}
			set
			{
				this._model = value;
				this._modelAccessor = null;
				this._properties = null;
				this._realModelType = null;
			}
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06004FDA RID: 20442 RVA: 0x00114841 File Offset: 0x00112A41
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		/// <summary>Gets the string that should be displayed when the model is <see langword="null" />.</summary>
		/// <returns>The string to display when the model is <see langword="null" />.</returns>
		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06004FDB RID: 20443 RVA: 0x00114849 File Offset: 0x00112A49
		// (set) Token: 0x06004FDC RID: 20444 RVA: 0x00114851 File Offset: 0x00112A51
		public virtual string NullDisplayText { get; set; }

		/// <summary>Gets or sets an integer that indicates the order in which to display this property relative to other properties.</summary>
		/// <returns>The relative order in which to display this property.</returns>
		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06004FDD RID: 20445 RVA: 0x0011485A File Offset: 0x00112A5A
		// (set) Token: 0x06004FDE RID: 20446 RVA: 0x00114862 File Offset: 0x00112A62
		public virtual int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		/// <summary>Gets a collection of model metadata objects that describe the properties of the model.</summary>
		/// <returns>Metadata for all properties in the model.</returns>
		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x06004FDF RID: 20447 RVA: 0x0011486C File Offset: 0x00112A6C
		public virtual IEnumerable<ModelMetadata> Properties
		{
			get
			{
				if (this._properties == null)
				{
					this._properties = from m in this.Provider.GetMetadataForProperties(this.Model, this.RealModelType)
						orderby m.Order
						select m;
				}
				return this._properties;
			}
		}

		/// <summary>Gets the name of the property.</summary>
		/// <returns>The name of the property if the model is a property; otherwise, <see langword="null" />.</returns>
		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x06004FE0 RID: 20448 RVA: 0x001148C8 File Offset: 0x00112AC8
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		/// <summary>Gets or sets the provider object for this metadata.</summary>
		/// <returns>The provider object for this metadata.</returns>
		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06004FE1 RID: 20449 RVA: 0x001148D0 File Offset: 0x00112AD0
		// (set) Token: 0x06004FE2 RID: 20450 RVA: 0x001148D8 File Offset: 0x00112AD8
		protected ModelMetadataProvider Provider { get; set; }

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06004FE3 RID: 20451 RVA: 0x001148E4 File Offset: 0x00112AE4
		internal Type RealModelType
		{
			get
			{
				if (this._realModelType == null)
				{
					this._realModelType = this.ModelType;
					if (this.Model != null && !TypeHelpers.IsNullableValueType(this.ModelType))
					{
						this._realModelType = this.Model.GetType();
					}
				}
				return this._realModelType;
			}
		}

		/// <summary>Gets or sets a value that specifies whether request validation is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if request validation is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06004FE4 RID: 20452 RVA: 0x00114937 File Offset: 0x00112B37
		// (set) Token: 0x06004FE5 RID: 20453 RVA: 0x0011493F File Offset: 0x00112B3F
		public virtual bool RequestValidationEnabled
		{
			get
			{
				return this._requestValidationEnabled;
			}
			set
			{
				this._requestValidationEnabled = value;
			}
		}

		/// <summary>Gets or sets a short version of the display name.</summary>
		/// <returns>The text to display when a short version of the model name is required.</returns>
		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06004FE6 RID: 20454 RVA: 0x00114948 File Offset: 0x00112B48
		// (set) Token: 0x06004FE7 RID: 20455 RVA: 0x00114950 File Offset: 0x00112B50
		public virtual string ShortDisplayName { get; set; }

		/// <summary>Gets or sets a value that specifies whether the model should be displayed in the UI in display mode (as opposed to edit mode).</summary>
		/// <returns>
		///     <see langword="true" /> if the model should be displayed in display mode; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06004FE8 RID: 20456 RVA: 0x00114959 File Offset: 0x00112B59
		// (set) Token: 0x06004FE9 RID: 20457 RVA: 0x00114961 File Offset: 0x00112B61
		public virtual bool ShowForDisplay
		{
			get
			{
				return this._showForDisplay;
			}
			set
			{
				this._showForDisplay = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the property should be displayed in edit mode (as opposed to display mode).</summary>
		/// <returns>
		///     <see langword="true" /> if the property should be displayed in edit mode; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06004FEA RID: 20458 RVA: 0x0011496A File Offset: 0x00112B6A
		// (set) Token: 0x06004FEB RID: 20459 RVA: 0x00114972 File Offset: 0x00112B72
		public virtual bool ShowForEdit
		{
			get
			{
				return this._showForEdit;
			}
			set
			{
				this._showForEdit = value;
			}
		}

		/// <summary>Gets or sets text to display for the model when the model represents a complex object</summary>
		/// <returns>Text to display in UI for a complex object. The default value is determined by calling the <see cref="M:System.Web.ModelBinding.ModelMetadata.GetSimpleDisplayText" /> method.</returns>
		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06004FEC RID: 20460 RVA: 0x0011497B File Offset: 0x00112B7B
		// (set) Token: 0x06004FED RID: 20461 RVA: 0x00114997 File Offset: 0x00112B97
		public virtual string SimpleDisplayText
		{
			get
			{
				if (this._simpleDisplayText == null)
				{
					this._simpleDisplayText = this.GetSimpleDisplayText();
				}
				return this._simpleDisplayText;
			}
			set
			{
				this._simpleDisplayText = value;
			}
		}

		/// <summary>Gets or sets a value that indicates what template (data control) should be used in UI for the model.</summary>
		/// <returns>A value that indicates what template (data control) should be used in UI for the model.</returns>
		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06004FEE RID: 20462 RVA: 0x001149A0 File Offset: 0x00112BA0
		// (set) Token: 0x06004FEF RID: 20463 RVA: 0x001149A8 File Offset: 0x00112BA8
		public virtual string TemplateHint { get; set; }

		/// <summary>Gets or sets watermark text for a text box.</summary>
		/// <returns>The watermark text.</returns>
		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06004FF0 RID: 20464 RVA: 0x001149B1 File Offset: 0x00112BB1
		// (set) Token: 0x06004FF1 RID: 20465 RVA: 0x001149B9 File Offset: 0x00112BB9
		public virtual string Watermark { get; set; }

		/// <summary>Returns text to display as the name of the model in UI.</summary>
		/// <returns>Text to display as the name of the model in UI. The default is the value of the <see cref="P:System.Web.ModelBinding.ModelMetadata.DisplayName" /> property if that value is not <see langword="null" />. If the <see cref="P:System.Web.ModelBinding.ModelMetadata.DisplayName" /> property is <see langword="null" />, the default value is the value of the <see cref="P:System.Web.ModelBinding.ModelMetadata.PropertyName" /> property. If the <see cref="P:System.Web.ModelBinding.ModelMetadata.PropertyName" /> property is <see langword="null" />, the default value comes from the <see cref="P:System.Reflection.MemberInfo.Name" /> property of the <see cref="P:System.Web.ModelBinding.ModelMetadata.ModelType" /> property.</returns>
		// Token: 0x06004FF2 RID: 20466 RVA: 0x001149C2 File Offset: 0x00112BC2
		public string GetDisplayName()
		{
			string text;
			if ((text = this.DisplayName) == null)
			{
				text = this.PropertyName ?? this.ModelType.Name;
			}
			return text;
		}

		// Token: 0x06004FF3 RID: 20467 RVA: 0x001149E3 File Offset: 0x00112BE3
		private static ModelMetadata GetMetadataFromProvider(Func<object> modelAccessor, Type modelType, string propertyName, Type containerType, ModelMetadataProvider metadataProvider)
		{
			metadataProvider = metadataProvider ?? ModelMetadataProviders.Current;
			if (containerType != null && !string.IsNullOrEmpty(propertyName))
			{
				return metadataProvider.GetMetadataForProperty(modelAccessor, containerType, propertyName);
			}
			return metadataProvider.GetMetadataForType(modelAccessor, modelType);
		}

		/// <summary>Returns text to display for the model when the model represents a complex object.</summary>
		/// <returns>The property value is derived by examining the following sequence of related values until a return value is found.If the <see cref="P:System.Web.ModelBinding.ModelMetadata.SimpleDisplayText" /> property value is not <see langword="null" />, that value is returned.If the <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property is <see langword="null" />, the <see cref="P:System.Web.ModelBinding.ModelMetadata.NullDisplayText" /> property value is returned. If an attempt to convert the <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property to a string returns <see langword="null" />, an empty string is returned. If the string conversion of the <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property value is the same as the <see cref="P:System.Type.FullName" /> property of the <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property type, that value is returned. If there are no properties in the <see cref="P:System.Web.ModelBinding.ModelMetadata.Properties" /> collection, an empty string is returned.If none of the preceding tests have returned a value, the return value comes from the first property in the <see cref="P:System.Web.ModelBinding.ModelMetadata.Properties" /> collection. If the <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property of the first property is <see langword="null" />, the <see cref="P:System.Web.ModelBinding.ModelMetadata.NullDisplayText" /> property value is returned; otherwise the result of converting the first property's <see cref="P:System.Web.ModelBinding.ModelMetadata.Model" /> property to a string is returned.</returns>
		// Token: 0x06004FF4 RID: 20468 RVA: 0x00114A18 File Offset: 0x00112C18
		protected virtual string GetSimpleDisplayText()
		{
			if (this.Model == null)
			{
				return this.NullDisplayText;
			}
			string text = Convert.ToString(this.Model, CultureInfo.CurrentCulture);
			if (text == null)
			{
				return string.Empty;
			}
			if (!text.Equals(this.Model.GetType().FullName, StringComparison.Ordinal))
			{
				return text;
			}
			ModelMetadata modelMetadata = this.Properties.FirstOrDefault<ModelMetadata>();
			if (modelMetadata == null)
			{
				return string.Empty;
			}
			if (modelMetadata.Model == null)
			{
				return modelMetadata.NullDisplayText;
			}
			return Convert.ToString(modelMetadata.Model, CultureInfo.CurrentCulture);
		}

		/// <summary>Returns a collection of validators that apply to the model.</summary>
		/// <param name="context">The model binding execution context.</param>
		/// <returns>A collection of validators.</returns>
		// Token: 0x06004FF5 RID: 20469 RVA: 0x00114A9D File Offset: 0x00112C9D
		public virtual IEnumerable<ModelValidator> GetValidators(ModelBindingExecutionContext context)
		{
			return ModelValidatorProviders.Providers.GetValidators(this, context);
		}

		/// <summary>An integer value that is always set to 10000. </summary>
		// Token: 0x04002A8F RID: 10895
		public const int DefaultOrder = 10000;

		// Token: 0x04002A90 RID: 10896
		private Dictionary<string, object> _additionalValues = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002A91 RID: 10897
		private readonly Type _containerType;

		// Token: 0x04002A92 RID: 10898
		private bool _convertEmptyStringToNull = true;

		// Token: 0x04002A93 RID: 10899
		private bool _isRequired;

		// Token: 0x04002A94 RID: 10900
		private object _model;

		// Token: 0x04002A95 RID: 10901
		private Func<object> _modelAccessor;

		// Token: 0x04002A96 RID: 10902
		private readonly Type _modelType;

		// Token: 0x04002A97 RID: 10903
		private int _order = 10000;

		// Token: 0x04002A98 RID: 10904
		private IEnumerable<ModelMetadata> _properties;

		// Token: 0x04002A99 RID: 10905
		private readonly string _propertyName;

		// Token: 0x04002A9A RID: 10906
		private Type _realModelType;

		// Token: 0x04002A9B RID: 10907
		private bool _requestValidationEnabled = true;

		// Token: 0x04002A9C RID: 10908
		private bool _showForDisplay = true;

		// Token: 0x04002A9D RID: 10909
		private bool _showForEdit = true;

		// Token: 0x04002A9E RID: 10910
		private string _simpleDisplayText;
	}
}
