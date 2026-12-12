using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the size of a font.</summary>
	// Token: 0x020003FA RID: 1018
	[TypeConverter(typeof(FontUnitConverter))]
	[Serializable]
	public struct FontUnit
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified <see cref="T:System.Web.UI.WebControls.FontSize" />.</summary>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.FontSize" /> values. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified font size is not one of the <see cref="T:System.Web.UI.WebControls.FontSize" /> values. </exception>
		// Token: 0x06003108 RID: 12552 RVA: 0x0009F9EF File Offset: 0x0009DBEF
		public FontUnit(FontSize type)
		{
			if (type < FontSize.NotSet || type > FontSize.XXLarge)
			{
				throw new ArgumentOutOfRangeException("type");
			}
			this.type = type;
			if (this.type == FontSize.AsUnit)
			{
				this.value = Unit.Point(10);
				return;
			}
			this.value = Unit.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified <see cref="T:System.Web.UI.WebControls.Unit" />.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.Unit" /> that specifies the font size. </param>
		// Token: 0x06003109 RID: 12553 RVA: 0x0009FA2E File Offset: 0x0009DC2E
		public FontUnit(Unit value)
		{
			this.type = FontSize.NotSet;
			if (!value.IsEmpty)
			{
				this.type = FontSize.AsUnit;
				this.value = value;
				return;
			}
			this.value = Unit.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified font size.</summary>
		/// <param name="value">The size of the font. </param>
		// Token: 0x0600310A RID: 12554 RVA: 0x0009FA5A File Offset: 0x0009DC5A
		public FontUnit(int value)
		{
			this.type = FontSize.AsUnit;
			this.value = Unit.Point(value);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified font size in points.</summary>
		/// <param name="value">A <see cref="T:System.Double" /> that specifies the font size. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="value" /> is outside the valid range.</exception>
		// Token: 0x0600310B RID: 12555 RVA: 0x0009FA6F File Offset: 0x0009DC6F
		public FontUnit(double value)
		{
			this = new FontUnit(new Unit(value, UnitType.Point));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified font size and <see cref="T:System.Web.UI.WebControls.UnitType" /> value.</summary>
		/// <param name="value">A <see cref="T:System.Double" /> that specifies the font size. </param>
		/// <param name="type">A <see cref="T:System.Web.UI.WebControls.UnitType" /> to specify the units of the size.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="value" /> is outside the valid range.</exception>
		// Token: 0x0600310C RID: 12556 RVA: 0x0009FA7E File Offset: 0x0009DC7E
		public FontUnit(double value, UnitType type)
		{
			this = new FontUnit(new Unit(value, type));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified string.</summary>
		/// <param name="value">A string to specify the font size.</param>
		// Token: 0x0600310D RID: 12557 RVA: 0x0009FA8D File Offset: 0x0009DC8D
		public FontUnit(string value)
		{
			this = new FontUnit(value, CultureInfo.CurrentCulture);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class with the specified string using the specified <see cref="T:System.Globalization.CultureInfo" /> object.</summary>
		/// <param name="value">A string to specify the font size.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> used to make string comparisons.</param>
		// Token: 0x0600310E RID: 12558 RVA: 0x0009FA9C File Offset: 0x0009DC9C
		public FontUnit(string value, CultureInfo culture)
		{
			this.type = FontSize.NotSet;
			this.value = Unit.Empty;
			if (!string.IsNullOrEmpty(value))
			{
				char c = char.ToLower(value[0], CultureInfo.InvariantCulture);
				if (c == 'x')
				{
					if (string.Equals(value, "xx-small", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "xxsmall", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.XXSmall;
						return;
					}
					if (string.Equals(value, "x-small", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "xsmall", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.XSmall;
						return;
					}
					if (string.Equals(value, "x-large", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "xlarge", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.XLarge;
						return;
					}
					if (string.Equals(value, "xx-large", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "xxlarge", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.XXLarge;
						return;
					}
				}
				else if (c == 's')
				{
					if (string.Equals(value, "small", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.Small;
						return;
					}
					if (string.Equals(value, "smaller", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.Smaller;
						return;
					}
				}
				else if (c == 'l')
				{
					if (string.Equals(value, "large", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.Large;
						return;
					}
					if (string.Equals(value, "larger", StringComparison.OrdinalIgnoreCase))
					{
						this.type = FontSize.Larger;
						return;
					}
				}
				else if (c == 'm' && string.Equals(value, "medium", StringComparison.OrdinalIgnoreCase))
				{
					this.type = FontSize.Medium;
					return;
				}
				this.value = new Unit(value, culture, UnitType.Point);
				this.type = FontSize.AsUnit;
			}
		}

		/// <summary>Gets a value that indicates whether the font size has been set.</summary>
		/// <returns>
		///     <see langword="true" /> if the font size has not been set; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x0009FC07 File Offset: 0x0009DE07
		public bool IsEmpty
		{
			get
			{
				return this.type == FontSize.NotSet;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.FontSize" /> enumeration value that represents the font size.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.FontSize" /> values.</returns>
		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x0009FC12 File Offset: 0x0009DE12
		public FontSize Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the font size.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> object that specifies the font size.</returns>
		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x0009FC1A File Offset: 0x0009DE1A
		public Unit Unit
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that represents the hash code.</returns>
		// Token: 0x06003112 RID: 12562 RVA: 0x0009FC24 File Offset: 0x0009DE24
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.type.GetHashCode(), this.value.GetHashCode());
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equivalent to the instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class that this method is called from.</summary>
		/// <param name="obj">A <see cref="T:System.Object" /> that contains the object to compare to this instance. </param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Object" /> is equivalent to the instance of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> class that this method is called from; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003113 RID: 12563 RVA: 0x0009FC60 File Offset: 0x0009DE60
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is FontUnit))
			{
				return false;
			}
			FontUnit fontUnit = (FontUnit)obj;
			return fontUnit.type == this.type && fontUnit.value == this.value;
		}

		/// <summary>Compares two <see cref="T:System.Web.UI.WebControls.FontUnit" /> objects for equality.</summary>
		/// <param name="left">A <see cref="T:System.Web.UI.WebControls.FontUnit" /> on the left of the operator that contains font properties. </param>
		/// <param name="right">A <see cref="T:System.Web.UI.WebControls.FontUnit" /> on the right of the operator that contains font properties. </param>
		/// <returns>
		///     <see langword="true" /> if both <see cref="T:System.Web.UI.WebControls.FontUnit" /> objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003114 RID: 12564 RVA: 0x0009FCA5 File Offset: 0x0009DEA5
		public static bool operator ==(FontUnit left, FontUnit right)
		{
			return left.type == right.type && left.value == right.value;
		}

		/// <summary>Compares two <see cref="T:System.Web.UI.WebControls.FontUnit" /> objects for inequality.</summary>
		/// <param name="left">A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that contains font properties on the left of the operator. </param>
		/// <param name="right">A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that contains font properties on the right of the operator. </param>
		/// <returns>
		///     <see langword="true" /> if both <see cref="T:System.Web.UI.WebControls.FontUnit" /> objects are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003115 RID: 12565 RVA: 0x0009FCC8 File Offset: 0x0009DEC8
		public static bool operator !=(FontUnit left, FontUnit right)
		{
			return left.type != right.type || left.value != right.value;
		}

		/// <summary>Converts the specified string to its <see cref="T:System.Web.UI.WebControls.FontUnit" /> equivalent.</summary>
		/// <param name="s">A string representation of one of the <see cref="T:System.Web.UI.WebControls.FontSize" /> values. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that represents the font size specified by the <paramref name="s" /> parameter.</returns>
		// Token: 0x06003116 RID: 12566 RVA: 0x0009FCEB File Offset: 0x0009DEEB
		public static FontUnit Parse(string s)
		{
			return new FontUnit(s, CultureInfo.InvariantCulture);
		}

		/// <summary>Converts the specified string to its <see cref="T:System.Web.UI.WebControls.FontUnit" /> equivalent in the specified culture.</summary>
		/// <param name="s">A string representation of one of the <see cref="T:System.Web.UI.WebControls.FontSize" /> values. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that represents the culture of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> object. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that represents the font size specified by the <paramref name="s" /> parameter in the culture specified by the <paramref name="culture" /> parameter.</returns>
		// Token: 0x06003117 RID: 12567 RVA: 0x0009FCF8 File Offset: 0x0009DEF8
		public static FontUnit Parse(string s, CultureInfo culture)
		{
			return new FontUnit(s, culture);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.FontUnit" /> of type <see cref="T:System.Drawing.Point" /> from an integer value.</summary>
		/// <param name="n">An integer representing the <see cref="T:System.Drawing.Point" /> value to convert to a <see cref="T:System.Web.UI.WebControls.FontUnit" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that represents the font size specified by the <paramref name="n" /> parameter.</returns>
		// Token: 0x06003118 RID: 12568 RVA: 0x0009FD01 File Offset: 0x0009DF01
		public static FontUnit Point(int n)
		{
			return new FontUnit(n);
		}

		/// <summary>Converts the <see cref="T:System.Web.UI.WebControls.FontUnit" /> object to the default string representation.</summary>
		/// <returns>The string representation of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> object.</returns>
		// Token: 0x06003119 RID: 12569 RVA: 0x0009FD09 File Offset: 0x0009DF09
		public override string ToString()
		{
			return this.ToString(CultureInfo.CurrentCulture);
		}

		/// <summary>Converts the <see cref="T:System.Web.UI.WebControls.FontUnit" /> object to a string representation, using the specified <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that contains the culture to represent the <see cref="T:System.Web.UI.WebControls.FontUnit" />. </param>
		/// <returns>The string representation of the <see cref="T:System.Web.UI.WebControls.FontUnit" /> object in the specified culture.</returns>
		// Token: 0x0600311A RID: 12570 RVA: 0x0009FD16 File Offset: 0x0009DF16
		public string ToString(CultureInfo culture)
		{
			return this.ToString(culture);
		}

		/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object to a string equivalent using the specified format provider.</summary>
		/// <param name="formatProvider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information, which is used if the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property is set to the <see cref="F:System.Web.UI.WebControls.FontSize.AsUnit" /> value; otherwise, it is ignored.</param>
		/// <returns>A string that represents this <see cref="T:System.Web.UI.WebControls.FontUnit" />, with any numeric unit value in the format specified by <paramref name="formatProvider" />.</returns>
		// Token: 0x0600311B RID: 12571 RVA: 0x0009FD20 File Offset: 0x0009DF20
		public string ToString(IFormatProvider formatProvider)
		{
			string empty = string.Empty;
			if (this.IsEmpty)
			{
				return empty;
			}
			FontSize fontSize = this.type;
			switch (fontSize)
			{
			case FontSize.AsUnit:
				return this.value.ToString(formatProvider);
			case FontSize.Smaller:
			case FontSize.Larger:
				break;
			case FontSize.XXSmall:
				return "XX-Small";
			case FontSize.XSmall:
				return "X-Small";
			default:
				if (fontSize == FontSize.XLarge)
				{
					return "X-Large";
				}
				if (fontSize == FontSize.XXLarge)
				{
					return "XX-Large";
				}
				break;
			}
			return PropertyConverter.EnumToString(typeof(FontSize), this.type);
		}

		/// <summary>Implicitly creates a <see cref="T:System.Web.UI.WebControls.FontUnit" /> of type <see cref="T:System.Drawing.Point" /> from an integer value.</summary>
		/// <param name="n">An integer representing the <see cref="T:System.Drawing.Point" /> value to convert into a <see cref="T:System.Web.UI.WebControls.FontUnit" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontUnit" /> of type <see cref="T:System.Drawing.Point" /> that represents the font size specified the <paramref name="n" /> parameter.</returns>
		// Token: 0x0600311C RID: 12572 RVA: 0x0009FDBA File Offset: 0x0009DFBA
		public static implicit operator FontUnit(int n)
		{
			return FontUnit.Point(n);
		}

		/// <summary>Represents an empty <see cref="T:System.Web.UI.WebControls.FontUnit" /> object.</summary>
		// Token: 0x040020AB RID: 8363
		public static readonly FontUnit Empty = default(FontUnit);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.Smaller" />.</summary>
		// Token: 0x040020AC RID: 8364
		public static readonly FontUnit Smaller = new FontUnit(FontSize.Smaller);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.Larger" />.</summary>
		// Token: 0x040020AD RID: 8365
		public static readonly FontUnit Larger = new FontUnit(FontSize.Larger);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.XXSmall" />.</summary>
		// Token: 0x040020AE RID: 8366
		public static readonly FontUnit XXSmall = new FontUnit(FontSize.XXSmall);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.XSmall" />.</summary>
		// Token: 0x040020AF RID: 8367
		public static readonly FontUnit XSmall = new FontUnit(FontSize.XSmall);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.Small" />.</summary>
		// Token: 0x040020B0 RID: 8368
		public static readonly FontUnit Small = new FontUnit(FontSize.Small);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.Medium" />.</summary>
		// Token: 0x040020B1 RID: 8369
		public static readonly FontUnit Medium = new FontUnit(FontSize.Medium);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.Large" />.</summary>
		// Token: 0x040020B2 RID: 8370
		public static readonly FontUnit Large = new FontUnit(FontSize.Large);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.XLarge" />.</summary>
		// Token: 0x040020B3 RID: 8371
		public static readonly FontUnit XLarge = new FontUnit(FontSize.XLarge);

		/// <summary>Represents a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object with the <see cref="P:System.Web.UI.WebControls.FontUnit.Type" /> property set to <see langword="FontSize.XXLarge" />.</summary>
		// Token: 0x040020B4 RID: 8372
		public static readonly FontUnit XXLarge = new FontUnit(FontSize.XXLarge);

		// Token: 0x040020B5 RID: 8373
		private readonly FontSize type;

		// Token: 0x040020B6 RID: 8374
		private readonly Unit value;
	}
}
