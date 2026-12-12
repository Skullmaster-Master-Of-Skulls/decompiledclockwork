using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Diagnostics.Design
{
	/// <summary>Provides the type converter for the <see cref="P:System.Diagnostics.EventLog.Log" /> property.</summary>
	// Token: 0x02000211 RID: 529
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class LogConverter : TypeConverter
	{
		/// <summary>Indicates whether this converter can convert an object of the given type to the type of this converter, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="sourceType">A T:System.Type  that represents the type you want to convert from.</param>
		/// <returns>
		///   <see langword="true" /> if the conversion can be performed; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600138C RID: 5004 RVA: 0x00010631 File Offset: 0x0000E831
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Converts the given object to a string, using the specified context and culture information.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext  that provides a format context.</param>
		/// <param name="culture">The T:System.Globalization.CultureInfo  to use as the current culture.</param>
		/// <param name="value">The T:System.Object  to convert</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the converted value.</returns>
		// Token: 0x0600138D RID: 5005 RVA: 0x0006FB30 File Offset: 0x0006DD30
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return ((string)value).Trim();
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>Gets a collection of standard values for the data type this validator is designed for.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that holds a standard set of valid values, or <see langword="null" /> if the data type does not support a standard set of values.</returns>
		// Token: 0x0600138E RID: 5006 RVA: 0x0006FB5C File Offset: 0x0006DD5C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			EventLog eventLog = ((context == null) ? null : (context.Instance as EventLog));
			string text = ".";
			if (eventLog != null)
			{
				text = eventLog.MachineName;
			}
			if (this.values == null || text != this.oldMachineName)
			{
				try
				{
					EventLog[] eventLogs = EventLog.GetEventLogs(text);
					object[] array = new object[eventLogs.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = eventLogs[i].Log;
					}
					this.values = new TypeConverter.StandardValuesCollection(array);
					this.oldMachineName = text;
				}
				catch (Exception)
				{
				}
			}
			return this.values;
		}

		/// <summary>Indicates whether this object supports a standard set of values that can be picked from a list using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <returns>
		///   <see langword="true" /> because <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" /> should be called to find a common set of values the object supports. This method never returns <see langword="false" />.</returns>
		// Token: 0x0600138F RID: 5007 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000A7F RID: 2687
		private TypeConverter.StandardValuesCollection values;

		// Token: 0x04000A80 RID: 2688
		private string oldMachineName;
	}
}
