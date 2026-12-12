using System;
using System.Data.Common;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Used to mark a type definition in an assembly as a user-defined type (UDT) in SQL Server. The properties on the attribute reflect the physical characteristics used when the type is registered with SQL Server. This class cannot be inherited.</summary>
	// Token: 0x02000074 RID: 116
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
	public sealed class SqlUserDefinedTypeAttribute : Attribute
	{
		/// <summary>A required attribute on a user-defined type (UDT), used to confirm that the given type is a UDT and to indicate the storage format of the UDT.</summary>
		/// <param name="format">One of the <see cref="T:Microsoft.SqlServer.Server.Format" /> values representing the serialization format of the type.</param>
		// Token: 0x06000561 RID: 1377 RVA: 0x00047A10 File Offset: 0x00046E10
		public SqlUserDefinedTypeAttribute(Format format)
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

		/// <summary>The maximum size of the instance, in bytes.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value representing the maximum size of the instance.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00047A48 File Offset: 0x00046E48
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00047A5C File Offset: 0x00046E5C
		public int MaxByteSize
		{
			get
			{
				return this.m_MaxByteSize;
			}
			set
			{
				if (value < -1)
				{
					throw ADP.ArgumentOutOfRange("MaxByteSize");
				}
				this.m_MaxByteSize = value;
			}
		}

		/// <summary>Indicates whether all instances of this user-defined type are the same length.</summary>
		/// <returns>
		///   <see langword="true" /> if all instances of this type are the same length; otherwise <see langword="false" />.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00047A80 File Offset: 0x00046E80
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00047A94 File Offset: 0x00046E94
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

		/// <summary>Indicates whether the user-defined type is byte ordered.</summary>
		/// <returns>
		///   <see langword="true" /> if the user-defined type is byte ordered; otherwise <see langword="false" />.</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00047AA8 File Offset: 0x00046EA8
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00047ABC File Offset: 0x00046EBC
		public bool IsByteOrdered
		{
			get
			{
				return this.m_IsByteOrdered;
			}
			set
			{
				this.m_IsByteOrdered = value;
			}
		}

		/// <summary>The serialization format as a <see cref="T:Microsoft.SqlServer.Server.Format" />.</summary>
		/// <returns>A <see cref="T:Microsoft.SqlServer.Server.Format" /> value representing the serialization format.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00047AD0 File Offset: 0x00046ED0
		public Format Format
		{
			get
			{
				return this.m_format;
			}
		}

		/// <summary>The name of the method used to validate instances of the user-defined type.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the name of the method used to validate instances of the user-defined type.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00047AE4 File Offset: 0x00046EE4
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00047AF8 File Offset: 0x00046EF8
		public string ValidationMethodName
		{
			get
			{
				return this.m_ValidationMethodName;
			}
			set
			{
				this.m_ValidationMethodName = value;
			}
		}

		/// <summary>The SQL Server name of the user-defined type.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the SQL Server name of the user-defined type.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00047B0C File Offset: 0x00046F0C
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00047B20 File Offset: 0x00046F20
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

		// Token: 0x040001FD RID: 509
		private int m_MaxByteSize;

		// Token: 0x040001FE RID: 510
		private bool m_IsFixedLength;

		// Token: 0x040001FF RID: 511
		private bool m_IsByteOrdered;

		// Token: 0x04000200 RID: 512
		private Format m_format;

		// Token: 0x04000201 RID: 513
		private string m_fName;

		// Token: 0x04000202 RID: 514
		internal const int YukonMaxByteSizeValue = 8000;

		// Token: 0x04000203 RID: 515
		private string m_ValidationMethodName;
	}
}
