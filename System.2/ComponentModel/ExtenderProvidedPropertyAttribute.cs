using System;

namespace System.ComponentModel
{
	/// <summary>Specifies a property that is offered by an extender provider. This class cannot be inherited.</summary>
	// Token: 0x02000552 RID: 1362
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ExtenderProvidedPropertyAttribute : Attribute
	{
		// Token: 0x06003333 RID: 13107 RVA: 0x000E3420 File Offset: 0x000E1620
		internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider)
		{
			return new ExtenderProvidedPropertyAttribute
			{
				extenderProperty = extenderProperty,
				receiverType = receiverType,
				provider = provider
			};
		}

		/// <summary>Gets the property that is being provided.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> encapsulating the property that is being provided.</returns>
		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x000E3451 File Offset: 0x000E1651
		public PropertyDescriptor ExtenderProperty
		{
			get
			{
				return this.extenderProperty;
			}
		}

		/// <summary>Gets the extender provider that is providing the property.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.IExtenderProvider" /> that is providing the property.</returns>
		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06003336 RID: 13110 RVA: 0x000E3459 File Offset: 0x000E1659
		public IExtenderProvider Provider
		{
			get
			{
				return this.provider;
			}
		}

		/// <summary>Gets the type of object that can receive the property.</summary>
		/// <returns>A <see cref="T:System.Type" /> describing the type of object that can receive the property.</returns>
		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x000E3461 File Offset: 0x000E1661
		public Type ReceiverType
		{
			get
			{
				return this.receiverType;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003338 RID: 13112 RVA: 0x000E346C File Offset: 0x000E166C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ExtenderProvidedPropertyAttribute extenderProvidedPropertyAttribute = obj as ExtenderProvidedPropertyAttribute;
			return extenderProvidedPropertyAttribute != null && extenderProvidedPropertyAttribute.extenderProperty.Equals(this.extenderProperty) && extenderProvidedPropertyAttribute.provider.Equals(this.provider) && extenderProvidedPropertyAttribute.receiverType.Equals(this.receiverType);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06003339 RID: 13113 RVA: 0x000E34C2 File Offset: 0x000E16C2
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Provides an indication whether the value of this instance is the default value for the derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is the default attribute for the class; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600333A RID: 13114 RVA: 0x000E34CA File Offset: 0x000E16CA
		public override bool IsDefaultAttribute()
		{
			return this.receiverType == null;
		}

		// Token: 0x0400299D RID: 10653
		private PropertyDescriptor extenderProperty;

		// Token: 0x0400299E RID: 10654
		private IExtenderProvider provider;

		// Token: 0x0400299F RID: 10655
		private Type receiverType;
	}
}
