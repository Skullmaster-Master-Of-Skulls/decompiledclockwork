using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides a type converter for a property representing the field name of a bound column field in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
	// Token: 0x02000024 RID: 36
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataColumnSelectionConverter : TypeConverter
	{
		/// <summary>Indicates whether the specified source type can be converted to the type of the associated control property.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implementation that can be used to gain additional context information.</param>
		/// <param name="sourceType">The type to convert from.</param>
		/// <returns>
		///   <see langword="true" /> if the converter can perform the conversion; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600012C RID: 300 RVA: 0x0000BC9C File Offset: 0x00009E9C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		/// <summary>Converts the specified object to the type of the associated control property.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implementation that can be used to gain additional context information.</param>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> object that can be used to support localization features.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>An <see cref="T:System.Object" /> instance that represents the converted object.</returns>
		/// <exception cref="T:System.NotSupportedException">The conversion could not be performed.</exception>
		// Token: 0x0600012D RID: 301 RVA: 0x0000BCB3 File Offset: 0x00009EB3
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

		/// <summary>Returns a list of available values that can be assigned to the associated control property.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implementation that can be used to gain additional context information.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> instance containing available values for assignment to the associated control property.</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			string[] array = null;
			ArrayList arrayList = new ArrayList();
			if (context != null)
			{
				IComponent component = context.Instance as IComponent;
				if (component != null)
				{
					GridView gridView = component as GridView;
					if (gridView != null)
					{
						if (gridView.AutoGenerateColumns)
						{
							DataFieldConverter dataFieldConverter = new DataFieldConverter();
							TypeConverter.StandardValuesCollection standardValues = dataFieldConverter.GetStandardValues(context);
							foreach (object obj in standardValues)
							{
								arrayList.Add(obj);
							}
						}
						DataControlFieldCollection columns = gridView.Columns;
						foreach (object obj2 in columns)
						{
							DataControlField dataControlField = (DataControlField)obj2;
							BoundField boundField = dataControlField as BoundField;
							if (boundField != null)
							{
								string dataField = boundField.DataField;
								if (!arrayList.Contains(dataField))
								{
									arrayList.Add(dataField);
								}
							}
						}
						arrayList.Sort();
						array = new string[arrayList.Count];
						arrayList.CopyTo(array, 0);
					}
				}
			}
			return new TypeConverter.StandardValuesCollection(array);
		}

		/// <summary>Indicates whether this converter returns a list containing all possible values that can be assigned to the associated control property.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implementation that can be used to gain additional context information.</param>
		/// <returns>
		///   <see langword="true" /> if this converter returns a list containing all possible values that can be assigned to the associated control property; otherwise <see langword="false" />.</returns>
		// Token: 0x0600012F RID: 303 RVA: 0x0000445B File Offset: 0x0000265B
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Indicates whether this converter returns a set of available values for assignment to a control property, within the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implementation that can be used to gain additional context information.</param>
		/// <returns>
		///   <see langword="true" /> if this converter returns a standard set of available values for assignment to the associated control property; otherwise <see langword="false" />.</returns>
		// Token: 0x06000130 RID: 304 RVA: 0x0000BE1C File Offset: 0x0000A01C
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance is IComponent;
		}
	}
}
