using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Dictionary used to store state values about the authentication session.
	/// </summary>
	// Token: 0x0200004D RID: 77
	public class AuthenticationProperties
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationProperties" /> class
		/// </summary>
		// Token: 0x06000291 RID: 657 RVA: 0x0000835A File Offset: 0x0000655A
		public AuthenticationProperties()
		{
			this._dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationProperties" /> class
		/// </summary>
		/// <param name="dictionary"></param>
		// Token: 0x06000292 RID: 658 RVA: 0x00008372 File Offset: 0x00006572
		public AuthenticationProperties(IDictionary<string, string> dictionary)
		{
			this._dictionary = dictionary ?? new Dictionary<string, string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// State values about the authentication session.
		/// </summary>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000838F File Offset: 0x0000658F
		public IDictionary<string, string> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		/// <summary>
		/// Gets or sets whether the authentication session is persisted across multiple requests.
		/// </summary>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00008397 File Offset: 0x00006597
		// (set) Token: 0x06000295 RID: 661 RVA: 0x000083AC File Offset: 0x000065AC
		public bool IsPersistent
		{
			get
			{
				return this._dictionary.ContainsKey(".persistent");
			}
			set
			{
				if (this._dictionary.ContainsKey(".persistent"))
				{
					if (!value)
					{
						this._dictionary.Remove(".persistent");
						return;
					}
				}
				else if (value)
				{
					this._dictionary.Add(".persistent", string.Empty);
				}
			}
		}

		/// <summary>
		/// Gets or sets the full path or absolute URI to be used as an http redirect response value. 
		/// </summary>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000296 RID: 662 RVA: 0x000083F8 File Offset: 0x000065F8
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000841C File Offset: 0x0000661C
		public string RedirectUri
		{
			get
			{
				string text;
				if (!this._dictionary.TryGetValue(".redirect", out text))
				{
					return null;
				}
				return text;
			}
			set
			{
				if (value != null)
				{
					this._dictionary[".redirect"] = value;
					return;
				}
				if (this._dictionary.ContainsKey(".redirect"))
				{
					this._dictionary.Remove(".redirect");
				}
			}
		}

		/// <summary>
		/// Gets or sets the time at which the authentication ticket was issued.
		/// </summary>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00008458 File Offset: 0x00006658
		// (set) Token: 0x06000299 RID: 665 RVA: 0x000084A4 File Offset: 0x000066A4
		public DateTimeOffset? IssuedUtc
		{
			get
			{
				string text;
				DateTimeOffset dateTimeOffset;
				if (this._dictionary.TryGetValue(".issued", out text) && DateTimeOffset.TryParseExact(text, "r", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTimeOffset))
				{
					return new DateTimeOffset?(dateTimeOffset);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this._dictionary[".issued"] = value.Value.ToString("r", CultureInfo.InvariantCulture);
					return;
				}
				if (this._dictionary.ContainsKey(".issued"))
				{
					this._dictionary.Remove(".issued");
				}
			}
		}

		/// <summary>
		/// Gets or sets the time at which the authentication ticket expires.
		/// </summary>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00008508 File Offset: 0x00006708
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00008554 File Offset: 0x00006754
		public DateTimeOffset? ExpiresUtc
		{
			get
			{
				string text;
				DateTimeOffset dateTimeOffset;
				if (this._dictionary.TryGetValue(".expires", out text) && DateTimeOffset.TryParseExact(text, "r", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTimeOffset))
				{
					return new DateTimeOffset?(dateTimeOffset);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this._dictionary[".expires"] = value.Value.ToString("r", CultureInfo.InvariantCulture);
					return;
				}
				if (this._dictionary.ContainsKey(".expires"))
				{
					this._dictionary.Remove(".expires");
				}
			}
		}

		/// <summary>
		/// Gets or sets if refreshing the authentication session should be allowed.
		/// </summary>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000085B8 File Offset: 0x000067B8
		// (set) Token: 0x0600029D RID: 669 RVA: 0x000085F4 File Offset: 0x000067F4
		public bool? AllowRefresh
		{
			get
			{
				string text;
				bool flag;
				if (this._dictionary.TryGetValue(".refresh", out text) && bool.TryParse(text, out flag))
				{
					return new bool?(flag);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this._dictionary[".refresh"] = value.Value.ToString(CultureInfo.InvariantCulture);
					return;
				}
				if (this._dictionary.ContainsKey(".refresh"))
				{
					this._dictionary.Remove(".refresh");
				}
			}
		}

		// Token: 0x040000C2 RID: 194
		internal const string IssuedUtcKey = ".issued";

		// Token: 0x040000C3 RID: 195
		internal const string ExpiresUtcKey = ".expires";

		// Token: 0x040000C4 RID: 196
		internal const string IsPersistentKey = ".persistent";

		// Token: 0x040000C5 RID: 197
		internal const string RedirectUriKey = ".redirect";

		// Token: 0x040000C6 RID: 198
		internal const string RefreshKey = ".refresh";

		// Token: 0x040000C7 RID: 199
		internal const string UtcDateTimeFormat = "r";

		// Token: 0x040000C8 RID: 200
		private readonly IDictionary<string, string> _dictionary;
	}
}
