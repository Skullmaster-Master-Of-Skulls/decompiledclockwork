using System;

namespace System.Web.UI
{
	/// <summary>Defines an attribute applied to properties that contain ID references. This class cannot be inherited.</summary>
	// Token: 0x020002A2 RID: 674
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class IDReferencePropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.IDReferencePropertyAttribute" /> class.</summary>
		// Token: 0x06001F85 RID: 8069 RVA: 0x0006534F File Offset: 0x0006354F
		public IDReferencePropertyAttribute()
			: this(typeof(Control))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.IDReferencePropertyAttribute" /> class using the specified type.</summary>
		/// <param name="referencedControlType">A <see cref="T:System.Type" /> that specifies the type of the control represented by the property to which the <see cref="T:System.Web.UI.IDReferencePropertyAttribute" /> is applied.</param>
		// Token: 0x06001F86 RID: 8070 RVA: 0x00065361 File Offset: 0x00063561
		public IDReferencePropertyAttribute(Type referencedControlType)
		{
			this._referencedControlType = referencedControlType;
		}

		/// <summary>Gets the type of the controls allowed by the property to which the <see cref="T:System.Web.UI.IDReferencePropertyAttribute" /> attribute is applied.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of control allowed by the property to which the <see cref="T:System.Web.UI.IDReferencePropertyAttribute" /> is applied. The default is <see cref="T:System.Web.UI.Control" />.</returns>
		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x00065370 File Offset: 0x00063570
		public Type ReferencedControlType
		{
			get
			{
				return this._referencedControlType;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001F88 RID: 8072 RVA: 0x00065378 File Offset: 0x00063578
		public override int GetHashCode()
		{
			if (!(this.ReferencedControlType != null))
			{
				return 0;
			}
			return this.ReferencedControlType.GetHashCode();
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F89 RID: 8073 RVA: 0x00065398 File Offset: 0x00063598
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			IDReferencePropertyAttribute idreferencePropertyAttribute = obj as IDReferencePropertyAttribute;
			return idreferencePropertyAttribute != null && this.ReferencedControlType == idreferencePropertyAttribute.ReferencedControlType;
		}

		// Token: 0x04001AAF RID: 6831
		private Type _referencedControlType;
	}
}
