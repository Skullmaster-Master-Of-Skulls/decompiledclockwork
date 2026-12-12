using System;
using System.ComponentModel;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	/// <summary>Associates a content template in a <see cref="T:System.Web.UI.WebControls.LoginView" /> control with one or more roles defined for the Web site. This class cannot be inherited.</summary>
	// Token: 0x020004BB RID: 1211
	public sealed class RoleGroup
	{
		/// <summary>Gets or sets the content template associated with this role group.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ITemplate" /> associated with this role group. The default value is <see langword="null" />.</returns>
		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06003C73 RID: 15475 RVA: 0x000C3FE0 File Offset: 0x000C21E0
		// (set) Token: 0x06003C74 RID: 15476 RVA: 0x000C3FE8 File Offset: 0x000C21E8
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public ITemplate ContentTemplate
		{
			get
			{
				return this._contentTemplate;
			}
			set
			{
				this._contentTemplate = value;
			}
		}

		/// <summary>Gets or sets the roles associated with this role group.</summary>
		/// <returns>A comma-separated list of roles associated with this role group. The default is <see langword="null" />.</returns>
		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06003C75 RID: 15477 RVA: 0x000C3FF1 File Offset: 0x000C21F1
		// (set) Token: 0x06003C76 RID: 15478 RVA: 0x000C4012 File Offset: 0x000C2212
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] Roles
		{
			get
			{
				if (this._roles == null)
				{
					return new string[0];
				}
				return (string[])this._roles.Clone();
			}
			set
			{
				if (value == null)
				{
					this._roles = value;
					return;
				}
				this._roles = (string[])value.Clone();
			}
		}

		/// <summary>Indicates whether the specified user is a member of any of the roles in the role group.</summary>
		/// <param name="user">The user name to look for in the role group. </param>
		/// <returns>
		///     <see langword="true" /> if the user is a member of one of the roles associated with this role group; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="User" /> is <see langword="null" />.</exception>
		// Token: 0x06003C77 RID: 15479 RVA: 0x000C4030 File Offset: 0x000C2230
		public bool ContainsUser(IPrincipal user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (this._roles == null)
			{
				return false;
			}
			foreach (string text in this._roles)
			{
				if (user.IsInRole(text))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Returns a comma-separated list of the roles associated with this role group.</summary>
		/// <returns>A comma-separated list of the roles associated with this role group.</returns>
		// Token: 0x06003C78 RID: 15480 RVA: 0x000C407C File Offset: 0x000C227C
		public override string ToString()
		{
			StringArrayConverter stringArrayConverter = new StringArrayConverter();
			return stringArrayConverter.ConvertToString(this.Roles);
		}

		// Token: 0x04002382 RID: 9090
		private ITemplate _contentTemplate;

		// Token: 0x04002383 RID: 9091
		private string[] _roles;
	}
}
