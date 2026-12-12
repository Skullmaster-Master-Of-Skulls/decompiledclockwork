using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the default property for a component.</summary>
	// Token: 0x0200053B RID: 1339
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultPropertyAttribute" /> class.</summary>
		/// <param name="name">The name of the default property for the component this attribute is bound to.</param>
		// Token: 0x0600326C RID: 12908 RVA: 0x000E1A7B File Offset: 0x000DFC7B
		public DefaultPropertyAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets the name of the default property for the component this attribute is bound to.</summary>
		/// <returns>The name of the default property for the component this attribute is bound to. The default value is <see langword="null" />.</returns>
		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000E1A8A File Offset: 0x000DFC8A
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DefaultPropertyAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600326E RID: 12910 RVA: 0x000E1A94 File Offset: 0x000DFC94
		public override bool Equals(object obj)
		{
			DefaultPropertyAttribute defaultPropertyAttribute = obj as DefaultPropertyAttribute;
			return defaultPropertyAttribute != null && defaultPropertyAttribute.Name == this.name;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600326F RID: 12911 RVA: 0x000E1ABE File Offset: 0x000DFCBE
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002963 RID: 10595
		private readonly string name;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DefaultPropertyAttribute" />, which is <see langword="null" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04002964 RID: 10596
		public static readonly DefaultPropertyAttribute Default = new DefaultPropertyAttribute(null);
	}
}
