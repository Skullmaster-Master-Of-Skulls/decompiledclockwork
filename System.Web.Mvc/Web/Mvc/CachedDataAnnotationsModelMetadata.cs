using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Provides a container to cache <see cref="T:System.Web.Mvc.DataAnnotationsModelMetadata" />.</summary>
	// Token: 0x02000071 RID: 113
	public class CachedDataAnnotationsModelMetadata : CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.CachedDataAnnotationsModelMetadata" /> class using the prototype and model accessor.</summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x0600039B RID: 923 RVA: 0x0000AAC1 File Offset: 0x00008CC1
		public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
			: base(prototype, modelAccessor)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.CachedDataAnnotationsModelMetadata" /> class using the provider, container type, model type, property name and attributes.</summary>
		/// <param name="provider">The provider.</param>
		/// <param name="containerType">The container type.</param>
		/// <param name="modelType">The model type.</param>
		/// <param name="propertyName">The property name.</param>
		/// <param name="attributes">The attributes.</param>
		// Token: 0x0600039C RID: 924 RVA: 0x0000AACB File Offset: 0x00008CCB
		public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, IEnumerable<Attribute> attributes)
			: base(provider, containerType, modelType, propertyName, new CachedDataAnnotationsMetadataAttributes(attributes.ToArray<Attribute>()))
		{
		}

		/// <summary>Gets a value that indicates whether empty strings that are posted back in forms should be converted to Nothing.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that indicates whether empty strings that are posted back in forms should be converted to Nothing. </returns>
		// Token: 0x0600039D RID: 925 RVA: 0x0000AAE4 File Offset: 0x00008CE4
		protected override bool ComputeConvertEmptyStringToNull()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeConvertEmptyStringToNull();
			}
			return base.PrototypeCache.DisplayFormat.ConvertEmptyStringToNull;
		}

		/// <summary>Gets  meta information about the data type.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>Meta information about the data type.</returns>
		// Token: 0x0600039E RID: 926 RVA: 0x0000AB0C File Offset: 0x00008D0C
		protected override string ComputeDataTypeName()
		{
			if (base.PrototypeCache.DataType != null)
			{
				return base.PrototypeCache.DataType.ToDataTypeName(null);
			}
			if (base.PrototypeCache.DisplayFormat != null && !base.PrototypeCache.DisplayFormat.HtmlEncode)
			{
				return DataTypeUtil.HtmlTypeName;
			}
			return base.ComputeDataTypeName();
		}

		/// <summary>Gets the description of the model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The description of the model.</returns>
		// Token: 0x0600039F RID: 927 RVA: 0x0000AB63 File Offset: 0x00008D63
		protected override string ComputeDescription()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeDescription();
			}
			return base.PrototypeCache.Display.GetDescription();
		}

		/// <summary>Gets  the display format string for the model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The display format string for the model.</returns>
		// Token: 0x060003A0 RID: 928 RVA: 0x0000AB89 File Offset: 0x00008D89
		protected override string ComputeDisplayFormatString()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeDisplayFormatString();
			}
			return base.PrototypeCache.DisplayFormat.DataFormatString;
		}

		/// <summary>Gets  the display name of the model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The display name of the model.</returns>
		// Token: 0x060003A1 RID: 929 RVA: 0x0000ABB0 File Offset: 0x00008DB0
		protected override string ComputeDisplayName()
		{
			string text = null;
			if (base.PrototypeCache.Display != null)
			{
				text = base.PrototypeCache.Display.GetName();
			}
			if (text == null && base.PrototypeCache.DisplayName != null)
			{
				text = base.PrototypeCache.DisplayName.DisplayName;
			}
			return text ?? base.ComputeDisplayName();
		}

		/// <summary>Gets the edit format string of the model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The edit format string of the model.</returns>
		// Token: 0x060003A2 RID: 930 RVA: 0x0000AC09 File Offset: 0x00008E09
		protected override string ComputeEditFormatString()
		{
			if (base.PrototypeCache.DisplayFormat != null && base.PrototypeCache.DisplayFormat.ApplyFormatInEditMode)
			{
				this._isEditFormatStringFromCache = true;
				return base.PrototypeCache.DisplayFormat.DataFormatString;
			}
			return base.ComputeEditFormatString();
		}

		/// <summary>Gets a value that indicates whether the model uses a non-default edit format.</summary>
		/// <returns>A value that indicates whether non-default edit format is used.</returns>
		// Token: 0x060003A3 RID: 931 RVA: 0x0000AC48 File Offset: 0x00008E48
		protected override bool ComputeHasNonDefaultEditFormat()
		{
			if (!string.IsNullOrEmpty(this.EditFormatString) && this._isEditFormatStringFromCache)
			{
				if (base.PrototypeCache.DataType == null)
				{
					return true;
				}
				if (base.PrototypeCache.DataType.DisplayFormat != base.PrototypeCache.DisplayFormat)
				{
					return true;
				}
				if (base.PrototypeCache.DataType.GetType() != typeof(DataTypeAttribute))
				{
					return true;
				}
			}
			return base.ComputeHasNonDefaultEditFormat();
		}

		/// <summary>Gets a value that indicates whether the model object should be rendered using associated HTML elements.Gets a value that indicates whether the model object should be rendered using associated HTML elements.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that indicates whether the model object should be rendered using associated HTML elements.</returns>
		// Token: 0x060003A4 RID: 932 RVA: 0x0000ACC1 File Offset: 0x00008EC1
		protected override bool ComputeHideSurroundingHtml()
		{
			if (base.PrototypeCache.HiddenInput == null)
			{
				return base.ComputeHideSurroundingHtml();
			}
			return !base.PrototypeCache.HiddenInput.DisplayValue;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000ACEA File Offset: 0x00008EEA
		protected override bool ComputeHtmlEncode()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeHtmlEncode();
			}
			return base.PrototypeCache.DisplayFormat.HtmlEncode;
		}

		/// <summary>Gets a value that indicates whether the model is read-only.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that indicates whether the model is read-only.</returns>
		// Token: 0x060003A6 RID: 934 RVA: 0x0000AD10 File Offset: 0x00008F10
		protected override bool ComputeIsReadOnly()
		{
			if (base.PrototypeCache.Editable != null)
			{
				return !base.PrototypeCache.Editable.AllowEdit;
			}
			if (base.PrototypeCache.ReadOnly != null)
			{
				return base.PrototypeCache.ReadOnly.IsReadOnly;
			}
			return base.ComputeIsReadOnly();
		}

		/// <summary>Gets a value that indicates whether the model is required.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that indicates whether the model is required.</returns>
		// Token: 0x060003A7 RID: 935 RVA: 0x0000AD62 File Offset: 0x00008F62
		protected override bool ComputeIsRequired()
		{
			return base.PrototypeCache.Required != null || base.ComputeIsRequired();
		}

		/// <summary>Gets the string to display for null values.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The string to display for null values.</returns>
		// Token: 0x060003A8 RID: 936 RVA: 0x0000AD79 File Offset: 0x00008F79
		protected override string ComputeNullDisplayText()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeNullDisplayText();
			}
			return base.PrototypeCache.DisplayFormat.NullDisplayText;
		}

		/// <summary>Gets a value that represents order of the current metadata.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that represents order of the current metadata.</returns>
		// Token: 0x060003A9 RID: 937 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		protected override int ComputeOrder()
		{
			int? num = null;
			if (base.PrototypeCache.Display != null)
			{
				num = base.PrototypeCache.Display.GetOrder();
			}
			int? num2 = num;
			if (num2 == null)
			{
				return base.ComputeOrder();
			}
			return num2.GetValueOrDefault();
		}

		/// <summary>Gets a short display name.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A short display name.</returns>
		// Token: 0x060003AA RID: 938 RVA: 0x0000ADEC File Offset: 0x00008FEC
		protected override string ComputeShortDisplayName()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeShortDisplayName();
			}
			return base.PrototypeCache.Display.GetShortName();
		}

		/// <summary>Gets a value that indicates whether the property should be displayed in read-only views such as list and detail views.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that indicates whether the property should be displayed in read-only views such as list and detail views.</returns>
		// Token: 0x060003AB RID: 939 RVA: 0x0000AE12 File Offset: 0x00009012
		protected override bool ComputeShowForDisplay()
		{
			if (base.PrototypeCache.ScaffoldColumn == null)
			{
				return base.ComputeShowForDisplay();
			}
			return base.PrototypeCache.ScaffoldColumn.Scaffold;
		}

		/// <summary>Gets or sets a value that indicates whether the model should be displayed in editable views.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.</returns>
		// Token: 0x060003AC RID: 940 RVA: 0x0000AE38 File Offset: 0x00009038
		protected override bool ComputeShowForEdit()
		{
			if (base.PrototypeCache.ScaffoldColumn == null)
			{
				return base.ComputeShowForEdit();
			}
			return base.PrototypeCache.ScaffoldColumn.Scaffold;
		}

		/// <summary>Gets the simple display string for the model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>The simple display string for the model.</returns>
		// Token: 0x060003AD RID: 941 RVA: 0x0000AE60 File Offset: 0x00009060
		protected override string ComputeSimpleDisplayText()
		{
			if (base.Model != null && base.PrototypeCache.DisplayColumn != null && !string.IsNullOrEmpty(base.PrototypeCache.DisplayColumn.DisplayColumn))
			{
				PropertyInfo property = base.ModelType.GetProperty(base.PrototypeCache.DisplayColumn.DisplayColumn, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				CachedDataAnnotationsModelMetadata.ValidateDisplayColumnAttribute(base.PrototypeCache.DisplayColumn, property, base.ModelType);
				object value = property.GetValue(base.Model, new object[0]);
				if (value != null)
				{
					return value.ToString();
				}
			}
			return base.ComputeSimpleDisplayText();
		}

		/// <summary>Gets a hint that suggests what template to use for this model.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A hint that suggests what template to use for this model.</returns>
		// Token: 0x060003AE RID: 942 RVA: 0x0000AEF1 File Offset: 0x000090F1
		protected override string ComputeTemplateHint()
		{
			if (base.PrototypeCache.UIHint != null)
			{
				return base.PrototypeCache.UIHint.UIHint;
			}
			if (base.PrototypeCache.HiddenInput != null)
			{
				return "HiddenInput";
			}
			return base.ComputeTemplateHint();
		}

		/// <summary>Gets a value that can be used as a watermark.If the value is cached, the cashed value is returned; otherwise the value is retrieved from the model metadata and stored in the cache.</summary>
		/// <returns>A value that can be used as a watermark.</returns>
		// Token: 0x060003AF RID: 943 RVA: 0x0000AF2A File Offset: 0x0000912A
		protected override string ComputeWatermark()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeWatermark();
			}
			return base.PrototypeCache.Display.GetPrompt();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000AF50 File Offset: 0x00009150
		private static void ValidateDisplayColumnAttribute(DisplayColumnAttribute displayColumnAttribute, PropertyInfo displayColumnProperty, Type modelType)
		{
			if (displayColumnProperty == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.DataAnnotationsModelMetadataProvider_UnknownProperty, new object[] { modelType.FullName, displayColumnAttribute.DisplayColumn }));
			}
			if (displayColumnProperty.GetGetMethod() == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.DataAnnotationsModelMetadataProvider_UnreadableProperty, new object[] { modelType.FullName, displayColumnAttribute.DisplayColumn }));
			}
		}

		// Token: 0x04000103 RID: 259
		private bool _isEditFormatStringFromCache;
	}
}
