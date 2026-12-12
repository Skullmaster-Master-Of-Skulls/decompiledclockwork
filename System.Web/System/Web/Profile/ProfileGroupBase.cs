using System;

namespace System.Web.Profile
{
	/// <summary>Provides untyped access to grouped ASP.NET profile property values.</summary>
	// Token: 0x0200015D RID: 349
	public class ProfileGroupBase
	{
		/// <summary>Gets or sets a grouped profile property value indexed by the property name.</summary>
		/// <param name="propertyName">The name of the grouped profile property.</param>
		/// <returns>The value of the specified grouped profile property.</returns>
		// Token: 0x17000601 RID: 1537
		public object this[string propertyName]
		{
			get
			{
				return this._Parent[this._MyName + propertyName];
			}
			set
			{
				this._Parent[this._MyName + propertyName] = value;
			}
		}

		/// <summary>Gets the value of a grouped profile property.</summary>
		/// <param name="propertyName">The name of the grouped profile property.</param>
		/// <returns>The value of the grouped profile property typed as <see langword="object" />.</returns>
		// Token: 0x060013E1 RID: 5089 RVA: 0x0003A542 File Offset: 0x00038742
		public object GetPropertyValue(string propertyName)
		{
			return this._Parent[this._MyName + propertyName];
		}

		/// <summary>Sets the value of a grouped profile property.</summary>
		/// <param name="propertyName">The name of the grouped property to set.</param>
		/// <param name="propertyValue">The value to assign to the grouped property.</param>
		// Token: 0x060013E2 RID: 5090 RVA: 0x0003A55B File Offset: 0x0003875B
		public void SetPropertyValue(string propertyName, object propertyValue)
		{
			this._Parent[this._MyName + propertyName] = propertyValue;
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileGroupBase" /> class.</summary>
		// Token: 0x060013E3 RID: 5091 RVA: 0x0003A575 File Offset: 0x00038775
		public ProfileGroupBase()
		{
			this._Parent = null;
			this._MyName = null;
		}

		/// <summary>Used by ASP.NET to initialize the grouped profile property values and information.</summary>
		/// <param name="parent">The class that inherits <see cref="T:System.Web.Profile.ProfileBase" /> that is assigned to the <see cref="P:System.Web.HttpContext.Profile" /> property.</param>
		/// <param name="myName">The name of the profile property group.</param>
		// Token: 0x060013E4 RID: 5092 RVA: 0x0003A58B File Offset: 0x0003878B
		public void Init(ProfileBase parent, string myName)
		{
			if (this._Parent == null)
			{
				this._Parent = parent;
				this._MyName = myName + ".";
			}
		}

		// Token: 0x04001501 RID: 5377
		private string _MyName;

		// Token: 0x04001502 RID: 5378
		private ProfileBase _Parent;
	}
}
