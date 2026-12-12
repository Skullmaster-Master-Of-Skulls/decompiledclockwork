using System;

namespace System.ComponentModel
{
	/// <summary>Provides metadata for a property representing a data field. This class cannot be inherited.</summary>
	// Token: 0x02000533 RID: 1331
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class DataObjectFieldAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataObjectFieldAttribute" /> class and indicates whether the field is the primary key for the data row.</summary>
		/// <param name="primaryKey">
		///   <see langword="true" /> to indicate that the field is in the primary key of the data row; otherwise, <see langword="false" />.</param>
		// Token: 0x0600323D RID: 12861 RVA: 0x000E1019 File Offset: 0x000DF219
		public DataObjectFieldAttribute(bool primaryKey)
			: this(primaryKey, false, false, -1)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataObjectFieldAttribute" /> class and indicates whether the field is the primary key for the data row, and whether the field is a database identity field.</summary>
		/// <param name="primaryKey">
		///   <see langword="true" /> to indicate that the field is in the primary key of the data row; otherwise, <see langword="false" />.</param>
		/// <param name="isIdentity">
		///   <see langword="true" /> to indicate that the field is an identity field that uniquely identifies the data row; otherwise, <see langword="false" />.</param>
		// Token: 0x0600323E RID: 12862 RVA: 0x000E1025 File Offset: 0x000DF225
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity)
			: this(primaryKey, isIdentity, false, -1)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataObjectFieldAttribute" /> class and indicates whether the field is the primary key for the data row, whether the field is a database identity field, and whether the field can be null.</summary>
		/// <param name="primaryKey">
		///   <see langword="true" /> to indicate that the field is in the primary key of the data row; otherwise, <see langword="false" />.</param>
		/// <param name="isIdentity">
		///   <see langword="true" /> to indicate that the field is an identity field that uniquely identifies the data row; otherwise, <see langword="false" />.</param>
		/// <param name="isNullable">
		///   <see langword="true" /> to indicate that the field can be null in the data store; otherwise, <see langword="false" />.</param>
		// Token: 0x0600323F RID: 12863 RVA: 0x000E1031 File Offset: 0x000DF231
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable)
			: this(primaryKey, isIdentity, isNullable, -1)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataObjectFieldAttribute" /> class and indicates whether the field is the primary key for the data row, whether it is a database identity field, and whether it can be null and sets the length of the field.</summary>
		/// <param name="primaryKey">
		///   <see langword="true" /> to indicate that the field is in the primary key of the data row; otherwise, <see langword="false" />.</param>
		/// <param name="isIdentity">
		///   <see langword="true" /> to indicate that the field is an identity field that uniquely identifies the data row; otherwise, <see langword="false" />.</param>
		/// <param name="isNullable">
		///   <see langword="true" /> to indicate that the field can be null in the data store; otherwise, <see langword="false" />.</param>
		/// <param name="length">The length of the field in bytes.</param>
		// Token: 0x06003240 RID: 12864 RVA: 0x000E103D File Offset: 0x000DF23D
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable, int length)
		{
			this._primaryKey = primaryKey;
			this._isIdentity = isIdentity;
			this._isNullable = isNullable;
			this._length = length;
		}

		/// <summary>Gets a value indicating whether a property represents an identity field in the underlying data.</summary>
		/// <returns>
		///   <see langword="true" /> if the property represents an identity field in the underlying data; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06003241 RID: 12865 RVA: 0x000E1062 File Offset: 0x000DF262
		public bool IsIdentity
		{
			get
			{
				return this._isIdentity;
			}
		}

		/// <summary>Gets a value indicating whether a property represents a field that can be null in the underlying data store.</summary>
		/// <returns>
		///   <see langword="true" /> if the property represents a field that can be null in the underlying data store; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000E106A File Offset: 0x000DF26A
		public bool IsNullable
		{
			get
			{
				return this._isNullable;
			}
		}

		/// <summary>Gets the length of the property in bytes.</summary>
		/// <returns>The length of the property in bytes, or -1 if not set.</returns>
		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06003243 RID: 12867 RVA: 0x000E1072 File Offset: 0x000DF272
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		/// <summary>Gets a value indicating whether a property is in the primary key in the underlying data.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is in the primary key of the data store; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x000E107A File Offset: 0x000DF27A
		public bool PrimaryKey
		{
			get
			{
				return this._primaryKey;
			}
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance of <see cref="T:System.ComponentModel.DataObjectFieldAttribute" />.</param>
		/// <returns>
		///   <see langword="true" /> if this instance is the same as the instance specified by the <paramref name="obj" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003245 RID: 12869 RVA: 0x000E1084 File Offset: 0x000DF284
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectFieldAttribute dataObjectFieldAttribute = obj as DataObjectFieldAttribute;
			return dataObjectFieldAttribute != null && dataObjectFieldAttribute.IsIdentity == this.IsIdentity && dataObjectFieldAttribute.IsNullable == this.IsNullable && dataObjectFieldAttribute.Length == this.Length && dataObjectFieldAttribute.PrimaryKey == this.PrimaryKey;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06003246 RID: 12870 RVA: 0x000E10DB File Offset: 0x000DF2DB
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002953 RID: 10579
		private bool _primaryKey;

		// Token: 0x04002954 RID: 10580
		private bool _isIdentity;

		// Token: 0x04002955 RID: 10581
		private bool _isNullable;

		// Token: 0x04002956 RID: 10582
		private int _length;
	}
}
