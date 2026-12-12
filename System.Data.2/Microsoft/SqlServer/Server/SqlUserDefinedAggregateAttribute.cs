using System;
using System.Data;
using System.Data.Common;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Indicates that the type should be registered as a user-defined aggregate. The properties on the attribute reflect the physical attributes used when the type is registered with SQL Server. This class cannot be inherited.</summary>
	// Token: 0x02000072 RID: 114
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
	public sealed class SqlUserDefinedAggregateAttribute : Attribute
	{
		/// <summary>A required attribute on a user-defined aggregate, used to indicate that the given type is a user-defined aggregate and the storage format of the user-defined aggregate.</summary>
		/// <param name="format">One of the <see cref="T:Microsoft.SqlServer.Server.Format" /> values representing the serialization format of the aggregate.</param>
		// Token: 0x06000553 RID: 1363 RVA: 0x000478A4 File Offset: 0x00046CA4
		public SqlUserDefinedAggregateAttribute(Format format)
		{
			if (format == Format.Unknown)
			{
				throw ADP.NotSupportedUserDefinedTypeSerializationFormat(format, "format");
			}
			if (format - Format.Native > 1)
			{
				throw ADP.InvalidUserDefinedTypeSerializationFormat(format);
			}
			this.m_format = format;
		}

		/// <summary>The maximum size, in bytes, of the aggregate instance.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value representing the maximum size of the aggregate instance.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x000478E4 File Offset: 0x00046CE4
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x000478F8 File Offset: 0x00046CF8
		public int MaxByteSize
		{
			get
			{
				return this.m_MaxByteSize;
			}
			set
			{
				if (value < -1 || value > 8000)
				{
					throw ADP.ArgumentOutOfRange(Res.GetString("SQLUDT_MaxByteSizeValue"), "MaxByteSize", value);
				}
				this.m_MaxByteSize = value;
			}
		}

		/// <summary>Indicates whether the aggregate is invariant to duplicates.</summary>
		/// <returns>
		///   <see langword="true" /> if the aggregate is invariant to duplicates; otherwise <see langword="false" />.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00047934 File Offset: 0x00046D34
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00047948 File Offset: 0x00046D48
		public bool IsInvariantToDuplicates
		{
			get
			{
				return this.m_fInvariantToDup;
			}
			set
			{
				this.m_fInvariantToDup = value;
			}
		}

		/// <summary>Indicates whether the aggregate is invariant to nulls.</summary>
		/// <returns>
		///   <see langword="true" /> if the aggregate is invariant to nulls; otherwise <see langword="false" />.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0004795C File Offset: 0x00046D5C
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00047970 File Offset: 0x00046D70
		public bool IsInvariantToNulls
		{
			get
			{
				return this.m_fInvariantToNulls;
			}
			set
			{
				this.m_fInvariantToNulls = value;
			}
		}

		/// <summary>Indicates whether the aggregate is invariant to order.</summary>
		/// <returns>
		///   <see langword="true" /> if the aggregate is invariant to order; otherwise <see langword="false" />.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00047984 File Offset: 0x00046D84
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00047998 File Offset: 0x00046D98
		public bool IsInvariantToOrder
		{
			get
			{
				return this.m_fInvariantToOrder;
			}
			set
			{
				this.m_fInvariantToOrder = value;
			}
		}

		/// <summary>Indicates whether the aggregate returns <see langword="null" /> if no values have been accumulated.</summary>
		/// <returns>
		///   <see langword="true" /> if the aggregate returns <see langword="null" /> if no values have been accumulated; otherwise <see langword="false" />.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x000479AC File Offset: 0x00046DAC
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x000479C0 File Offset: 0x00046DC0
		public bool IsNullIfEmpty
		{
			get
			{
				return this.m_fNullIfEmpty;
			}
			set
			{
				this.m_fNullIfEmpty = value;
			}
		}

		/// <summary>The serialization format as a <see cref="T:Microsoft.SqlServer.Server.Format" />.</summary>
		/// <returns>A <see cref="T:Microsoft.SqlServer.Server.Format" /> representing the serialization format.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x000479D4 File Offset: 0x00046DD4
		public Format Format
		{
			get
			{
				return this.m_format;
			}
		}

		/// <summary>The name of the aggregate.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the name of the aggregate.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x000479E8 File Offset: 0x00046DE8
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x000479FC File Offset: 0x00046DFC
		public string Name
		{
			get
			{
				return this.m_fName;
			}
			set
			{
				this.m_fName = value;
			}
		}

		// Token: 0x040001F1 RID: 497
		private int m_MaxByteSize;

		// Token: 0x040001F2 RID: 498
		private bool m_fInvariantToDup;

		// Token: 0x040001F3 RID: 499
		private bool m_fInvariantToNulls;

		// Token: 0x040001F4 RID: 500
		private bool m_fInvariantToOrder = true;

		// Token: 0x040001F5 RID: 501
		private bool m_fNullIfEmpty;

		// Token: 0x040001F6 RID: 502
		private Format m_format;

		// Token: 0x040001F7 RID: 503
		private string m_fName;

		/// <summary>The maximum size, in bytes, required to store the state of this aggregate instance during computation.</summary>
		// Token: 0x040001F8 RID: 504
		public const int MaxByteSizeValue = 8000;
	}
}
