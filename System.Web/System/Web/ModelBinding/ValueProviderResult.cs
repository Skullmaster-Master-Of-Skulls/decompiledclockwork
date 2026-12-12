using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the result of retrieving a value from a value provider. </summary>
	// Token: 0x0200066F RID: 1647
	[Serializable]
	public class ValueProviderResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ValueProviderResult" /> class.</summary>
		// Token: 0x0600505A RID: 20570 RVA: 0x000030B5 File Offset: 0x000012B5
		protected ValueProviderResult()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ValueProviderResult" /> class by using the specified raw value, attempted value, and culture information.</summary>
		/// <param name="rawValue">The raw value.</param>
		/// <param name="attemptedValue">The attempted value.</param>
		/// <param name="culture">The culture information.</param>
		// Token: 0x0600505B RID: 20571 RVA: 0x0011535B File Offset: 0x0011355B
		public ValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture)
		{
			this.RawValue = rawValue;
			this.AttemptedValue = attemptedValue;
			this.Culture = culture;
		}

		/// <summary>Gets or sets the raw value that is converted to a string for display.</summary>
		/// <returns>A string representation of the raw value.</returns>
		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x00115378 File Offset: 0x00113578
		// (set) Token: 0x0600505D RID: 20573 RVA: 0x00115380 File Offset: 0x00113580
		public string AttemptedValue { get; protected set; }

		/// <summary>Gets or sets the culture.</summary>
		/// <returns>The culture.</returns>
		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x0600505E RID: 20574 RVA: 0x00115389 File Offset: 0x00113589
		// (set) Token: 0x0600505F RID: 20575 RVA: 0x001153A4 File Offset: 0x001135A4
		public CultureInfo Culture
		{
			get
			{
				if (this._instanceCulture == null)
				{
					this._instanceCulture = ValueProviderResult._staticCulture;
				}
				return this._instanceCulture;
			}
			protected set
			{
				this._instanceCulture = value;
			}
		}

		/// <summary>Gets or sets the raw value that is supplied by the value provider.</summary>
		/// <returns>The raw value.</returns>
		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x001153AD File Offset: 0x001135AD
		// (set) Token: 0x06005061 RID: 20577 RVA: 0x001153B5 File Offset: 0x001135B5
		public object RawValue { get; protected set; }

		// Token: 0x06005062 RID: 20578 RVA: 0x001153C0 File Offset: 0x001135C0
		private static object ConvertSimpleType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			string text = value as string;
			if (text != null && text.Trim().Length == 0)
			{
				return null;
			}
			TypeConverter typeConverter = TypeDescriptor.GetConverter(destinationType);
			bool flag = typeConverter.CanConvertFrom(value.GetType());
			if (!flag)
			{
				typeConverter = TypeDescriptor.GetConverter(value.GetType());
			}
			if (flag || typeConverter.CanConvertTo(destinationType))
			{
				object obj2;
				try
				{
					object obj = (flag ? typeConverter.ConvertFrom(null, culture, value) : typeConverter.ConvertTo(null, culture, value, destinationType));
					obj2 = obj;
				}
				catch (Exception ex)
				{
					string text2 = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_ConversionThrew"), new object[]
					{
						value.GetType().FullName,
						destinationType.FullName
					});
					throw new InvalidOperationException(text2, ex);
				}
				return obj2;
			}
			if (destinationType.IsEnum && value is int)
			{
				return Enum.ToObject(destinationType, (int)value);
			}
			Type underlyingType = Nullable.GetUnderlyingType(destinationType);
			if (underlyingType != null)
			{
				return ValueProviderResult.ConvertSimpleType(culture, value, underlyingType);
			}
			string text3 = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_NoConverterExists"), new object[]
			{
				value.GetType().FullName,
				destinationType.FullName
			});
			throw new InvalidOperationException(text3);
		}

		/// <summary>Converts a value that is encapsulated by this result to the specified type.</summary>
		/// <param name="type">The type.</param>
		/// <returns>The converted value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">Conversion was unsuccessful.</exception>
		// Token: 0x06005063 RID: 20579 RVA: 0x00115508 File Offset: 0x00113708
		public object ConvertTo(Type type)
		{
			return this.ConvertTo(type, null);
		}

		/// <summary>Converts the value that is encapsulated by this result to the specified type by using the specified culture information.</summary>
		/// <param name="type">The type.</param>
		/// <param name="culture">The culture information.</param>
		/// <returns>The converted value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">Conversion was unsuccessful.</exception>
		// Token: 0x06005064 RID: 20580 RVA: 0x00115514 File Offset: 0x00113714
		public virtual object ConvertTo(Type type, CultureInfo culture)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CultureInfo cultureInfo = culture ?? this.Culture;
			return ValueProviderResult.UnwrapPossibleArrayType(cultureInfo, this.RawValue, type);
		}

		// Token: 0x06005065 RID: 20581 RVA: 0x00115550 File Offset: 0x00113750
		private static object UnwrapPossibleArrayType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			Array array = value as Array;
			if (destinationType.IsArray)
			{
				Type elementType = destinationType.GetElementType();
				if (array != null)
				{
					IList list = Array.CreateInstance(elementType, array.Length);
					for (int i = 0; i < array.Length; i++)
					{
						list[i] = ValueProviderResult.ConvertSimpleType(culture, array.GetValue(i), elementType);
					}
					return list;
				}
				object obj = ValueProviderResult.ConvertSimpleType(culture, value, elementType);
				IList list2 = Array.CreateInstance(elementType, 1);
				list2[0] = obj;
				return list2;
			}
			else
			{
				if (array == null)
				{
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				if (array.Length > 0)
				{
					value = array.GetValue(0);
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				return null;
			}
		}

		// Token: 0x04002ABB RID: 10939
		private static readonly CultureInfo _staticCulture = CultureInfo.InvariantCulture;

		// Token: 0x04002ABC RID: 10940
		private CultureInfo _instanceCulture;
	}
}
