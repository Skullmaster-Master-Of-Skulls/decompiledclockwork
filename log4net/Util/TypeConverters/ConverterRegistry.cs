using System;
using System.Collections;
using System.Net;
using System.Text;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	/// <summary>
	/// Register of type converters for specific types.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Maintains a registry of type converters used to convert between
	/// types.
	/// </para>
	/// <para>
	/// Use the <see cref="M:AddConverter(Type, object)" /> and 
	/// <see cref="M:AddConverter(Type, Type)" /> methods to register new converters.
	/// The <see cref="M:log4net.Util.TypeConverters.ConverterRegistry.GetConvertTo(System.Type,System.Type)" /> and <see cref="M:log4net.Util.TypeConverters.ConverterRegistry.GetConvertFrom(System.Type)" /> methods
	/// lookup appropriate converters to use.
	/// </para>
	/// </remarks>
	/// <seealso cref="T:log4net.Util.TypeConverters.IConvertFrom" />
	/// <seealso cref="T:log4net.Util.TypeConverters.IConvertTo" />
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000E7 RID: 231
	public sealed class ConverterRegistry
	{
		/// <summary>
		/// Private constructor
		/// </summary>
		/// <remarks>
		/// Initializes a new instance of the <see cref="T:log4net.Util.TypeConverters.ConverterRegistry" /> class.
		/// </remarks>
		// Token: 0x06000692 RID: 1682 RVA: 0x00015007 File Offset: 0x00013207
		private ConverterRegistry()
		{
		}

		/// <summary>
		/// Static constructor.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This constructor defines the intrinsic type converters.
		/// </para>
		/// </remarks>
		// Token: 0x06000693 RID: 1683 RVA: 0x00015010 File Offset: 0x00013210
		static ConverterRegistry()
		{
			ConverterRegistry.AddConverter(typeof(bool), typeof(BooleanConverter));
			ConverterRegistry.AddConverter(typeof(Encoding), typeof(EncodingConverter));
			ConverterRegistry.AddConverter(typeof(Type), typeof(TypeConverter));
			ConverterRegistry.AddConverter(typeof(PatternLayout), typeof(PatternLayoutConverter));
			ConverterRegistry.AddConverter(typeof(PatternString), typeof(PatternStringConverter));
			ConverterRegistry.AddConverter(typeof(IPAddress), typeof(IPAddressConverter));
		}

		/// <summary>
		/// Adds a converter for a specific type.
		/// </summary>
		/// <param name="destinationType">The type being converted to.</param>
		/// <param name="converter">The type converter to use to convert to the destination type.</param>
		/// <remarks>
		/// <para>
		/// Adds a converter instance for a specific type.
		/// </para>
		/// </remarks>
		// Token: 0x06000694 RID: 1684 RVA: 0x000150CC File Offset: 0x000132CC
		public static void AddConverter(Type destinationType, object converter)
		{
			if (destinationType != null && converter != null)
			{
				lock (ConverterRegistry.s_type2converter)
				{
					ConverterRegistry.s_type2converter[destinationType] = converter;
				}
			}
		}

		/// <summary>
		/// Adds a converter for a specific type.
		/// </summary>
		/// <param name="destinationType">The type being converted to.</param>
		/// <param name="converterType">The type of the type converter to use to convert to the destination type.</param>
		/// <remarks>
		/// <para>
		/// Adds a converter <see cref="T:System.Type" /> for a specific type.
		/// </para>
		/// </remarks>
		// Token: 0x06000695 RID: 1685 RVA: 0x00015120 File Offset: 0x00013320
		public static void AddConverter(Type destinationType, Type converterType)
		{
			ConverterRegistry.AddConverter(destinationType, ConverterRegistry.CreateConverterInstance(converterType));
		}

		/// <summary>
		/// Gets the type converter to use to convert values to the destination type.
		/// </summary>
		/// <param name="sourceType">The type being converted from.</param>
		/// <param name="destinationType">The type being converted to.</param>
		/// <returns>
		/// The type converter instance to use for type conversions or <c>null</c> 
		/// if no type converter is found.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Gets the type converter to use to convert values to the destination type.
		/// </para>
		/// </remarks>
		// Token: 0x06000696 RID: 1686 RVA: 0x00015130 File Offset: 0x00013330
		public static IConvertTo GetConvertTo(Type sourceType, Type destinationType)
		{
			IConvertTo convertTo2;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertTo convertTo = ConverterRegistry.s_type2converter[sourceType] as IConvertTo;
				if (convertTo == null)
				{
					convertTo = ConverterRegistry.GetConverterFromAttribute(sourceType) as IConvertTo;
					if (convertTo != null)
					{
						ConverterRegistry.s_type2converter[sourceType] = convertTo;
					}
				}
				convertTo2 = convertTo;
			}
			return convertTo2;
		}

		/// <summary>
		/// Gets the type converter to use to convert values to the destination type.
		/// </summary>
		/// <param name="destinationType">The type being converted to.</param>
		/// <returns>
		/// The type converter instance to use for type conversions or <c>null</c> 
		/// if no type converter is found.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Gets the type converter to use to convert values to the destination type.
		/// </para>
		/// </remarks>
		// Token: 0x06000697 RID: 1687 RVA: 0x0001519C File Offset: 0x0001339C
		public static IConvertFrom GetConvertFrom(Type destinationType)
		{
			IConvertFrom convertFrom2;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertFrom convertFrom = ConverterRegistry.s_type2converter[destinationType] as IConvertFrom;
				if (convertFrom == null)
				{
					convertFrom = ConverterRegistry.GetConverterFromAttribute(destinationType) as IConvertFrom;
					if (convertFrom != null)
					{
						ConverterRegistry.s_type2converter[destinationType] = convertFrom;
					}
				}
				convertFrom2 = convertFrom;
			}
			return convertFrom2;
		}

		/// <summary>
		/// Lookups the type converter to use as specified by the attributes on the 
		/// destination type.
		/// </summary>
		/// <param name="destinationType">The type being converted to.</param>
		/// <returns>
		/// The type converter instance to use for type conversions or <c>null</c> 
		/// if no type converter is found.
		/// </returns>
		// Token: 0x06000698 RID: 1688 RVA: 0x00015208 File Offset: 0x00013408
		private static object GetConverterFromAttribute(Type destinationType)
		{
			object[] customAttributes = destinationType.GetCustomAttributes(typeof(TypeConverterAttribute), true);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = customAttributes[0] as TypeConverterAttribute;
				if (typeConverterAttribute != null)
				{
					Type typeFromString = SystemInfo.GetTypeFromString(destinationType, typeConverterAttribute.ConverterTypeName, false, true);
					return ConverterRegistry.CreateConverterInstance(typeFromString);
				}
			}
			return null;
		}

		/// <summary>
		/// Creates the instance of the type converter.
		/// </summary>
		/// <param name="converterType">The type of the type converter.</param>
		/// <returns>
		/// The type converter instance to use for type conversions or <c>null</c> 
		/// if no type converter is found.
		/// </returns>
		/// <remarks>
		/// <para>
		/// The type specified for the type converter must implement 
		/// the <see cref="T:log4net.Util.TypeConverters.IConvertFrom" /> or <see cref="T:log4net.Util.TypeConverters.IConvertTo" /> interfaces 
		/// and must have a public default (no argument) constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000699 RID: 1689 RVA: 0x00015254 File Offset: 0x00013454
		private static object CreateConverterInstance(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType", "CreateConverterInstance cannot create instance, converterType is null");
			}
			if (!typeof(IConvertFrom).IsAssignableFrom(converterType))
			{
				if (!typeof(IConvertTo).IsAssignableFrom(converterType))
				{
					goto IL_0069;
				}
			}
			try
			{
				return Activator.CreateInstance(converterType);
			}
			catch (Exception ex)
			{
				LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], Exception in call to Activator.CreateInstance", ex);
				goto IL_0088;
			}
			IL_0069:
			LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], type does not implement IConvertFrom or IConvertTo");
			IL_0088:
			return null;
		}

		/// <summary>
		/// The fully qualified type of the ConverterRegistry class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000296 RID: 662
		private static readonly Type declaringType = typeof(ConverterRegistry);

		/// <summary>
		/// Mapping from <see cref="T:System.Type" /> to type converter.
		/// </summary>
		// Token: 0x04000297 RID: 663
		private static Hashtable s_type2converter = new Hashtable();
	}
}
