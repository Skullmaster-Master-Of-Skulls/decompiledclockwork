using System;

namespace log4net.Util.TypeConverters
{
	/// <summary>
	/// Attribute used to associate a type converter
	/// </summary>
	/// <remarks>
	/// <para>
	/// Class and Interface level attribute that specifies a type converter
	/// to use with the associated type.
	/// </para>
	/// <para>
	/// To associate a type converter with a target type apply a
	/// <c>TypeConverterAttribute</c> to the target type. Specify the
	/// type of the type converter on the attribute.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000EE RID: 238
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class TypeConverterAttribute : Attribute
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor
		/// </para>
		/// </remarks>
		// Token: 0x060006AE RID: 1710 RVA: 0x0001556C File Offset: 0x0001376C
		public TypeConverterAttribute()
		{
		}

		/// <summary>
		/// Create a new type converter attribute for the specified type name
		/// </summary>
		/// <param name="typeName">The string type name of the type converter</param>
		/// <remarks>
		/// <para>
		/// The type specified must implement the <see cref="T:log4net.Util.TypeConverters.IConvertFrom" /> 
		/// or the <see cref="T:log4net.Util.TypeConverters.IConvertTo" /> interfaces.
		/// </para>
		/// </remarks>
		// Token: 0x060006AF RID: 1711 RVA: 0x00015574 File Offset: 0x00013774
		public TypeConverterAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		/// <summary>
		/// Create a new type converter attribute for the specified type
		/// </summary>
		/// <param name="converterType">The type of the type converter</param>
		/// <remarks>
		/// <para>
		/// The type specified must implement the <see cref="T:log4net.Util.TypeConverters.IConvertFrom" /> 
		/// or the <see cref="T:log4net.Util.TypeConverters.IConvertTo" /> interfaces.
		/// </para>
		/// </remarks>
		// Token: 0x060006B0 RID: 1712 RVA: 0x00015583 File Offset: 0x00013783
		public TypeConverterAttribute(Type converterType)
		{
			this.m_typeName = SystemInfo.AssemblyQualifiedName(converterType);
		}

		/// <summary>
		/// The string type name of the type converter 
		/// </summary>
		/// <value>
		/// The string type name of the type converter 
		/// </value>
		/// <remarks>
		/// <para>
		/// The type specified must implement the <see cref="T:log4net.Util.TypeConverters.IConvertFrom" /> 
		/// or the <see cref="T:log4net.Util.TypeConverters.IConvertTo" /> interfaces.
		/// </para>
		/// </remarks>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00015597 File Offset: 0x00013797
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0001559F File Offset: 0x0001379F
		public string ConverterTypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		/// <summary>
		/// The string type name of the type converter
		/// </summary>
		// Token: 0x04000299 RID: 665
		private string m_typeName;
	}
}
