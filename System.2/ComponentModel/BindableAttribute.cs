using System;

namespace System.ComponentModel
{
	/// <summary>Specifies whether a member is typically used for binding. This class cannot be inherited.</summary>
	// Token: 0x02000518 RID: 1304
	[AttributeUsage(AttributeTargets.All)]
	public sealed class BindableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BindableAttribute" /> class with a Boolean value.</summary>
		/// <param name="bindable">
		///   <see langword="true" /> to use property for binding; otherwise, <see langword="false" />.</param>
		// Token: 0x06003163 RID: 12643 RVA: 0x000DF0EC File Offset: 0x000DD2EC
		public BindableAttribute(bool bindable)
			: this(bindable, BindingDirection.OneWay)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BindableAttribute" /> class.</summary>
		/// <param name="bindable">
		///   <see langword="true" /> to use property for binding; otherwise, <see langword="false" />.</param>
		/// <param name="direction">One of the <see cref="T:System.ComponentModel.BindingDirection" /> values.</param>
		// Token: 0x06003164 RID: 12644 RVA: 0x000DF0F6 File Offset: 0x000DD2F6
		public BindableAttribute(bool bindable, BindingDirection direction)
		{
			this.bindable = bindable;
			this.direction = direction;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BindableAttribute" /> class with one of the <see cref="T:System.ComponentModel.BindableSupport" /> values.</summary>
		/// <param name="flags">One of the <see cref="T:System.ComponentModel.BindableSupport" /> values.</param>
		// Token: 0x06003165 RID: 12645 RVA: 0x000DF10C File Offset: 0x000DD30C
		public BindableAttribute(BindableSupport flags)
			: this(flags, BindingDirection.OneWay)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BindableAttribute" /> class.</summary>
		/// <param name="flags">One of the <see cref="T:System.ComponentModel.BindableSupport" /> values.</param>
		/// <param name="direction">One of the <see cref="T:System.ComponentModel.BindingDirection" /> values.</param>
		// Token: 0x06003166 RID: 12646 RVA: 0x000DF116 File Offset: 0x000DD316
		public BindableAttribute(BindableSupport flags, BindingDirection direction)
		{
			this.bindable = flags > BindableSupport.No;
			this.isDefault = flags == BindableSupport.Default;
			this.direction = direction;
		}

		/// <summary>Gets a value indicating that a property is typically used for binding.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is typically used for binding; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003167 RID: 12647 RVA: 0x000DF139 File Offset: 0x000DD339
		public bool Bindable
		{
			get
			{
				return this.bindable;
			}
		}

		/// <summary>Gets a value indicating the direction or directions of this property's data binding.</summary>
		/// <returns>The direction of this property's data binding.</returns>
		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x000DF141 File Offset: 0x000DD341
		public BindingDirection Direction
		{
			get
			{
				return this.direction;
			}
		}

		/// <summary>Determines whether two <see cref="T:System.ComponentModel.BindableAttribute" /> objects are equal.</summary>
		/// <param name="obj">The object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.ComponentModel.BindableAttribute" /> is equal to the current <see cref="T:System.ComponentModel.BindableAttribute" />; <see langword="false" /> if it is not equal.</returns>
		// Token: 0x06003169 RID: 12649 RVA: 0x000DF149 File Offset: 0x000DD349
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is BindableAttribute && ((BindableAttribute)obj).Bindable == this.bindable);
		}

		/// <summary>Serves as a hash function for the <see cref="T:System.ComponentModel.BindableAttribute" /> class.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.BindableAttribute" />.</returns>
		// Token: 0x0600316A RID: 12650 RVA: 0x000DF171 File Offset: 0x000DD371
		public override int GetHashCode()
		{
			return this.bindable.GetHashCode();
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600316B RID: 12651 RVA: 0x000DF17E File Offset: 0x000DD37E
		public override bool IsDefaultAttribute()
		{
			return this.Equals(BindableAttribute.Default) || this.isDefault;
		}

		/// <summary>Specifies that a property is typically used for binding. This field is read-only.</summary>
		// Token: 0x04002907 RID: 10503
		public static readonly BindableAttribute Yes = new BindableAttribute(true);

		/// <summary>Specifies that a property is not typically used for binding. This field is read-only.</summary>
		// Token: 0x04002908 RID: 10504
		public static readonly BindableAttribute No = new BindableAttribute(false);

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.BindableAttribute" />, which is <see cref="F:System.ComponentModel.BindableAttribute.No" />. This field is read-only.</summary>
		// Token: 0x04002909 RID: 10505
		public static readonly BindableAttribute Default = BindableAttribute.No;

		// Token: 0x0400290A RID: 10506
		private bool bindable;

		// Token: 0x0400290B RID: 10507
		private bool isDefault;

		// Token: 0x0400290C RID: 10508
		private BindingDirection direction;
	}
}
