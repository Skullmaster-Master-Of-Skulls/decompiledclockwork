using System;

namespace System.Web.Security
{
	/// <summary>Provides event data for the <see cref="E:System.Web.Security.RoleManagerModule.GetRoles" /> event of the <see cref="T:System.Web.Security.RoleManagerModule" /> class.</summary>
	// Token: 0x020005F0 RID: 1520
	public sealed class RoleManagerEventArgs : EventArgs
	{
		/// <summary>Gets or sets a value indicating whether role information has been applied to the current user.</summary>
		/// <returns>
		///     <see langword="true" /> if role information has been applied to the current user; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06004CB3 RID: 19635 RVA: 0x001061A5 File Offset: 0x001043A5
		// (set) Token: 0x06004CB4 RID: 19636 RVA: 0x001061AD File Offset: 0x001043AD
		public bool RolesPopulated
		{
			get
			{
				return this._RolesPopulated;
			}
			set
			{
				this._RolesPopulated = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> for the current request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> for the current request</returns>
		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06004CB5 RID: 19637 RVA: 0x001061B6 File Offset: 0x001043B6
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Security.RoleManagerEventArgs" /> class and sets the <see cref="P:System.Web.Security.RoleManagerEventArgs.Context" /> property to the specified <see cref="T:System.Web.HttpContext" />.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> of the current request.</param>
		// Token: 0x06004CB6 RID: 19638 RVA: 0x001061BE File Offset: 0x001043BE
		public RoleManagerEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x0400290F RID: 10511
		private HttpContext _Context;

		// Token: 0x04002910 RID: 10512
		private bool _RolesPopulated;
	}
}
