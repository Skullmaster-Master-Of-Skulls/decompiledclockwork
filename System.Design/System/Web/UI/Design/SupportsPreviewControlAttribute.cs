using System;

namespace System.Web.UI.Design
{
	/// <summary>Indicates whether a control designer requires a preview instance of the control at design time. This class cannot be inherited.</summary>
	// Token: 0x0200006A RID: 106
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SupportsPreviewControlAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> class and sets the initial value of the <see cref="P:System.Web.UI.Design.SupportsPreviewControlAttribute.SupportsPreviewControl" /> property.</summary>
		/// <param name="supportsPreviewControl">The initial value to assign for <see cref="P:System.Web.UI.Design.SupportsPreviewControlAttribute.SupportsPreviewControl" />.</param>
		// Token: 0x06000319 RID: 793 RVA: 0x00010808 File Offset: 0x0000EA08
		public SupportsPreviewControlAttribute(bool supportsPreviewControl)
		{
			this._supportsPreviewControl = supportsPreviewControl;
		}

		/// <summary>Gets a value indicating whether the control designer requires a temporary preview control at design time.</summary>
		/// <returns>
		///   <see langword="true" /> if the designer uses a temporary copy of the associated control for design-time preview; <see langword="false" /> if the designer uses an instance of the <see cref="P:System.ComponentModel.Design.ComponentDesigner.Component" /> control that is contained in the designer.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00010817 File Offset: 0x0000EA17
		public bool SupportsPreviewControl
		{
			get
			{
				return this._supportsPreviewControl;
			}
		}

		/// <summary>Returns the hash code for this instance of the <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> class.</summary>
		/// <returns>A 32-bit signed integer hash code for the current instance of <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" />.</returns>
		// Token: 0x0600031B RID: 795 RVA: 0x0001081F File Offset: 0x0000EA1F
		public override int GetHashCode()
		{
			return this._supportsPreviewControl.GetHashCode();
		}

		/// <summary>Indicates whether the current instance of the <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> class is set to the default preview attribute value.</summary>
		/// <returns>
		///   <see langword="true" /> if the current instance of <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> is equal to the default preview attribute value; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600031C RID: 796 RVA: 0x0001082C File Offset: 0x0000EA2C
		public override bool IsDefaultAttribute()
		{
			return this.Equals(SupportsPreviewControlAttribute.Default);
		}

		/// <summary>Determines whether the specified object represents the same preview attribute setting as the current instance of the <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> class.</summary>
		/// <param name="obj">The object to compare with the current instance of <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> attribute and its value is the same as this instance of <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600031D RID: 797 RVA: 0x0001083C File Offset: 0x0000EA3C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			SupportsPreviewControlAttribute supportsPreviewControlAttribute = obj as SupportsPreviewControlAttribute;
			return supportsPreviewControlAttribute != null && supportsPreviewControlAttribute.SupportsPreviewControl == this._supportsPreviewControl;
		}

		// Token: 0x04000169 RID: 361
		private bool _supportsPreviewControl;

		/// <summary>Gets an instance of the <see cref="T:System.Web.UI.Design.SupportsPreviewControlAttribute" /> class that is set to the default preview value. This field is read-only.</summary>
		// Token: 0x0400016A RID: 362
		public static readonly SupportsPreviewControlAttribute Default = new SupportsPreviewControlAttribute(false);
	}
}
