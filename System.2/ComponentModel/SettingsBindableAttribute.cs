using System;

namespace System.ComponentModel
{
	/// <summary>Specifies when a component property can be bound to an application setting.</summary>
	// Token: 0x020005A9 RID: 1449
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsBindableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.SettingsBindableAttribute" /> class.</summary>
		/// <param name="bindable">
		///   <see langword="true" /> to specify that a property is appropriate to bind settings to; otherwise, <see langword="false" />.</param>
		// Token: 0x06003602 RID: 13826 RVA: 0x000EBBA1 File Offset: 0x000E9DA1
		public SettingsBindableAttribute(bool bindable)
		{
			this._bindable = bindable;
		}

		/// <summary>Gets a value indicating whether a property is appropriate to bind settings to.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is appropriate to bind settings to; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x000EBBB0 File Offset: 0x000E9DB0
		public bool Bindable
		{
			get
			{
				return this._bindable;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003604 RID: 13828 RVA: 0x000EBBB8 File Offset: 0x000E9DB8
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is SettingsBindableAttribute && ((SettingsBindableAttribute)obj).Bindable == this._bindable);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06003605 RID: 13829 RVA: 0x000EBBE0 File Offset: 0x000E9DE0
		public override int GetHashCode()
		{
			return this._bindable.GetHashCode();
		}

		/// <summary>Specifies that a property is appropriate to bind settings to.</summary>
		// Token: 0x04002A7A RID: 10874
		public static readonly SettingsBindableAttribute Yes = new SettingsBindableAttribute(true);

		/// <summary>Specifies that a property is not appropriate to bind settings to.</summary>
		// Token: 0x04002A7B RID: 10875
		public static readonly SettingsBindableAttribute No = new SettingsBindableAttribute(false);

		// Token: 0x04002A7C RID: 10876
		private bool _bindable;
	}
}
