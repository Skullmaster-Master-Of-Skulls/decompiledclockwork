using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Claims;

namespace System.Web.Security
{
	/// <summary>
	///     Represents a user identity authenticated using forms authentication. This class cannot be inherited.</summary>
	// Token: 0x020005E2 RID: 1506
	[ComVisible(false)]
	[Serializable]
	public class FormsIdentity : ClaimsIdentity
	{
		/// <summary>Gets the user name of the forms identity.</summary>
		/// <returns>The user name of the forms identity.</returns>
		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06004C0E RID: 19470 RVA: 0x00103CD8 File Offset: 0x00101ED8
		public override string Name
		{
			get
			{
				return this._Ticket.Name;
			}
		}

		/// <summary>Gets the type of authenticated identity.</summary>
		/// <returns>The type of authenticated identity. This property always returns "Forms".</returns>
		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06004C0F RID: 19471 RVA: 0x00103CE5 File Offset: 0x00101EE5
		public override string AuthenticationType
		{
			get
			{
				return "Forms";
			}
		}

		/// <summary>Gets a value that indicates whether authentication took place.</summary>
		/// <returns>This property always returns <see langword="true" />.</returns>
		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06004C10 RID: 19472 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool IsAuthenticated
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Security.FormsAuthenticationTicket" /> for the forms-authentication user identity.</summary>
		/// <returns>The <see cref="T:System.Web.Security.FormsAuthenticationTicket" /> supplied to the <see cref="M:System.Web.Security.FormsIdentity.#ctor(System.Web.Security.FormsAuthenticationTicket)" /> constructor for the current object.</returns>
		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06004C11 RID: 19473 RVA: 0x00103CEC File Offset: 0x00101EEC
		public FormsAuthenticationTicket Ticket
		{
			get
			{
				return this._Ticket;
			}
		}

		/// <summary>Gets the collection of claims that are associated with this identity.</summary>
		/// <returns>The collection of claims.</returns>
		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06004C12 RID: 19474 RVA: 0x00103CF4 File Offset: 0x00101EF4
		public override IEnumerable<Claim> Claims
		{
			get
			{
				return base.Claims;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsIdentity" /> class.</summary>
		/// <param name="ticket">The authentication ticket upon which this identity is based. </param>
		// Token: 0x06004C13 RID: 19475 RVA: 0x00103CFC File Offset: 0x00101EFC
		public FormsIdentity(FormsAuthenticationTicket ticket)
		{
			if (ticket == null)
			{
				throw new ArgumentNullException("ticket");
			}
			this._Ticket = ticket;
			this.AddNameClaim();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsIdentity" /> class based on the specified identity.</summary>
		/// <param name="identity">The identity upon which this identity is based.</param>
		// Token: 0x06004C14 RID: 19476 RVA: 0x00103D1F File Offset: 0x00101F1F
		protected FormsIdentity(FormsIdentity identity)
			: base(identity)
		{
			this._Ticket = identity._Ticket;
		}

		/// <summary>Gets a copy of the current <see cref="T:System.Web.Security.FormsIdentity" /> instance.</summary>
		/// <returns>A copy of the current <see cref="T:System.Web.Security.FormsIdentity" /> instance.</returns>
		// Token: 0x06004C15 RID: 19477 RVA: 0x00103D34 File Offset: 0x00101F34
		public override ClaimsIdentity Clone()
		{
			return new FormsIdentity(this);
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x00103D3C File Offset: 0x00101F3C
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			bool flag = false;
			using (IEnumerator<Claim> enumerator = base.Claims.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Claim claim = enumerator.Current;
					flag = true;
				}
			}
			if (!flag)
			{
				this.AddNameClaim();
			}
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x00103D94 File Offset: 0x00101F94
		[SecuritySafeCritical]
		private void AddNameClaim()
		{
			if (this._Ticket != null && this._Ticket.Name != null)
			{
				base.AddClaim(new Claim(base.NameClaimType, this._Ticket.Name, "http://www.w3.org/2001/XMLSchema#string", "Forms", "Forms", this));
			}
		}

		// Token: 0x040028F1 RID: 10481
		private FormsAuthenticationTicket _Ticket;
	}
}
