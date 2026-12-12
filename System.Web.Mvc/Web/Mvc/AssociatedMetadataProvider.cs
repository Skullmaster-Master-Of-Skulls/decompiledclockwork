using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Provides an abstract class to implement a metadata provider.</summary>
	// Token: 0x0200006C RID: 108
	public abstract class AssociatedMetadataProvider : ModelMetadataProvider
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00009738 File Offset: 0x00007938
		private static void ApplyMetadataAwareAttributes(IEnumerable<Attribute> attributes, ModelMetadata result)
		{
			foreach (IMetadataAware metadataAware in attributes.OfType<IMetadataAware>())
			{
				metadataAware.OnMetadataCreated(result);
			}
		}

		/// <summary>When overridden in a derived class, creates the model metadata for the property.</summary>
		/// <returns>The model metadata for the property.</returns>
		/// <param name="attributes">The set of attributes.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060002E6 RID: 742
		protected abstract ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName);

		/// <summary>Gets a list of attributes.</summary>
		/// <returns>A list of attributes.</returns>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyDescriptor">The property descriptor.</param>
		/// <param name="attributes">The attribute container.</param>
		// Token: 0x060002E7 RID: 743 RVA: 0x00009798 File Offset: 0x00007998
		protected virtual IEnumerable<Attribute> FilterAttributes(Type containerType, PropertyDescriptor propertyDescriptor, IEnumerable<Attribute> attributes)
		{
			if (typeof(ViewPage).IsAssignableFrom(containerType) || typeof(ViewUserControl).IsAssignableFrom(containerType))
			{
				return attributes.Where<Attribute>((Attribute a) => !(a is ReadOnlyAttribute));
			}
			return attributes;
		}

		/// <summary>Returns a list of properties for the model.</summary>
		/// <returns>A list of properties for the model.</returns>
		/// <param name="container">The model container.</param>
		/// <param name="containerType">The type of the container.</param>
		// Token: 0x060002E8 RID: 744 RVA: 0x000097F0 File Offset: 0x000079F0
		public override IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			PropertyDescriptorCollection properties = this.GetTypeDescriptor(containerType).GetProperties();
			ModelMetadata[] array = new ModelMetadata[properties.Count];
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor = properties[i];
				Func<object> func = ((container == null) ? null : AssociatedMetadataProvider.GetPropertyValueAccessor(container, propertyDescriptor));
				ModelMetadata metadataForProperty = this.GetMetadataForProperty(func, containerType, propertyDescriptor);
				if (metadataForProperty != null)
				{
					metadataForProperty.Container = container;
				}
				array[i] = metadataForProperty;
			}
			return array;
		}

		/// <summary>Returns the metadata for the specified property using the container type and property name.</summary>
		/// <returns>The metadata for the specified property using the container type and property name.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060002E9 RID: 745 RVA: 0x00009870 File Offset: 0x00007A70
		public override ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "propertyName");
			}
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(containerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(propertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, MvcResources.Common_PropertyNotFound, new object[] { containerType.FullName, propertyName }));
			}
			return this.GetMetadataForProperty(modelAccessor, containerType, propertyDescriptor);
		}

		/// <summary>Returns the metadata for the specified property using the container type and property descriptor.</summary>
		/// <returns>The metadata for the specified property using the container type and property descriptor.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyDescriptor">The property descriptor</param>
		// Token: 0x060002EA RID: 746 RVA: 0x000098F8 File Offset: 0x00007AF8
		protected virtual ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, PropertyDescriptor propertyDescriptor)
		{
			IEnumerable<Attribute> enumerable = this.FilterAttributes(containerType, propertyDescriptor, new AttributeList(propertyDescriptor.Attributes));
			ModelMetadata modelMetadata = this.CreateMetadata(enumerable, containerType, modelAccessor, propertyDescriptor.PropertyType, propertyDescriptor.Name);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(enumerable, modelMetadata);
			return modelMetadata;
		}

		/// <summary>Returns the metadata for the specified property using the type of the model.</summary>
		/// <returns>The metadata for the specified property using the type of the model.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x060002EB RID: 747 RVA: 0x00009938 File Offset: 0x00007B38
		public override ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			AttributeList attributeList = new AttributeList(this.GetTypeDescriptor(modelType).GetAttributes());
			ModelMetadata modelMetadata = this.CreateMetadata(attributeList, null, modelAccessor, modelType, null);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(attributeList, modelMetadata);
			return modelMetadata;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000999C File Offset: 0x00007B9C
		private static Func<object> GetPropertyValueAccessor(object container, PropertyDescriptor property)
		{
			return () => property.GetValue(container);
		}

		/// <summary>Returns the type descriptor from the specified type.</summary>
		/// <returns>The type descriptor.</returns>
		/// <param name="type">The type.</param>
		// Token: 0x060002ED RID: 749 RVA: 0x000099C9 File Offset: 0x00007BC9
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}
	}
}
