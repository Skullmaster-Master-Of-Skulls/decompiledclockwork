using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Specifies the default property of a control that a <see cref="T:System.Web.UI.WebControls.ControlParameter" /> object binds to at run time. This class cannot be inherited.</summary>
	// Token: 0x02000266 RID: 614
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ControlValuePropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ControlValuePropertyAttribute" /> class using the specified property name.</summary>
		/// <param name="name">The default property for the control.</param>
		// Token: 0x06001D38 RID: 7480 RVA: 0x0005EED1 File Offset: 0x0005D0D1
		public ControlValuePropertyAttribute(string name)
		{
			this._name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ControlValuePropertyAttribute" /> class using the specified property name and default value.</summary>
		/// <param name="name">The default property for the control.</param>
		/// <param name="defaultValue">The default value for the default property.</param>
		// Token: 0x06001D39 RID: 7481 RVA: 0x0005EEE0 File Offset: 0x0005D0E0
		public ControlValuePropertyAttribute(string name, object defaultValue)
		{
			this._name = name;
			this._defaultValue = defaultValue;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ControlValuePropertyAttribute" /> class using the specified property name and default value. The default value is also converted to the specified data type.</summary>
		/// <param name="name">The default property for the control.</param>
		/// <param name="type">The <see cref="T:System.Type" /> to which the default value is converted.</param>
		/// <param name="defaultValue">The default value for the default property.</param>
		// Token: 0x06001D3A RID: 7482 RVA: 0x0005EEF8 File Offset: 0x0005D0F8
		public ControlValuePropertyAttribute(string name, Type type, string defaultValue)
		{
			this._name = name;
			try
			{
				this._defaultValue = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(defaultValue);
			}
			catch
			{
			}
		}

		/// <summary>Gets the default property for a control.</summary>
		/// <returns>The default property for a control.</returns>
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0005EF3C File Offset: 0x0005D13C
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets the default value for the default property of a control.</summary>
		/// <returns>The default value for the default property of a control.</returns>
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0005EF44 File Offset: 0x0005D144
		public object DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
		}

		/// <summary>Determines whether the current instance of the <see cref="T:System.Web.UI.ControlValuePropertyAttribute" /> object is equal to the specified object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this instance.</param>
		/// <returns>
		///     <see langword="true" /> if the object contained in the <paramref name="obj" /> parameter is equal to the current instance of <see cref="T:System.Web.UI.ControlValuePropertyAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001D3D RID: 7485 RVA: 0x0005EF4C File Offset: 0x0005D14C
		public override bool Equals(object obj)
		{
			ControlValuePropertyAttribute controlValuePropertyAttribute = obj as ControlValuePropertyAttribute;
			if (controlValuePropertyAttribute == null || !string.Equals(this._name, controlValuePropertyAttribute.Name, StringComparison.Ordinal))
			{
				return false;
			}
			if (this._defaultValue != null)
			{
				return this._defaultValue.Equals(controlValuePropertyAttribute.DefaultValue);
			}
			return controlValuePropertyAttribute.DefaultValue == null;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001D3E RID: 7486 RVA: 0x0005EF9C File Offset: 0x0005D19C
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes((this.Name != null) ? this.Name.GetHashCode() : 0, (this.DefaultValue != null) ? this.DefaultValue.GetHashCode() : 0);
		}

		// Token: 0x0400194C RID: 6476
		private readonly string _name;

		// Token: 0x0400194D RID: 6477
		private readonly object _defaultValue;
	}
}
