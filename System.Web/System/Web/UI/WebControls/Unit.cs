using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a length measurement.</summary>
	// Token: 0x02000505 RID: 1285
	[TypeConverter(typeof(UnitConverter))]
	[Serializable]
	public struct Unit
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Unit" /> structure with the specified 32-bit signed integer.</summary>
		/// <param name="value">A 32-bit signed integer that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" /> in pixels. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="value" /> is not between -32768 and 32767. </exception>
		// Token: 0x060040D4 RID: 16596 RVA: 0x000D3ED1 File Offset: 0x000D20D1
		public Unit(int value)
		{
			if (value < -32768 || value > 32767)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.value = (double)value;
			this.type = UnitType.Pixel;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Unit" /> structure with the specified double precision floating point number.</summary>
		/// <param name="value">A double precision floating point number that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" /> in pixels. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="value" /> is not between -32768 and 32767. </exception>
		// Token: 0x060040D5 RID: 16597 RVA: 0x000D3EFD File Offset: 0x000D20FD
		public Unit(double value)
		{
			if (value < -32768.0 || value > 32767.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.value = (double)((int)value);
			this.type = UnitType.Pixel;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Unit" /> structure with the specified double precision floating point number and <see cref="T:System.Web.UI.WebControls.UnitType" />.</summary>
		/// <param name="value">A double precision floating point number that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.UnitType" /> enumeration values. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="value" /> is not between -32768 and 32767. </exception>
		// Token: 0x060040D6 RID: 16598 RVA: 0x000D3F34 File Offset: 0x000D2134
		public Unit(double value, UnitType type)
		{
			if (value < -32768.0 || value > 32767.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (type == UnitType.Pixel)
			{
				this.value = (double)((int)value);
			}
			else
			{
				this.value = value;
			}
			this.type = type;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Unit" /> structure with the specified length.</summary>
		/// <param name="value">A string that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified length is not between -32768 and 32767. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="value" /> is not a valid CSS-compliant unit expression. </exception>
		// Token: 0x060040D7 RID: 16599 RVA: 0x000D3F81 File Offset: 0x000D2181
		public Unit(string value)
		{
			this = new Unit(value, CultureInfo.CurrentCulture, UnitType.Pixel);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Unit" /> structure with the specified length and <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="value">A string that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that represents the culture. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified length is not between -32768 and 32767. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="value" /> is not a valid CSS-compliant unit expression. </exception>
		// Token: 0x060040D8 RID: 16600 RVA: 0x000D3F90 File Offset: 0x000D2190
		public Unit(string value, CultureInfo culture)
		{
			this = new Unit(value, culture, UnitType.Pixel);
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x000D3F9C File Offset: 0x000D219C
		internal Unit(string value, CultureInfo culture, UnitType defaultType)
		{
			if (string.IsNullOrEmpty(value))
			{
				this.value = 0.0;
				this.type = (UnitType)0;
				return;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentCulture;
			}
			string text = value.Trim().ToLower(CultureInfo.InvariantCulture);
			int length = text.Length;
			int num = -1;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if ((c < '0' || c > '9') && c != '-' && c != '.' && c != ',')
				{
					break;
				}
				num = i;
			}
			if (num == -1)
			{
				throw new FormatException(SR.GetString("UnitParseNoDigits", new object[] { value }));
			}
			if (num < length - 1)
			{
				this.type = Unit.GetTypeFromString(text.Substring(num + 1).Trim());
			}
			else
			{
				this.type = defaultType;
			}
			string text2 = text.Substring(0, num + 1);
			try
			{
				TypeConverter typeConverter = new SingleConverter();
				this.value = (double)((float)typeConverter.ConvertFromString(null, culture, text2));
				if (this.type == UnitType.Pixel)
				{
					this.value = (double)((int)this.value);
				}
			}
			catch
			{
				throw new FormatException(SR.GetString("UnitParseNumericPart", new object[]
				{
					value,
					text2,
					this.type.ToString("G")
				}));
			}
			if (this.value < -32768.0 || this.value > 32767.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Unit" /> is empty.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Unit" /> is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x060040DA RID: 16602 RVA: 0x000D4124 File Offset: 0x000D2324
		public bool IsEmpty
		{
			get
			{
				return this.type == (UnitType)0;
			}
		}

		/// <summary>Gets the unit type of the <see cref="T:System.Web.UI.WebControls.Unit" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.UnitType" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.UnitType.Pixel" />.</returns>
		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x060040DB RID: 16603 RVA: 0x000D412F File Offset: 0x000D232F
		public UnitType Type
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this.type;
				}
				return UnitType.Pixel;
			}
		}

		/// <summary>Gets the length of the <see cref="T:System.Web.UI.WebControls.Unit" />.</summary>
		/// <returns>A double-precision floating point number that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />.</returns>
		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x000D4141 File Offset: 0x000D2341
		public double Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
		// Token: 0x060040DD RID: 16605 RVA: 0x000D414C File Offset: 0x000D234C
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.type.GetHashCode(), this.value.GetHashCode());
		}

		/// <summary>Compares this <see cref="T:System.Web.UI.WebControls.Unit" /> with the specified object.</summary>
		/// <param name="obj">The object for comparison. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Unit" /> that this method is called from is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040DE RID: 16606 RVA: 0x000D4180 File Offset: 0x000D2380
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is Unit))
			{
				return false;
			}
			Unit unit = (Unit)obj;
			return unit.type == this.type && unit.value == this.value;
		}

		/// <summary>Compares two <see cref="T:System.Web.UI.WebControls.Unit" /> objects to determine whether they are equal.</summary>
		/// <param name="left">The <see cref="T:System.Web.UI.WebControls.Unit" /> on the left side of the operator. </param>
		/// <param name="right">The <see cref="T:System.Web.UI.WebControls.Unit" /> on the right side of the operator. </param>
		/// <returns>
		///     <see langword="true" /> if both <see cref="T:System.Web.UI.WebControls.Unit" /> objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040DF RID: 16607 RVA: 0x000D41C0 File Offset: 0x000D23C0
		public static bool operator ==(Unit left, Unit right)
		{
			return left.type == right.type && left.value == right.value;
		}

		/// <summary>Compares two <see cref="T:System.Web.UI.WebControls.Unit" /> objects to determine whether they are not equal.</summary>
		/// <param name="left">The <see cref="T:System.Web.UI.WebControls.Unit" /> on the left side of the operator. </param>
		/// <param name="right">The <see cref="T:System.Web.UI.WebControls.Unit" /> on the right side of the operator. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Unit" /> objects are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040E0 RID: 16608 RVA: 0x000D41E0 File Offset: 0x000D23E0
		public static bool operator !=(Unit left, Unit right)
		{
			return left.type != right.type || left.value != right.value;
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x000D4204 File Offset: 0x000D2404
		private static string GetStringFromType(UnitType type)
		{
			switch (type)
			{
			case UnitType.Pixel:
				return "px";
			case UnitType.Point:
				return "pt";
			case UnitType.Pica:
				return "pc";
			case UnitType.Inch:
				return "in";
			case UnitType.Mm:
				return "mm";
			case UnitType.Cm:
				return "cm";
			case UnitType.Percentage:
				return "%";
			case UnitType.Em:
				return "em";
			case UnitType.Ex:
				return "ex";
			default:
				return string.Empty;
			}
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x000D427C File Offset: 0x000D247C
		private static UnitType GetTypeFromString(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return UnitType.Pixel;
			}
			if (value.Equals("px"))
			{
				return UnitType.Pixel;
			}
			if (value.Equals("pt"))
			{
				return UnitType.Point;
			}
			if (value.Equals("%"))
			{
				return UnitType.Percentage;
			}
			if (value.Equals("pc"))
			{
				return UnitType.Pica;
			}
			if (value.Equals("in"))
			{
				return UnitType.Inch;
			}
			if (value.Equals("mm"))
			{
				return UnitType.Mm;
			}
			if (value.Equals("cm"))
			{
				return UnitType.Cm;
			}
			if (value.Equals("em"))
			{
				return UnitType.Em;
			}
			if (value.Equals("ex"))
			{
				return UnitType.Ex;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		/// <summary>Converts the specified string to a <see cref="T:System.Web.UI.WebControls.Unit" />.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the specified string.</returns>
		// Token: 0x060040E3 RID: 16611 RVA: 0x000D4328 File Offset: 0x000D2528
		public static Unit Parse(string s)
		{
			return new Unit(s, CultureInfo.CurrentCulture);
		}

		/// <summary>Converts the specified string and <see cref="T:System.Globalization.CultureInfo" /> to a <see cref="T:System.Web.UI.WebControls.Unit" />.</summary>
		/// <param name="s">The string to convert. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that represents the culture. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the specified string.</returns>
		// Token: 0x060040E4 RID: 16612 RVA: 0x000D4335 File Offset: 0x000D2535
		public static Unit Parse(string s, CultureInfo culture)
		{
			return new Unit(s, culture);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> from the specified double-precision floating-point number.</summary>
		/// <param name="n">A double-precision floating-point number that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> that represents the length specified by the double-precision floating-point number.</returns>
		// Token: 0x060040E5 RID: 16613 RVA: 0x000D433E File Offset: 0x000D253E
		public static Unit Percentage(double n)
		{
			return new Unit(n, UnitType.Percentage);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Pixel" /> from the specified 32-bit signed integer.</summary>
		/// <param name="n">A 32-bit signed integer that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Pixel" /> that represents the length specified by the <paramref name="n" /> parameter.</returns>
		// Token: 0x060040E6 RID: 16614 RVA: 0x000D4347 File Offset: 0x000D2547
		public static Unit Pixel(int n)
		{
			return new Unit(n);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Point" /> from the specified 32-bit signed integer.</summary>
		/// <param name="n">A 32-bit signed integer that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Point" /> that represents the length specified by the 32-bit signed integer.</returns>
		// Token: 0x060040E7 RID: 16615 RVA: 0x000D434F File Offset: 0x000D254F
		public static Unit Point(int n)
		{
			return new Unit((double)n, UnitType.Point);
		}

		/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.Unit" /> to a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents this <see cref="T:System.Web.UI.WebControls.Unit" />.</returns>
		// Token: 0x060040E8 RID: 16616 RVA: 0x000D4359 File Offset: 0x000D2559
		public override string ToString()
		{
			return this.ToString(CultureInfo.CurrentCulture);
		}

		/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.Unit" /> to a string equivalent in the specified culture.</summary>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that represents the culture. </param>
		/// <returns>A <see cref="T:System.String" /> represents this <see cref="T:System.Web.UI.WebControls.Unit" /> in the culture specified by <paramref name="culture" />.</returns>
		// Token: 0x060040E9 RID: 16617 RVA: 0x000D4366 File Offset: 0x000D2566
		public string ToString(CultureInfo culture)
		{
			return this.ToString(culture);
		}

		/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.Unit" /> to a string equivalent using the specified format provider.</summary>
		/// <param name="formatProvider">An <see cref="T:System.IFormatProvider" /> interface implementation that supplies culture-specific formatting information.</param>
		/// <returns>A <see cref="T:System.String" /> representing this <see cref="T:System.Web.UI.WebControls.Unit" /> in the format specified by <paramref name="formatProvider" />.</returns>
		// Token: 0x060040EA RID: 16618 RVA: 0x000D4370 File Offset: 0x000D2570
		public string ToString(IFormatProvider formatProvider)
		{
			if (this.IsEmpty)
			{
				return string.Empty;
			}
			string text;
			if (this.type == UnitType.Pixel)
			{
				text = ((int)this.value).ToString(formatProvider);
			}
			else
			{
				text = ((float)this.value).ToString(formatProvider);
			}
			return text + Unit.GetStringFromType(this.type);
		}

		/// <summary>Implicitly creates a <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Pixel" /> from the specified 32-bit unsigned integer.</summary>
		/// <param name="n">A 32-bit signed integer that represents the length of the <see cref="T:System.Web.UI.WebControls.Unit" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> of type <see cref="F:System.Web.UI.WebControls.UnitType.Pixel" /> that represents the 32-bit unsigned integer specified by the <paramref name="n" /> parameter.</returns>
		// Token: 0x060040EB RID: 16619 RVA: 0x000D43C9 File Offset: 0x000D25C9
		public static implicit operator Unit(int n)
		{
			return Unit.Pixel(n);
		}

		/// <summary>Represents an empty <see cref="T:System.Web.UI.WebControls.Unit" />. This field is read-only.</summary>
		// Token: 0x040024D3 RID: 9427
		public static readonly Unit Empty;

		// Token: 0x040024D4 RID: 9428
		internal const int MaxValue = 32767;

		// Token: 0x040024D5 RID: 9429
		internal const int MinValue = -32768;

		// Token: 0x040024D6 RID: 9430
		private readonly UnitType type;

		// Token: 0x040024D7 RID: 9431
		private readonly double value;
	}
}
