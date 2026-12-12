using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an abstract class for classes that implement a validation provider.</summary>
	// Token: 0x02000642 RID: 1602
	public abstract class AssociatedValidatorProvider : ModelValidatorProvider
	{
		/// <summary>Gets a type descriptor for the specified type.</summary>
		/// <param name="type">The type.</param>
		/// <returns>The type descriptor.</returns>
		// Token: 0x06004F4F RID: 20303 RVA: 0x001132A9 File Offset: 0x001114A9
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}

		/// <summary>Gets the validators for the model using the specified metadata and execution context.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <returns>The validators.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="metadata" /> or <paramref name="context" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property name in the metadata does not refer to one of the properties of the container type.</exception>
		// Token: 0x06004F50 RID: 20304 RVA: 0x001132BC File Offset: 0x001114BC
		public sealed override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (metadata.ContainerType != null && !string.IsNullOrEmpty(metadata.PropertyName))
			{
				return this.GetValidatorsForProperty(metadata, context);
			}
			return this.GetValidatorsForType(metadata, context);
		}

		/// <summary>When implemented in a derived type, gets the validators for the model, using the specified metadata, execution context, and attributes.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <param name="attributes">The attributes.</param>
		/// <returns>The validators.</returns>
		// Token: 0x06004F51 RID: 20305
		protected abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context, IEnumerable<Attribute> attributes);

		// Token: 0x06004F52 RID: 20306 RVA: 0x00113314 File Offset: 0x00111514
		private IEnumerable<ModelValidator> GetValidatorsForProperty(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(metadata.ContainerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(metadata.PropertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_PropertyNotFound"), new object[]
				{
					metadata.ContainerType.FullName,
					metadata.PropertyName
				}), "metadata");
			}
			return this.GetValidators(metadata, context, propertyDescriptor.Attributes.OfType<Attribute>());
		}

		// Token: 0x06004F53 RID: 20307 RVA: 0x00113393 File Offset: 0x00111593
		private IEnumerable<ModelValidator> GetValidatorsForType(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return this.GetValidators(metadata, context, this.GetTypeDescriptor(metadata.ModelType).GetAttributes().Cast<Attribute>());
		}
	}
}
