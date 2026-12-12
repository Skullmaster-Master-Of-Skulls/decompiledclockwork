using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides information about a user's capabilities to view and modify personalization data. This class cannot be inherited.</summary>
	// Token: 0x020005B0 RID: 1456
	public sealed class WebPartUserCapability
	{
		/// <summary>Initializes a new instance of the class.</summary>
		/// <param name="name">A string that contains a name for the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" />. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="name" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060049AE RID: 18862 RVA: 0x000F4ADC File Offset: 0x000F2CDC
		public WebPartUserCapability(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			this._name = name;
		}

		/// <summary>Gets a string value identifying the class.</summary>
		/// <returns>A <see cref="T:System.String" /> that identifies the class.</returns>
		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x060049AF RID: 18863 RVA: 0x000F4AFE File Offset: 0x000F2CFE
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Determines whether the specified object is equal to the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> object, or has the same <see cref="P:System.Web.UI.WebControls.WebParts.WebPartUserCapability.Name" /> value.</summary>
		/// <param name="o">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" />. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="o" /> is equal to the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> or has the same <see cref="P:System.Web.UI.WebControls.WebParts.WebPartUserCapability.Name" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060049B0 RID: 18864 RVA: 0x000F4B08 File Offset: 0x000F2D08
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			WebPartUserCapability webPartUserCapability = o as WebPartUserCapability;
			return webPartUserCapability != null && webPartUserCapability.Name == this.Name;
		}

		/// <summary>Returns the hash code for the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartUserCapability.Name" /> property.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060049B1 RID: 18865 RVA: 0x000F4B38 File Offset: 0x000F2D38
		public override int GetHashCode()
		{
			return this._name.GetHashCode();
		}

		// Token: 0x040027B1 RID: 10161
		private string _name;
	}
}
