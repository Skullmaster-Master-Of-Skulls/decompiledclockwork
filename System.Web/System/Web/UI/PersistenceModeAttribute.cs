using System;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that specifies how an ASP.NET server control property or event is persisted to an ASP.NET page at design time. This class cannot be inherited.</summary>
	// Token: 0x020002EF RID: 751
	[AttributeUsage(AttributeTargets.All)]
	public sealed class PersistenceModeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PersistenceModeAttribute" /> class. </summary>
		/// <param name="mode">The <see cref="T:System.Web.UI.PersistenceMode" /> value to assign to <see cref="P:System.Web.UI.PersistenceModeAttribute.Mode" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="mode" /> is not one of the <see cref="T:System.Web.UI.PersistenceMode" /> values.</exception>
		// Token: 0x060022D4 RID: 8916 RVA: 0x00071962 File Offset: 0x0006FB62
		public PersistenceModeAttribute(PersistenceMode mode)
		{
			if (mode < PersistenceMode.Attribute || mode > PersistenceMode.EncodedInnerDefaultProperty)
			{
				throw new ArgumentOutOfRangeException("mode");
			}
			this.mode = mode;
		}

		/// <summary>Gets the current value of the <see cref="T:System.Web.UI.PersistenceMode" /> enumeration.</summary>
		/// <returns>A <see cref="T:System.Web.UI.PersistenceMode" /> that represents the current value of the enumeration. This value can be <see langword="Attribute" />, <see langword="InnerProperty" />, <see langword="InnerDefaultProperty" />, or <see langword="EncodedInnerDefaultProperty" />. The default is <see langword="Attribute" />.</returns>
		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x00071984 File Offset: 0x0006FB84
		public PersistenceMode Mode
		{
			get
			{
				return this.mode;
			}
		}

		/// <summary>Provides a hash value for a <see cref="T:System.Web.UI.PersistenceModeAttribute" /> attribute.</summary>
		/// <returns>The hash value to be assigned to the <see cref="T:System.Web.UI.PersistenceModeAttribute" />.</returns>
		// Token: 0x060022D6 RID: 8918 RVA: 0x0007198C File Offset: 0x0006FB8C
		public override int GetHashCode()
		{
			return this.Mode.GetHashCode();
		}

		/// <summary>Compares the <see cref="T:System.Web.UI.PersistenceModeAttribute" /> object against another object.</summary>
		/// <param name="obj">The object to compare to.</param>
		/// <returns>
		///     <see langword="true" /> if the objects are considered equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060022D7 RID: 8919 RVA: 0x000719AD File Offset: 0x0006FBAD
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is PersistenceModeAttribute && ((PersistenceModeAttribute)obj).Mode == this.mode);
		}

		/// <summary>Indicates whether the <see cref="T:System.Web.UI.PersistenceModeAttribute" /> object is of the default type.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.PersistenceModeAttribute" /> is of the default type; otherwise, <see langword="false" />.</returns>
		// Token: 0x060022D8 RID: 8920 RVA: 0x000719D5 File Offset: 0x0006FBD5
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersistenceModeAttribute.Default);
		}

		/// <summary>Specifies that the property or event persists in the opening tag of the server control as an attribute. This field is read-only.</summary>
		// Token: 0x04001C7D RID: 7293
		public static readonly PersistenceModeAttribute Attribute = new PersistenceModeAttribute(PersistenceMode.Attribute);

		/// <summary>Specifies that the property persists as a nested tag within the opening and closing tags of the server control. This field is read-only.</summary>
		// Token: 0x04001C7E RID: 7294
		public static readonly PersistenceModeAttribute InnerProperty = new PersistenceModeAttribute(PersistenceMode.InnerProperty);

		/// <summary>Specifies that a property persists as the only inner content of the ASP.NET server control. This field is read-only.</summary>
		// Token: 0x04001C7F RID: 7295
		public static readonly PersistenceModeAttribute InnerDefaultProperty = new PersistenceModeAttribute(PersistenceMode.InnerDefaultProperty);

		/// <summary>Specifies that a property is HTML-encoded and persists as the only inner content of the ASP.NET server control. This field is read-only.</summary>
		// Token: 0x04001C80 RID: 7296
		public static readonly PersistenceModeAttribute EncodedInnerDefaultProperty = new PersistenceModeAttribute(PersistenceMode.EncodedInnerDefaultProperty);

		/// <summary>Specifies the default type for the <see cref="T:System.Web.UI.PersistenceModeAttribute" /> class. The default is <see langword="PersistenceMode.Attribute" />. This field is read-only.</summary>
		// Token: 0x04001C81 RID: 7297
		public static readonly PersistenceModeAttribute Default = PersistenceModeAttribute.Attribute;

		// Token: 0x04001C82 RID: 7298
		private PersistenceMode mode;
	}
}
