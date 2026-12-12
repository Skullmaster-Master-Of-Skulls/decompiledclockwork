using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Login.Authenticate" /> event.</summary>
	// Token: 0x02000375 RID: 885
	public class AuthenticateEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AuthenticateEventArgs" /> class with the <see cref="P:System.Web.UI.WebControls.AuthenticateEventArgs.Authenticated" /> property set to <see langword="false" />.</summary>
		// Token: 0x060028D4 RID: 10452 RVA: 0x0008406D File Offset: 0x0008226D
		public AuthenticateEventArgs()
			: this(false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AuthenticateEventArgs" /> class.</summary>
		/// <param name="authenticated">
		///       <see langword="true" /> if the user is authenticated; otherwise, <see langword="false" />. </param>
		// Token: 0x060028D5 RID: 10453 RVA: 0x00084076 File Offset: 0x00082276
		public AuthenticateEventArgs(bool authenticated)
		{
			this._authenticated = authenticated;
		}

		/// <summary>Gets or sets a value indicating whether a user's authentication attempt succeeded.</summary>
		/// <returns>
		///     <see langword="true" /> if the authentication attempt succeeded; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x00084085 File Offset: 0x00082285
		// (set) Token: 0x060028D7 RID: 10455 RVA: 0x0008408D File Offset: 0x0008228D
		public bool Authenticated
		{
			get
			{
				return this._authenticated;
			}
			set
			{
				this._authenticated = value;
			}
		}

		// Token: 0x04001E1A RID: 7706
		private bool _authenticated;
	}
}
