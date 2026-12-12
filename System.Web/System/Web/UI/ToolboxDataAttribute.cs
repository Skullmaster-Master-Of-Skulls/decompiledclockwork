using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Specifies the default tag generated for a custom control when it is dragged from a toolbox in a tool such as Microsoft Visual Studio.</summary>
	// Token: 0x02000319 RID: 793
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ToolboxDataAttribute : Attribute
	{
		/// <summary>Gets the string representing the initial values of the control's property, which is used in a visual designer for creating an instance of the control.</summary>
		/// <returns>A string representing the initial values for this attribute.</returns>
		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x0007A379 File Offset: 0x00078579
		public string Data
		{
			get
			{
				return this.data;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ToolboxDataAttribute" /> class. </summary>
		/// <param name="data">The string to be set as the <see cref="P:System.Web.UI.ToolboxDataAttribute.Data" />.</param>
		// Token: 0x06002503 RID: 9475 RVA: 0x0007A381 File Offset: 0x00078581
		public ToolboxDataAttribute(string data)
		{
			this.data = data;
		}

		/// <summary>Returns the hash code of the custom control.</summary>
		/// <returns>A 32-bit signed <see langword="integer" /> representing the hash code.</returns>
		// Token: 0x06002504 RID: 9476 RVA: 0x0007A39B File Offset: 0x0007859B
		public override int GetHashCode()
		{
			if (this.Data == null)
			{
				return 0;
			}
			return this.Data.GetHashCode();
		}

		/// <summary>Tests whether the <see cref="T:System.Web.UI.ToolboxDataAttribute" /> object is equal to the given object.</summary>
		/// <param name="obj">The object to compare to.</param>
		/// <returns>
		///     <see langword="true" />, if the <see cref="T:System.Web.UI.ToolboxDataAttribute" /> object is equal to the given object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002505 RID: 9477 RVA: 0x0007A3B2 File Offset: 0x000785B2
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is ToolboxDataAttribute && StringUtil.EqualsIgnoreCase(((ToolboxDataAttribute)obj).Data, this.data));
		}

		/// <summary>Tests whether the <see cref="T:System.Web.UI.ToolboxDataAttribute" /> object contains the default value for the <see cref="P:System.Web.UI.ToolboxDataAttribute.Data" /> property.</summary>
		/// <returns>
		///     <see langword="true" />, if the <see cref="T:System.Web.UI.ToolboxDataAttribute" /> contains the default value for the <see cref="P:System.Web.UI.ToolboxDataAttribute.Data" /> property; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002506 RID: 9478 RVA: 0x0007A3DD File Offset: 0x000785DD
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ToolboxDataAttribute.Default);
		}

		/// <summary>Represents the default <see cref="T:System.Web.UI.ToolboxDataAttribute" /> value for a custom control.</summary>
		// Token: 0x04001D61 RID: 7521
		public static readonly ToolboxDataAttribute Default = new ToolboxDataAttribute(string.Empty);

		// Token: 0x04001D62 RID: 7522
		private string data = string.Empty;
	}
}
