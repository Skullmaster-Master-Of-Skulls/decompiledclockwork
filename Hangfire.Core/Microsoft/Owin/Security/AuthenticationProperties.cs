using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000177 RID: 375
	internal class AuthenticationProperties
	{
		// Token: 0x06000AD2 RID: 2770 RVA: 0x00021E68 File Offset: 0x00020068
		public AuthenticationProperties()
		{
			this._dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00021E80 File Offset: 0x00020080
		public AuthenticationProperties(IDictionary<string, string> dictionary)
		{
			this._dictionary = dictionary ?? new Dictionary<string, string>(StringComparer.Ordinal);
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00021EA0 File Offset: 0x000200A0
		public IDictionary<string, string> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00021EA8 File Offset: 0x000200A8
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x00021EBC File Offset: 0x000200BC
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

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00021F18 File Offset: 0x00020118
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00021F44 File Offset: 0x00020144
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

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00021F84 File Offset: 0x00020184
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00021FD8 File Offset: 0x000201D8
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00022048 File Offset: 0x00020248
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x0002209C File Offset: 0x0002029C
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

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0002210C File Offset: 0x0002030C
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x00022154 File Offset: 0x00020354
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

		// Token: 0x0400032B RID: 811
		internal const string IssuedUtcKey = ".issued";

		// Token: 0x0400032C RID: 812
		internal const string ExpiresUtcKey = ".expires";

		// Token: 0x0400032D RID: 813
		internal const string IsPersistentKey = ".persistent";

		// Token: 0x0400032E RID: 814
		internal const string RedirectUriKey = ".redirect";

		// Token: 0x0400032F RID: 815
		internal const string RefreshKey = ".refresh";

		// Token: 0x04000330 RID: 816
		internal const string UtcDateTimeFormat = "r";

		// Token: 0x04000331 RID: 817
		private readonly IDictionary<string, string> _dictionary;
	}
}
