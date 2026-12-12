using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Implements the default model metadata provider.</summary>
	// Token: 0x02000644 RID: 1604
	public class DataAnnotationsModelMetadataProvider : AssociatedMetadataProvider
	{
		/// <summary>Creates metadata for a specified model.</summary>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of the container, or <see langword="null" /> if there is no container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property, or <see langword="null" /> if the model is not a property.</param>
		/// <returns>Metadata for a model.</returns>
		// Token: 0x06004F58 RID: 20312 RVA: 0x001134DC File Offset: 0x001116DC
		protected override ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			List<Attribute> list = new List<Attribute>(attributes);
			DisplayColumnAttribute displayColumnAttribute = list.OfType<DisplayColumnAttribute>().FirstOrDefault<DisplayColumnAttribute>();
			DataAnnotationsModelMetadata dataAnnotationsModelMetadata = new DataAnnotationsModelMetadata(this, containerType, modelAccessor, modelType, propertyName, displayColumnAttribute);
			IEnumerable<UIHintAttribute> enumerable = list.OfType<UIHintAttribute>();
			UIHintAttribute uihintAttribute;
			if ((uihintAttribute = enumerable.FirstOrDefault<UIHintAttribute>((UIHintAttribute a) => string.Equals(a.PresentationLayer, "MVC", StringComparison.OrdinalIgnoreCase))) == null)
			{
				uihintAttribute = enumerable.FirstOrDefault<UIHintAttribute>((UIHintAttribute a) => string.IsNullOrEmpty(a.PresentationLayer));
			}
			UIHintAttribute uihintAttribute2 = uihintAttribute;
			if (uihintAttribute2 != null)
			{
				dataAnnotationsModelMetadata.TemplateHint = uihintAttribute2.UIHint;
			}
			DataTypeAttribute dataTypeAttribute = list.OfType<DataTypeAttribute>().FirstOrDefault<DataTypeAttribute>();
			if (dataTypeAttribute != null)
			{
				dataAnnotationsModelMetadata.DataTypeName = dataTypeAttribute.ToDataTypeName(null);
			}
			EditableAttribute editableAttribute = attributes.OfType<EditableAttribute>().FirstOrDefault<EditableAttribute>();
			if (editableAttribute != null)
			{
				dataAnnotationsModelMetadata.IsReadOnly = !editableAttribute.AllowEdit;
			}
			else
			{
				ReadOnlyAttribute readOnlyAttribute = list.OfType<ReadOnlyAttribute>().FirstOrDefault<ReadOnlyAttribute>();
				if (readOnlyAttribute != null)
				{
					dataAnnotationsModelMetadata.IsReadOnly = readOnlyAttribute.IsReadOnly;
				}
			}
			DisplayFormatAttribute displayFormatAttribute = list.OfType<DisplayFormatAttribute>().FirstOrDefault<DisplayFormatAttribute>();
			if (displayFormatAttribute == null && dataTypeAttribute != null)
			{
				displayFormatAttribute = dataTypeAttribute.DisplayFormat;
			}
			if (displayFormatAttribute != null)
			{
				dataAnnotationsModelMetadata.NullDisplayText = displayFormatAttribute.NullDisplayText;
				dataAnnotationsModelMetadata.DisplayFormatString = displayFormatAttribute.DataFormatString;
				dataAnnotationsModelMetadata.ConvertEmptyStringToNull = displayFormatAttribute.ConvertEmptyStringToNull;
				if (displayFormatAttribute.ApplyFormatInEditMode)
				{
					dataAnnotationsModelMetadata.EditFormatString = displayFormatAttribute.DataFormatString;
				}
				if (!displayFormatAttribute.HtmlEncode && string.IsNullOrWhiteSpace(dataAnnotationsModelMetadata.DataTypeName))
				{
					dataAnnotationsModelMetadata.DataTypeName = DataTypeUtil.HtmlTypeName;
				}
			}
			ScaffoldColumnAttribute scaffoldColumnAttribute = list.OfType<ScaffoldColumnAttribute>().FirstOrDefault<ScaffoldColumnAttribute>();
			if (scaffoldColumnAttribute != null)
			{
				dataAnnotationsModelMetadata.ShowForDisplay = (dataAnnotationsModelMetadata.ShowForEdit = scaffoldColumnAttribute.Scaffold);
			}
			DisplayAttribute displayAttribute = attributes.OfType<DisplayAttribute>().FirstOrDefault<DisplayAttribute>();
			string text = null;
			if (displayAttribute != null)
			{
				DisplayAttributeAdapter displayAttributeAdapter = new DisplayAttributeAdapter(displayAttribute);
				dataAnnotationsModelMetadata.Description = displayAttributeAdapter.GetDescription();
				dataAnnotationsModelMetadata.ShortDisplayName = displayAttributeAdapter.GetShortName();
				dataAnnotationsModelMetadata.Watermark = displayAttributeAdapter.GetPrompt();
				dataAnnotationsModelMetadata.Order = displayAttributeAdapter.GetOrder() ?? 10000;
				text = displayAttributeAdapter.GetName();
			}
			if (text != null)
			{
				dataAnnotationsModelMetadata.DisplayName = text;
			}
			else
			{
				DisplayNameAttribute displayNameAttribute = list.OfType<DisplayNameAttribute>().FirstOrDefault<DisplayNameAttribute>();
				if (displayNameAttribute != null)
				{
					dataAnnotationsModelMetadata.DisplayName = displayNameAttribute.DisplayName;
				}
			}
			RequiredAttribute requiredAttribute = list.OfType<RequiredAttribute>().FirstOrDefault<RequiredAttribute>();
			if (requiredAttribute != null)
			{
				dataAnnotationsModelMetadata.IsRequired = true;
			}
			return dataAnnotationsModelMetadata;
		}
	}
}
