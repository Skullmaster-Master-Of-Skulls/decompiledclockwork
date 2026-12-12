using System;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	/// <summary>
	/// Type converter for the <see cref="T:log4net.Layout.IRawLayout" /> interface
	/// </summary>
	/// <remarks>
	/// <para>
	/// Used to convert objects to the <see cref="T:log4net.Layout.IRawLayout" /> interface.
	/// Supports converting from the <see cref="T:log4net.Layout.ILayout" /> interface to
	/// the <see cref="T:log4net.Layout.IRawLayout" /> interface using the <see cref="T:log4net.Layout.Layout2RawLayoutAdapter" />.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000AE RID: 174
	public class RawLayoutConverter : IConvertFrom
	{
		/// <summary>
		/// Can the sourceType be converted to an <see cref="T:log4net.Layout.IRawLayout" />
		/// </summary>
		/// <param name="sourceType">the source to be to be converted</param>
		/// <returns><c>true</c> if the source type can be converted to <see cref="T:log4net.Layout.IRawLayout" /></returns>
		/// <remarks>
		/// <para>
		/// Test if the <paramref name="sourceType" /> can be converted to a
		/// <see cref="T:log4net.Layout.IRawLayout" />. Only <see cref="T:log4net.Layout.ILayout" /> is supported
		/// as the <paramref name="sourceType" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000507 RID: 1287 RVA: 0x0000FF17 File Offset: 0x0000E117
		public bool CanConvertFrom(Type sourceType)
		{
			return typeof(ILayout).IsAssignableFrom(sourceType);
		}

		/// <summary>
		/// Convert the value to a <see cref="T:log4net.Layout.IRawLayout" /> object
		/// </summary>
		/// <param name="source">the value to convert</param>
		/// <returns>the <see cref="T:log4net.Layout.IRawLayout" /> object</returns>
		/// <remarks>
		/// <para>
		/// Convert the <paramref name="source" /> object to a 
		/// <see cref="T:log4net.Layout.IRawLayout" /> object. If the <paramref name="source" /> object
		/// is a <see cref="T:log4net.Layout.ILayout" /> then the <see cref="T:log4net.Layout.Layout2RawLayoutAdapter" />
		/// is used to adapt between the two interfaces, otherwise an
		/// exception is thrown.
		/// </para>
		/// </remarks>
		// Token: 0x06000508 RID: 1288 RVA: 0x0000FF2C File Offset: 0x0000E12C
		public object ConvertFrom(object source)
		{
			ILayout layout = source as ILayout;
			if (layout != null)
			{
				return new Layout2RawLayoutAdapter(layout);
			}
			throw ConversionNotSupportedException.Create(typeof(IRawLayout), source);
		}
	}
}
