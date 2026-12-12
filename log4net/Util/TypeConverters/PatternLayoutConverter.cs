using System;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	/// <summary>
	/// Supports conversion from string to <see cref="T:log4net.Layout.PatternLayout" /> type.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Supports conversion from string to <see cref="T:log4net.Layout.PatternLayout" /> type.
	/// </para>
	/// <para>
	/// The string is used as the <see cref="P:log4net.Layout.PatternLayout.ConversionPattern" /> 
	/// of the <see cref="T:log4net.Layout.PatternLayout" />.
	/// </para>
	/// </remarks>
	/// <seealso cref="T:log4net.Util.TypeConverters.ConverterRegistry" />
	/// <seealso cref="T:log4net.Util.TypeConverters.IConvertFrom" />
	/// <seealso cref="T:log4net.Util.TypeConverters.IConvertTo" />
	/// <author>Nicko Cadell</author>
	// Token: 0x020000EB RID: 235
	internal class PatternLayoutConverter : IConvertFrom
	{
		/// <summary>
		/// Can the source type be converted to the type supported by this object
		/// </summary>
		/// <param name="sourceType">the type to convert</param>
		/// <returns>true if the conversion is possible</returns>
		/// <remarks>
		/// <para>
		/// Returns <c>true</c> if the <paramref name="sourceType" /> is
		/// the <see cref="T:System.String" /> type.
		/// </para>
		/// </remarks>
		// Token: 0x060006A3 RID: 1699 RVA: 0x0001544F File Offset: 0x0001364F
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		/// <summary>
		/// Overrides the ConvertFrom method of IConvertFrom.
		/// </summary>
		/// <param name="source">the object to convert to a PatternLayout</param>
		/// <returns>the PatternLayout</returns>
		/// <remarks>
		/// <para>
		/// Creates and returns a new <see cref="T:log4net.Layout.PatternLayout" /> using
		/// the <paramref name="source" /> <see cref="T:System.String" /> as the
		/// <see cref="P:log4net.Layout.PatternLayout.ConversionPattern" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:log4net.Util.TypeConverters.ConversionNotSupportedException">
		/// The <paramref name="source" /> object cannot be converted to the
		/// target type. To check for this condition use the <see cref="M:log4net.Util.TypeConverters.PatternLayoutConverter.CanConvertFrom(System.Type)" />
		/// method.
		/// </exception>
		// Token: 0x060006A4 RID: 1700 RVA: 0x00015464 File Offset: 0x00013664
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternLayout(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternLayout), source);
		}
	}
}
