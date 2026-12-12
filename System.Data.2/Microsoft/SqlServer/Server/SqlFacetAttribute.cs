using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Annotates the returned result of a user-defined type (UDT) with additional information that can be used in Transact-SQL.</summary>
	// Token: 0x02000057 RID: 87
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false, Inherited = false)]
	public class SqlFacetAttribute : Attribute
	{
		/// <summary>Indicates whether the return type of the user-defined type is of a fixed length.</summary>
		/// <returns>
		///   <see langword="true" /> if the return type is of a fixed length; otherwise <see langword="false" />.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000439AC File Offset: 0x00042DAC
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000439C0 File Offset: 0x00042DC0
		public bool IsFixedLength
		{
			get
			{
				return this.m_IsFixedLength;
			}
			set
			{
				this.m_IsFixedLength = value;
			}
		}

		/// <summary>The maximum size, in logical units, of the underlying field type of the user-defined type.</summary>
		/// <returns>An <see cref="T:System.Int32" /> representing the maximum size, in logical units, of the underlying field type.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000439D4 File Offset: 0x00042DD4
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000439E8 File Offset: 0x00042DE8
		public int MaxSize
		{
			get
			{
				return this.m_MaxSize;
			}
			set
			{
				this.m_MaxSize = value;
			}
		}

		/// <summary>The precision of the return type of the user-defined type.</summary>
		/// <returns>An <see cref="T:System.Int32" /> representing the precision of the return type.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000439FC File Offset: 0x00042DFC
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00043A10 File Offset: 0x00042E10
		public int Precision
		{
			get
			{
				return this.m_Precision;
			}
			set
			{
				this.m_Precision = value;
			}
		}

		/// <summary>The scale of the return type of the user-defined type.</summary>
		/// <returns>An <see cref="T:System.Int32" /> representing the scale of the return type.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00043A24 File Offset: 0x00042E24
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00043A38 File Offset: 0x00042E38
		public int Scale
		{
			get
			{
				return this.m_Scale;
			}
			set
			{
				this.m_Scale = value;
			}
		}

		/// <summary>Indicates whether the return type of the user-defined type can be <see langword="null" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the return type of the user-defined type can be <see langword="null" />; otherwise <see langword="false" />.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00043A4C File Offset: 0x00042E4C
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00043A60 File Offset: 0x00042E60
		public bool IsNullable
		{
			get
			{
				return this.m_IsNullable;
			}
			set
			{
				this.m_IsNullable = value;
			}
		}

		// Token: 0x040001A3 RID: 419
		private bool m_IsFixedLength;

		// Token: 0x040001A4 RID: 420
		private int m_MaxSize;

		// Token: 0x040001A5 RID: 421
		private int m_Scale;

		// Token: 0x040001A6 RID: 422
		private int m_Precision;

		// Token: 0x040001A7 RID: 423
		private bool m_IsNullable;
	}
}
