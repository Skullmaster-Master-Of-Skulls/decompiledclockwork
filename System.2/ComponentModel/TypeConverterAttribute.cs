using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Specifies what type to use as a converter for the object this attribute is bound to.</summary>
	// Token: 0x020005B1 RID: 1457
	[AttributeUsage(AttributeTargets.All)]
	public sealed class TypeConverterAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.TypeConverterAttribute" /> class with the default type converter, which is an empty string ("").</summary>
		// Token: 0x0600364B RID: 13899 RVA: 0x000EC383 File Offset: 0x000EA583
		public TypeConverterAttribute()
		{
			this.typeName = string.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.TypeConverterAttribute" /> class, using the specified type as the data converter for the object this attribute is bound to.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of the converter class to use for data conversion for the object this attribute is bound to.</param>
		// Token: 0x0600364C RID: 13900 RVA: 0x000EC396 File Offset: 0x000EA596
		public TypeConverterAttribute(Type type)
		{
			this.typeName = type.AssemblyQualifiedName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.TypeConverterAttribute" /> class, using the specified type name as the data converter for the object this attribute is bound to.</summary>
		/// <param name="typeName">The fully qualified name of the class to use for data conversion for the object this attribute is bound to.</param>
		// Token: 0x0600364D RID: 13901 RVA: 0x000EC3AC File Offset: 0x000EA5AC
		public TypeConverterAttribute(string typeName)
		{
			string text = typeName.ToUpper(CultureInfo.InvariantCulture);
			this.typeName = typeName;
		}

		/// <summary>Gets the fully qualified type name of the <see cref="T:System.Type" /> to use as a converter for the object this attribute is bound to.</summary>
		/// <returns>The fully qualified type name of the <see cref="T:System.Type" /> to use as a converter for the object this attribute is bound to, or an empty string ("") if none exists. The default value is an empty string ("").</returns>
		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600364E RID: 13902 RVA: 0x000EC3D2 File Offset: 0x000EA5D2
		public string ConverterTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600364F RID: 13903 RVA: 0x000EC3DC File Offset: 0x000EA5DC
		public override bool Equals(object obj)
		{
			TypeConverterAttribute typeConverterAttribute = obj as TypeConverterAttribute;
			return typeConverterAttribute != null && typeConverterAttribute.ConverterTypeName == this.typeName;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />.</returns>
		// Token: 0x06003650 RID: 13904 RVA: 0x000EC406 File Offset: 0x000EA606
		public override int GetHashCode()
		{
			return this.typeName.GetHashCode();
		}

		// Token: 0x04002A89 RID: 10889
		private string typeName;

		/// <summary>Specifies the type to use as a converter for the object this attribute is bound to.</summary>
		// Token: 0x04002A8A RID: 10890
		public static readonly TypeConverterAttribute Default = new TypeConverterAttribute();
	}
}
