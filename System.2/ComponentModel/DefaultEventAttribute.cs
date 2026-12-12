using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the default event for a component.</summary>
	// Token: 0x0200053A RID: 1338
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultEventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultEventAttribute" /> class.</summary>
		/// <param name="name">The name of the default event for the component this attribute is bound to.</param>
		// Token: 0x06003267 RID: 12903 RVA: 0x000E1A22 File Offset: 0x000DFC22
		public DefaultEventAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets the name of the default event for the component this attribute is bound to.</summary>
		/// <returns>The name of the default event for the component this attribute is bound to. The default value is <see langword="null" />.</returns>
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000E1A31 File Offset: 0x000DFC31
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DefaultEventAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003269 RID: 12905 RVA: 0x000E1A3C File Offset: 0x000DFC3C
		public override bool Equals(object obj)
		{
			DefaultEventAttribute defaultEventAttribute = obj as DefaultEventAttribute;
			return defaultEventAttribute != null && defaultEventAttribute.Name == this.name;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600326A RID: 12906 RVA: 0x000E1A66 File Offset: 0x000DFC66
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002961 RID: 10593
		private readonly string name;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DefaultEventAttribute" />, which is <see langword="null" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04002962 RID: 10594
		public static readonly DefaultEventAttribute Default = new DefaultEventAttribute(null);
	}
}
