using System;

namespace Microsoft.Owin
{
	/// <summary>
	/// Options used to create a new cookie.
	/// </summary>
	// Token: 0x02000041 RID: 65
	public class CookieOptions
	{
		/// <summary>
		/// Creates a default cookie with a path of '/'.
		/// </summary>
		// Token: 0x060001E6 RID: 486 RVA: 0x00006C06 File Offset: 0x00004E06
		public CookieOptions()
		{
			this.Path = "/";
		}

		/// <summary>
		/// Gets or sets the domain to associate the cookie with.
		/// </summary>
		/// <returns>The domain to associate the cookie with.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00006C19 File Offset: 0x00004E19
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00006C21 File Offset: 0x00004E21
		public string Domain { get; set; }

		/// <summary>
		/// Gets or sets the cookie path.
		/// </summary>
		/// <returns>The cookie path.</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00006C2A File Offset: 0x00004E2A
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00006C32 File Offset: 0x00004E32
		public string Path { get; set; }

		/// <summary>
		/// Gets or sets the expiration date and time for the cookie.
		/// </summary>
		/// <returns>The expiration date and time for the cookie.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00006C3B File Offset: 0x00004E3B
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00006C43 File Offset: 0x00004E43
		public DateTime? Expires { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether to transmit the cookie using Secure Sockets Layer (SSL)—that is, over HTTPS only.
		/// </summary>
		/// <returns>true to transmit the cookie only over an SSL connection (HTTPS); otherwise, false.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00006C4C File Offset: 0x00004E4C
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00006C54 File Offset: 0x00004E54
		public bool Secure { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether a cookie is accessible by client-side script.
		/// </summary>
		/// <returns>true if a cookie is accessible by client-side script; otherwise, false.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00006C5D File Offset: 0x00004E5D
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00006C65 File Offset: 0x00004E65
		public bool HttpOnly { get; set; }
	}
}
