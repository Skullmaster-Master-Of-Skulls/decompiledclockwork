using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an abstract class to implement a metadata provider.</summary>
	// Token: 0x02000641 RID: 1601
	public abstract class AssociatedMetadataProvider : ModelMetadataProvider
	{
		// Token: 0x06004F44 RID: 20292 RVA: 0x001130D4 File Offset: 0x001112D4
		private static void ApplyMetadataAwareAttributes(IEnumerable<Attribute> attributes, ModelMetadata result)
		{
			foreach (IMetadataAware metadataAware in attributes.OfType<IMetadataAware>())
			{
				metadataAware.OnMetadataCreated(result);
			}
		}

		/// <summary>When overridden in a derived class, creates metadata for a model.</summary>
		/// <param name="attributes">The attributes. </param>
		/// <param name="containerType">The type of the container, or <see langword="null" /> if there is no container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property, or <see langword="null" /> if the model is not a property.</param>
		/// <returns>Metadata for a model.</returns>
		// Token: 0x06004F45 RID: 20293
		protected abstract ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName);

		/// <summary>Enables derived classes to filter the list of attributes.</summary>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyDescriptor">The property descriptor.</param>
		/// <param name="attributes">The attributes.</param>
		/// <returns>A list of attributes.</returns>
		// Token: 0x06004F46 RID: 20294 RVA: 0x00113124 File Offset: 0x00111324
		protected virtual IEnumerable<Attribute> FilterAttributes(Type containerType, PropertyDescriptor propertyDescriptor, IEnumerable<Attribute> attributes)
		{
			return attributes;
		}

		/// <summary>When overridden in a derived class, returns metadata for all properties.</summary>
		/// <param name="container">The container.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <returns>Metadata for all properties.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="containerType" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F47 RID: 20295 RVA: 0x00113127 File Offset: 0x00111327
		public override IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			return this.GetMetadataForPropertiesImpl(container, containerType);
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x00113145 File Offset: 0x00111345
		private IEnumerable<ModelMetadata> GetMetadataForPropertiesImpl(object container, Type containerType)
		{
			foreach (object obj in this.GetTypeDescriptor(containerType).GetProperties())
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				Func<object> func = ((container == null) ? null : AssociatedMetadataProvider.GetPropertyValueAccessor(container, propertyDescriptor));
				yield return this.GetMetadataForProperty(func, containerType, propertyDescriptor);
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>When overridden in a derived class, returns metadata for a property specified by a property name.</summary>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <returns>Metadata for the specified property.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="containerType" /> parameter is <see langword="null" />.-or-The <paramref name="propertyName" /> parameter is <see langword="null" /> or empty.-or-A property that has the name specified by <paramref name="propertyName" /> cannot be found in the <paramref name="containerType" /> type.</exception>
		// Token: 0x06004F49 RID: 20297 RVA: 0x00113164 File Offset: 0x00111364
		public override ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentException(SR.GetString("Common_NullOrEmpty"), "propertyName");
			}
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(containerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(propertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_PropertyNotFound"), new object[] { containerType.FullName, propertyName }));
			}
			return this.GetMetadataForProperty(modelAccessor, containerType, propertyDescriptor);
		}

		/// <summary>When overridden in a derived class, returns metadata for a property specified by a property descriptor object.</summary>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyDescriptor">The property descriptor.</param>
		/// <returns>Metadata for the specified property.</returns>
		// Token: 0x06004F4A RID: 20298 RVA: 0x001131F4 File Offset: 0x001113F4
		protected virtual ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, PropertyDescriptor propertyDescriptor)
		{
			IEnumerable<Attribute> enumerable = this.FilterAttributes(containerType, propertyDescriptor, propertyDescriptor.Attributes.Cast<Attribute>());
			ModelMetadata modelMetadata = this.CreateMetadata(enumerable, containerType, modelAccessor, propertyDescriptor.PropertyType, propertyDescriptor.Name);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(enumerable, modelMetadata);
			return modelMetadata;
		}

		/// <summary>When overridden in a derived class, returns metadata for the model type.</summary>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <returns>Metadata for the model type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelType" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F4B RID: 20299 RVA: 0x00113234 File Offset: 0x00111434
		public override ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			IEnumerable<Attribute> enumerable = this.GetTypeDescriptor(modelType).GetAttributes().Cast<Attribute>();
			ModelMetadata modelMetadata = this.CreateMetadata(enumerable, null, modelAccessor, modelType, null);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(enumerable, modelMetadata);
			return modelMetadata;
		}

		// Token: 0x06004F4C RID: 20300 RVA: 0x0011327C File Offset: 0x0011147C
		private static Func<object> GetPropertyValueAccessor(object container, PropertyDescriptor property)
		{
			return () => property.GetValue(container);
		}

		/// <summary>When overridden in a derived class, returns a descriptor object for a specified type. </summary>
		/// <param name="type">The type.</param>
		/// <returns>The type descriptor object.</returns>
		// Token: 0x06004F4D RID: 20301 RVA: 0x001132A9 File Offset: 0x001114A9
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}
	}
}
