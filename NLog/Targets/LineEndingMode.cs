using System;
using System.ComponentModel;
using System.Globalization;
using JetBrains.Annotations;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Line ending mode.
	/// </summary>
	// Token: 0x0200015F RID: 351
	[TypeConverter(typeof(LineEndingMode.LineEndingModeConverter))]
	public sealed class LineEndingMode
	{
		/// <summary>
		/// Gets the name of the LineEndingMode instance.
		/// </summary>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0001F855 File Offset: 0x0001DA55
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the new line characters (value) of the LineEndingMode instance.  
		/// </summary>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0001F85D File Offset: 0x0001DA5D
		public string NewLineCharacters
		{
			get
			{
				return this.newLineCharacters;
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0001F865 File Offset: 0x0001DA65
		private LineEndingMode()
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:NLog.LogLevel" />.
		/// </summary>
		/// <param name="name">The mode name.</param>
		/// <param name="newLineCharacters">The new line characters to be used.</param>
		// Token: 0x06000D2B RID: 3371 RVA: 0x0001F86D File Offset: 0x0001DA6D
		private LineEndingMode(string name, string newLineCharacters)
		{
			this.name = name;
			this.newLineCharacters = newLineCharacters;
		}

		/// <summary>
		///  Returns the <see cref="T:NLog.Targets.LineEndingMode" /> that corresponds to the supplied <paramref name="name" />.
		/// </summary>
		/// <param name="name">
		///  The textual representation of the line ending mode, such as CRLF, LF, Default etc.
		///  Name is not case sensitive.
		/// </param>
		/// <returns>The <see cref="T:NLog.Targets.LineEndingMode" /> value, that corresponds to the <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">There is no line ending mode with the specified name.</exception>
		// Token: 0x06000D2C RID: 3372 RVA: 0x0001F884 File Offset: 0x0001DA84
		public static LineEndingMode FromString([NotNull] string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Equals(LineEndingMode.CRLF.Name, StringComparison.OrdinalIgnoreCase))
			{
				return LineEndingMode.CRLF;
			}
			if (name.Equals(LineEndingMode.LF.Name, StringComparison.OrdinalIgnoreCase))
			{
				return LineEndingMode.LF;
			}
			if (name.Equals(LineEndingMode.CR.Name, StringComparison.OrdinalIgnoreCase))
			{
				return LineEndingMode.CR;
			}
			if (name.Equals(LineEndingMode.Default.Name, StringComparison.OrdinalIgnoreCase))
			{
				return LineEndingMode.Default;
			}
			if (name.Equals(LineEndingMode.None.Name, StringComparison.OrdinalIgnoreCase))
			{
				return LineEndingMode.None;
			}
			throw new ArgumentOutOfRangeException("name", name, "LineEndingMode is out of range");
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.Targets.LineEndingMode" /> objects and returns a 
		/// value indicating whether the first one is equal to the second one.
		/// </summary>
		/// <param name="mode1">The first level.</param>
		/// <param name="mode2">The second level.</param>
		/// <returns>The value of <c>mode1.NewLineCharacters == mode2.NewLineCharacters</c>.</returns>
		// Token: 0x06000D2D RID: 3373 RVA: 0x0001F92C File Offset: 0x0001DB2C
		public static bool operator ==(LineEndingMode mode1, LineEndingMode mode2)
		{
			if (object.ReferenceEquals(mode1, null))
			{
				return object.ReferenceEquals(mode2, null);
			}
			return !object.ReferenceEquals(mode2, null) && mode1.NewLineCharacters == mode2.NewLineCharacters;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.Targets.LineEndingMode" /> objects and returns a 
		/// value indicating whether the first one is not equal to the second one.
		/// </summary>
		/// <param name="mode1">The first mode</param>
		/// <param name="mode2">The second mode</param>
		/// <returns>The value of <c>mode1.NewLineCharacters != mode2.NewLineCharacters</c>.</returns>
		// Token: 0x06000D2E RID: 3374 RVA: 0x0001F95B File Offset: 0x0001DB5B
		public static bool operator !=(LineEndingMode mode1, LineEndingMode mode2)
		{
			if (object.ReferenceEquals(mode1, null))
			{
				return !object.ReferenceEquals(mode2, null);
			}
			return object.ReferenceEquals(mode2, null) || mode1.NewLineCharacters != mode2.NewLineCharacters;
		}

		/// <summary>
		/// Returns a string representation of the log level.
		/// </summary>
		/// <returns>Log level name.</returns>
		// Token: 0x06000D2F RID: 3375 RVA: 0x0001F98D File Offset: 0x0001DB8D
		public override string ToString()
		{
			return this.Name;
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns>
		/// A hash code for this instance, suitable for use in hashing algorithms 
		/// and data structures like a hash table. 
		/// </returns>
		// Token: 0x06000D30 RID: 3376 RVA: 0x0001F995 File Offset: 0x0001DB95
		public override int GetHashCode()
		{
			return this.NewLineCharacters.GetHashCode();
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is 
		/// equal to this instance.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with 
		/// this instance.</param>
		/// <returns>
		/// Value of <c>true</c> if the specified <see cref="T:System.Object" /> 
		/// is equal to this instance; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">
		/// The <paramref name="obj" /> parameter is null.
		/// </exception>
		// Token: 0x06000D31 RID: 3377 RVA: 0x0001F9A4 File Offset: 0x0001DBA4
		public override bool Equals(object obj)
		{
			LineEndingMode lineEndingMode = obj as LineEndingMode;
			return lineEndingMode != null && this.NewLineCharacters == lineEndingMode.NewLineCharacters;
		}

		/// <summary>
		/// Insert platform-dependent end-of-line sequence after each line.
		/// </summary>
		// Token: 0x04000381 RID: 897
		public static readonly LineEndingMode Default = new LineEndingMode("Default", EnvironmentHelper.NewLine);

		/// <summary>
		/// Insert CR LF sequence (ASCII 13, ASCII 10) after each line.
		/// </summary>
		// Token: 0x04000382 RID: 898
		public static readonly LineEndingMode CRLF = new LineEndingMode("CRLF", "\r\n");

		/// <summary>
		/// Insert CR character (ASCII 13) after each line.
		/// </summary>
		// Token: 0x04000383 RID: 899
		public static readonly LineEndingMode CR = new LineEndingMode("CR", "\r");

		/// <summary>
		/// Insert LF character (ASCII 10) after each line.
		/// </summary>
		// Token: 0x04000384 RID: 900
		public static readonly LineEndingMode LF = new LineEndingMode("LF", "\n");

		/// <summary>
		/// Do not insert any line ending.
		/// </summary>
		// Token: 0x04000385 RID: 901
		public static readonly LineEndingMode None = new LineEndingMode("None", string.Empty);

		// Token: 0x04000386 RID: 902
		private readonly string name;

		// Token: 0x04000387 RID: 903
		private readonly string newLineCharacters;

		/// <summary>
		/// Provides a type converter to convert <see cref="T:NLog.Targets.LineEndingMode" /> objects to and from other representations.
		/// </summary>
		// Token: 0x02000160 RID: 352
		public class LineEndingModeConverter : TypeConverter
		{
			/// <summary>
			/// Returns whether this converter can convert an object of the given type to the type of this converter, using the specified context.
			/// </summary>
			/// <returns>
			/// true if this converter can perform the conversion; otherwise, false.
			/// </returns>
			/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param><param name="sourceType">A <see cref="T:System.Type" /> that represents the type you want to convert from. </param>
			// Token: 0x06000D33 RID: 3379 RVA: 0x0001FA41 File Offset: 0x0001DC41
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			/// <summary>
			/// Converts the given object to the type of this converter, using the specified context and culture information.
			/// </summary>
			/// <returns>
			/// An <see cref="T:System.Object" /> that represents the converted value.
			/// </returns>
			/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param><param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use as the current culture. </param><param name="value">The <see cref="T:System.Object" /> to convert. </param><exception cref="T:System.NotSupportedException">The conversion cannot be performed. </exception>
			// Token: 0x06000D34 RID: 3380 RVA: 0x0001FA60 File Offset: 0x0001DC60
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text == null)
				{
					return base.ConvertFrom(context, culture, value);
				}
				return LineEndingMode.FromString(text);
			}
		}
	}
}
