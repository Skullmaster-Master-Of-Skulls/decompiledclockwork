using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Provides a type converter to convert IList objects to and from a different representations
	/// </summary>
	// Token: 0x020017FA RID: 6138
	internal class ListConverter : CollectionConverter
	{
		/// <summary>
		/// Checks the possibility to convert from a different object type
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="sourceType">The type to convert from</param>
		/// <returns>True if conversion is possible</returns>
		// Token: 0x0600EEB0 RID: 61104 RVA: 0x0036552C File Offset: 0x0036372C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>
		/// Converts the given object to the type of this converter, using the specified
		///     context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">Current culture settings</param>
		/// <param name="sourceObj">The System.Object to convert.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEB1 RID: 61105 RVA: 0x0036554C File Offset: 0x0036374C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object sourceObj)
		{
			string text = sourceObj as string;
			if (text != null)
			{
				return text.Split(new char[] { ',' });
			}
			return base.ConvertFrom(context, culture, sourceObj);
		}

		/// <summary>
		/// Returns whether this converter can convert the object to the specified type,
		///     using the specified context.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="destinationType">A System.Type that represents the type you want to convert to.</param>
		/// <returns>true if this converter can perform the conversion; otherwise, false.</returns>
		// Token: 0x0600EEB2 RID: 61106 RVA: 0x00365580 File Offset: 0x00363780
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string[]) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>
		/// Converts the given value object to the specified type, using the specified
		///     context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">A System.Globalization.CultureInfo. If null is passed, the current culture
		///     is assumed.</param>
		/// <param name="destinationObj">The System.Object to convert.</param>
		/// <param name="destinationType">The System.Type to convert the value parameter to.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEB3 RID: 61107 RVA: 0x003655A0 File Offset: 0x003637A0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object destinationObj, Type destinationType)
		{
			string[] array = destinationObj as string[];
			if (array != null)
			{
				string text = string.Join(",", array);
				if (destinationType == typeof(InstanceDescriptor))
				{
					ConstructorInfo constructor = typeof(string).GetConstructor(new Type[] { typeof(string) });
					if (constructor != null)
					{
						return new InstanceDescriptor(constructor, new object[] { text });
					}
				}
				else if (destinationType == typeof(string))
				{
					return text;
				}
			}
			return base.ConvertTo(context, culture, destinationObj, destinationType);
		}
	}
}
