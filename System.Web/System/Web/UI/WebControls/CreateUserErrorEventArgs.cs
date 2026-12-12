using System;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.CreateUserWizard.CreateUserError" /> event.</summary>
	// Token: 0x020003A7 RID: 935
	public class CreateUserErrorEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CreateUserErrorEventArgs" /> class.</summary>
		/// <param name="s">A <see cref="T:System.Web.Security.MembershipCreateStatus" /> object that describes the result of a <see cref="Overload:System.Web.Security.Membership.CreateUser" /> attempt.</param>
		// Token: 0x06002C80 RID: 11392 RVA: 0x00090E20 File Offset: 0x0008F020
		public CreateUserErrorEventArgs(MembershipCreateStatus s)
		{
			this._error = s;
		}

		/// <summary>Gets or sets a value indicating the result of a <see cref="E:System.Web.UI.WebControls.CreateUserWizard.CreatingUser" /> event.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.MembershipCreateStatus" /> enumeration values.</returns>
		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x00090E2F File Offset: 0x0008F02F
		// (set) Token: 0x06002C82 RID: 11394 RVA: 0x00090E37 File Offset: 0x0008F037
		public MembershipCreateStatus CreateUserError
		{
			get
			{
				return this._error;
			}
			set
			{
				this._error = value;
			}
		}

		// Token: 0x04001F36 RID: 7990
		private MembershipCreateStatus _error;
	}
}
