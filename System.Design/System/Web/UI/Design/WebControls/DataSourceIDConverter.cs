using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Creates a user-selectable list of data source names.</summary>
	// Token: 0x020000C1 RID: 193
	public class DataSourceIDConverter : TypeConverter
	{
		/// <summary>Gets a value indicating whether this converter can convert an object in the specified source type to the native type of the converter.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about a context to a type converter so that the type converter can perform a conversion.</param>
		/// <param name="sourceType">The <see cref="T:System.Type" /> of the object for which conversion is being requested.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="sourceType" /> is a string; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000624 RID: 1572 RVA: 0x0000BC9C File Offset: 0x00009E9C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		/// <summary>Converts the specified object to the native type of the converter.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about a context to a type converter so that the type converter can perform a conversion.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that specifies the culture of the <paramref name="value" /> parameter.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>The <paramref name="value" /> parameter is returned as a string.</returns>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="value" /> is other than a string or <see langword="null" />.</exception>
		// Token: 0x06000625 RID: 1573 RVA: 0x0000BCB3 File Offset: 0x00009EB3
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

		/// <summary>Returns a list of the available data source names.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about a context to a type converter so that the type converter can perform a conversion.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> containing the names of the controls that implement the <see cref="T:System.Web.UI.IDataSource" /> interface and are available for use in the given context.</returns>
		// Token: 0x06000626 RID: 1574 RVA: 0x00020F80 File Offset: 0x0001F180
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			string[] array = null;
			if (context != null)
			{
				WebFormsRootDesigner webFormsRootDesigner = null;
				IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					IComponent rootComponent = designerHost.RootComponent;
					if (rootComponent != null)
					{
						webFormsRootDesigner = designerHost.GetDesigner(rootComponent) as WebFormsRootDesigner;
					}
				}
				if (webFormsRootDesigner != null && !webFormsRootDesigner.IsDesignerViewLocked)
				{
					IComponent component = context.Instance as IComponent;
					if (component == null)
					{
						DesignerActionList designerActionList = context.Instance as DesignerActionList;
						if (designerActionList != null)
						{
							component = designerActionList.Component;
						}
					}
					IList<IComponent> allComponents = ControlHelper.GetAllComponents(component, new ControlHelper.IsValidComponentDelegate(this.IsValidDataSource));
					List<string> list = new List<string>();
					foreach (IComponent component2 in allComponents)
					{
						Control control = component2 as Control;
						if (control != null && !string.IsNullOrEmpty(control.ID) && !list.Contains(control.ID))
						{
							list.Add(control.ID);
						}
					}
					list.Sort(StringComparer.OrdinalIgnoreCase);
					list.Insert(0, SR.GetString("DataSourceIDChromeConverter_NoDataSource"));
					list.Add(SR.GetString("DataSourceIDChromeConverter_NewDataSource"));
					array = list.ToArray();
				}
			}
			return new TypeConverter.StandardValuesCollection(array);
		}

		/// <summary>Gets a value indicating whether the returned data source names are an exclusive list of possible values.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about a context to a type converter so that the type converter can perform a conversion.</param>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x06000627 RID: 1575 RVA: 0x0000445B File Offset: 0x0000265B
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Gets a value indicating whether this object returns a standard set of data source names that can be picked from a list.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about a context to a type converter so that the type converter can perform a conversion.</param>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x06000628 RID: 1576 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		/// <summary>Gets a value that indicates whether the specified component is a valid data source.</summary>
		/// <param name="component">An object that implements the <see cref="T:System.ComponentModel.IComponent" /> interface.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="component" /> is a valid data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000629 RID: 1577 RVA: 0x000210D4 File Offset: 0x0001F2D4
		protected virtual bool IsValidDataSource(IComponent component)
		{
			Control control = component as Control;
			return control != null && !string.IsNullOrEmpty(control.ID) && component is IDataSource;
		}
	}
}
