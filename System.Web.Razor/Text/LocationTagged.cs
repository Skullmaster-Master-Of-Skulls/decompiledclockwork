using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Text
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a location tagged.</summary>
	/// <typeparam name="T">The type of the location tagged.</typeparam>
	// Token: 0x02000061 RID: 97
	[DebuggerDisplay("({Location})\"{Value}\"")]
	public class LocationTagged<T> : IFormattable
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x00011FD8 File Offset: 0x000101D8
		private LocationTagged()
		{
			this.Location = SourceLocation.Undefined;
			this.Value = default(T);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Text.LocationTagged`1" /> class.</summary>
		/// <param name="value">The value of the source.</param>
		/// <param name="offset">The offset.</param>
		/// <param name="line">The line.</param>
		/// <param name="col">The column location of the source.</param>
		// Token: 0x06000480 RID: 1152 RVA: 0x00012005 File Offset: 0x00010205
		public LocationTagged(T value, int offset, int line, int col)
			: this(value, new SourceLocation(offset, line, col))
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Text.LocationTagged`1" /> class.</summary>
		/// <param name="value">The value of the source.</param>
		/// <param name="location">The location of the source.</param>
		// Token: 0x06000481 RID: 1153 RVA: 0x00012017 File Offset: 0x00010217
		public LocationTagged(T value, SourceLocation location)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Location = location;
			this.Value = value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the location of the source.</summary>
		/// <returns>The location of the source.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00012040 File Offset: 0x00010240
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00012048 File Offset: 0x00010248
		public SourceLocation Location { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the value of the source.</summary>
		/// <returns>The value of the source.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00012051 File Offset: 0x00010251
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00012059 File Offset: 0x00010259
		public T Value { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare to.</param>
		// Token: 0x06000486 RID: 1158 RVA: 0x00012064 File Offset: 0x00010264
		public override bool Equals(object obj)
		{
			LocationTagged<T> locationTagged = obj as LocationTagged<T>;
			return locationTagged != null && object.Equals(locationTagged.Location, this.Location) && object.Equals(locationTagged.Value, this.Value);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns the hash code for the current instance.</summary>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x06000487 RID: 1159 RVA: 0x000120BB File Offset: 0x000102BB
		public override int GetHashCode()
		{
			return HashCodeCombiner.Start().Add(this.Location).Add(this.Value)
				.CombinedHash;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a string representation of the current instance.</summary>
		/// <returns>The string that represents the current instance.</returns>
		// Token: 0x06000488 RID: 1160 RVA: 0x000120E8 File Offset: 0x000102E8
		public override string ToString()
		{
			T value = this.Value;
			return value.ToString();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a string representation of the current instance.</summary>
		/// <returns>A string that represents the current instance.</returns>
		/// <param name="format">The format.</param>
		/// <param name="formatProvider">The format provider.</param>
		// Token: 0x06000489 RID: 1161 RVA: 0x0001210C File Offset: 0x0001030C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			if (string.IsNullOrEmpty(format))
			{
				format = "P";
			}
			if (formatProvider == null)
			{
				formatProvider = CultureInfo.CurrentCulture;
			}
			string text;
			if ((text = format.ToUpperInvariant()) != null && text == "F")
			{
				return string.Format(formatProvider, "{0}@{1}", new object[] { this.Value, this.Location });
			}
			T value = this.Value;
			return value.ToString();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Converts the specified value to a <see cref="T:System.Web.Razor.Text.LocationTagged`1" /> object.</summary>
		/// <returns>true if successfully converted; otherwise, false.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x0600048A RID: 1162 RVA: 0x0001218D File Offset: 0x0001038D
		public static implicit operator T(LocationTagged<T> value)
		{
			return value.Value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the two <see cref="T:System.Web.Razor.Text.LocationTagged{`0}" /> object are equal.</summary>
		/// <returns>true if the two object are equal; otherwise, false.</returns>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		// Token: 0x0600048B RID: 1163 RVA: 0x00012195 File Offset: 0x00010395
		public static bool operator ==(LocationTagged<T> left, LocationTagged<T> right)
		{
			return object.Equals(left, right);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the two <see cref="T:System.Web.Razor.Text.LocationTagged{`0}" /> object are not equal.</summary>
		/// <returns>true if the two object are not equal; otherwise, false.</returns>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second objet to compare.</param>
		// Token: 0x0600048C RID: 1164 RVA: 0x0001219E File Offset: 0x0001039E
		public static bool operator !=(LocationTagged<T> left, LocationTagged<T> right)
		{
			return !object.Equals(left, right);
		}
	}
}
