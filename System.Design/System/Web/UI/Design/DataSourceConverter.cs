using System;
using System.CodeDom;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a type converter that can retrieve a list of data sources accessible to the current component.</summary>
	// Token: 0x0200002B RID: 43
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataSourceConverter : TypeConverter
	{
		/// <summary>Gets a value indicating whether the converter can convert an object of the specified source type to the native type of the converter.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents the type you want to convert from.</param>
		/// <returns>
		///   <see langword="true" /> if the converter can perform the conversion; otherwise, <see langword="false" />.  
		/// As implemented in this class, this method always returns <see langword="false" />.</returns>
		// Token: 0x06000153 RID: 339 RVA: 0x0000BC9C File Offset: 0x00009E9C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		/// <summary>Converts the specified object to the native type of the converter.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> that can be used to support localization features.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to convert.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the specified object after conversion.</returns>
		/// <exception cref="T:System.NotSupportedException">The conversion could not be performed.</exception>
		// Token: 0x06000154 RID: 340 RVA: 0x0000BCB3 File Offset: 0x00009EB3
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (value.GetType() == typeof(string))
			{
				return (string)value;
			}
			throw base.GetConvertFromException(value);
		}

		/// <summary>Gets the standard data sources accessible to the control.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> indicating the component or control to get values for.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> listing the standard accessible data sources.</returns>
		// Token: 0x06000155 RID: 341 RVA: 0x0000C358 File Offset: 0x0000A558
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			object[] array = null;
			if (context != null)
			{
				ArrayList arrayList = new ArrayList();
				IContainer container = context.Container;
				if (container != null)
				{
					ComponentCollection components = container.Components;
					foreach (object obj in ((IEnumerable)components))
					{
						IComponent component = (IComponent)obj;
						if (this.IsValidDataSource(component) && !Marshal.IsComObject(component))
						{
							PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(component)["Modifiers"];
							if (propertyDescriptor != null)
							{
								MemberAttributes memberAttributes = (MemberAttributes)propertyDescriptor.GetValue(component);
								if ((memberAttributes & MemberAttributes.AccessMask) == MemberAttributes.Private)
								{
									continue;
								}
							}
							ISite site = component.Site;
							if (site != null)
							{
								string name = site.Name;
								if (name != null)
								{
									arrayList.Add(name);
								}
							}
						}
					}
				}
				array = arrayList.ToArray();
				Array.Sort(array, Comparer.Default);
			}
			return new TypeConverter.StandardValuesCollection(array);
		}

		/// <summary>Gets a value indicating whether the collection of standard values returned from <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" /> is a list of all possible values.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> returned from <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" /> is an exclusive list of all possible values; <see langword="false" /> if other values are possible.  
		/// As implemented in this class, this method always returns <see langword="false" />.</returns>
		// Token: 0x06000156 RID: 342 RVA: 0x0000445B File Offset: 0x0000265B
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Gets a value indicating whether the converter supports a standard set of values that can be picked from a list.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>
		///   <see langword="true" /> if <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" /> should be called to find a common set of values the object supports; otherwise, <see langword="false" />. This implementation always returns <see langword="true" />.</returns>
		// Token: 0x06000157 RID: 343 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		/// <summary>Indicates whether the specified component is a valid data source for this converter.</summary>
		/// <param name="component">The component to check as a valid data source.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="component" /> implements <see cref="T:System.Collections.IEnumerable" /> or <see cref="T:System.ComponentModel.IListSource" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000158 RID: 344 RVA: 0x0000C458 File Offset: 0x0000A658
		protected virtual bool IsValidDataSource(IComponent component)
		{
			return component is IEnumerable || component is IListSource;
		}
	}
}
