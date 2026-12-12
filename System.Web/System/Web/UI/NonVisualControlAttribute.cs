using System;

namespace System.Web.UI
{
	/// <summary>Defines the attribute that indicates whether a control is treated as a visual or non-visual control during design time. This class cannot be inherited.</summary>
	// Token: 0x020002C7 RID: 711
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class NonVisualControlAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.NonVisualControlAttribute" /> class.</summary>
		// Token: 0x0600200A RID: 8202 RVA: 0x00065D99 File Offset: 0x00063F99
		public NonVisualControlAttribute()
			: this(true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.NonVisualControlAttribute" /> class, using the specified Boolean value to determine whether the attribute represents a visual or non-visual control. </summary>
		/// <param name="nonVisual">
		///       <see langword="true" /> to initialize the <see cref="T:System.Web.UI.NonVisualControlAttribute" /> to represent a Web control that is not rendered to the client at run time; otherwise, <see langword="false" />.</param>
		// Token: 0x0600200B RID: 8203 RVA: 0x00065DA2 File Offset: 0x00063FA2
		public NonVisualControlAttribute(bool nonVisual)
		{
			this._nonVisual = nonVisual;
		}

		/// <summary>Gets a value indicating whether the control is non-visual.</summary>
		/// <returns>
		///     <see langword="true" /> if the control has been marked as non-visual; otherwise, <see langword="false" />. </returns>
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x00065DB1 File Offset: 0x00063FB1
		public bool IsNonVisual
		{
			get
			{
				return this._nonVisual;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600200D RID: 8205 RVA: 0x00065DBC File Offset: 0x00063FBC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			NonVisualControlAttribute nonVisualControlAttribute = obj as NonVisualControlAttribute;
			return nonVisualControlAttribute != null && nonVisualControlAttribute.IsNonVisual == this.IsNonVisual;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600200E RID: 8206 RVA: 0x00065DE9 File Offset: 0x00063FE9
		public override int GetHashCode()
		{
			return this._nonVisual.GetHashCode();
		}

		/// <summary>Returns a value indicating whether the current instance is equivalent to a default instance of the <see cref="T:System.Web.UI.NonVisualControlAttribute" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if the current instance is equivalent to a <see cref="F:System.Web.UI.NonVisualControlAttribute.Default" /> instance of the class; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600200F RID: 8207 RVA: 0x00065DF6 File Offset: 0x00063FF6
		public override bool IsDefaultAttribute()
		{
			return this.Equals(NonVisualControlAttribute.Default);
		}

		/// <summary>Returns a <see cref="T:System.Web.UI.NonVisualControlAttribute" /> instance that is applied to a Web control to be treated as a non-visual control during design time. This field is read-only.</summary>
		// Token: 0x04001AC8 RID: 6856
		public static readonly NonVisualControlAttribute NonVisual = new NonVisualControlAttribute(true);

		/// <summary>Gets a <see cref="T:System.Web.UI.NonVisualControlAttribute" /> instance that is applied to a Web control to be treated as a visual control during design time. </summary>
		// Token: 0x04001AC9 RID: 6857
		public static readonly NonVisualControlAttribute Visual = new NonVisualControlAttribute(false);

		/// <summary>Returns a <see cref="T:System.Web.UI.NonVisualControlAttribute" /> instance that represents the application-defined default value of the attribute. This field is read-only.</summary>
		// Token: 0x04001ACA RID: 6858
		public static readonly NonVisualControlAttribute Default = NonVisualControlAttribute.Visual;

		// Token: 0x04001ACB RID: 6859
		private bool _nonVisual;
	}
}
