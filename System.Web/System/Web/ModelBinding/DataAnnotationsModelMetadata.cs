using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for common metadata, for the <see cref="T:System.Web.ModelBinding.DataAnnotationsModelMetadataProvider" /> class, and for the <see cref="T:System.Web.ModelBinding.DataAnnotationsModelValidator" /> class for a data model.</summary>
	// Token: 0x02000643 RID: 1603
	public class DataAnnotationsModelMetadata : ModelMetadata
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.DataAnnotationsModelMetadata" /> class.</summary>
		/// <param name="provider">The provider object.</param>
		/// <param name="containerType">The type of the container, or <see langword="null" /> if there is no container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property, or <see langword="null" /> if the model is not a property.</param>
		/// <param name="displayColumnAttribute">The display column attribute.</param>
		// Token: 0x06004F55 RID: 20309 RVA: 0x001133BB File Offset: 0x001115BB
		public DataAnnotationsModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName, DisplayColumnAttribute displayColumnAttribute)
			: base(provider, containerType, modelAccessor, modelType, propertyName)
		{
			this._displayColumnAttribute = displayColumnAttribute;
		}

		/// <summary>Returns text to display for the model when the model represents a complex object. </summary>
		/// <returns>The text to display for a complex object. If there is a <see cref="T:System.ComponentModel.DataAnnotations.DisplayColumnAttribute" /> attribute for the model, the default is the name of the display column. Otherwise the default is determined by calling the <see cref="M:System.Web.ModelBinding.ModelMetadata.GetSimpleDisplayText" /> method of the <see cref="T:System.Web.ModelBinding.ModelMetadata" /> base class.</returns>
		// Token: 0x06004F56 RID: 20310 RVA: 0x001133D4 File Offset: 0x001115D4
		protected override string GetSimpleDisplayText()
		{
			if (base.Model != null && this._displayColumnAttribute != null && !string.IsNullOrEmpty(this._displayColumnAttribute.DisplayColumn))
			{
				PropertyInfo property = base.ModelType.GetProperty(this._displayColumnAttribute.DisplayColumn, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				DataAnnotationsModelMetadata.ValidateDisplayColumnAttribute(this._displayColumnAttribute, property, base.ModelType);
				object value = property.GetValue(base.Model, new object[0]);
				if (value != null)
				{
					return value.ToString();
				}
			}
			return base.GetSimpleDisplayText();
		}

		// Token: 0x06004F57 RID: 20311 RVA: 0x00113454 File Offset: 0x00111654
		private static void ValidateDisplayColumnAttribute(DisplayColumnAttribute displayColumnAttribute, PropertyInfo displayColumnProperty, Type modelType)
		{
			if (displayColumnProperty == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelMetadataProvider_UnknownProperty"), new object[] { modelType.FullName, displayColumnAttribute.DisplayColumn }));
			}
			if (displayColumnProperty.GetGetMethod() == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelMetadataProvider_UnreadableProperty"), new object[] { modelType.FullName, displayColumnAttribute.DisplayColumn }));
			}
		}

		// Token: 0x04002A6D RID: 10861
		private DisplayColumnAttribute _displayColumnAttribute;
	}
}
