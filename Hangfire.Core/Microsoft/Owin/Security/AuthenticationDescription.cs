using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000162 RID: 354
	internal class AuthenticationDescription
	{
		// Token: 0x060009CD RID: 2509 RVA: 0x00020274 File Offset: 0x0001E474
		public AuthenticationDescription()
		{
			this.Properties = new Dictionary<string, object>(StringComparer.Ordinal);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002028C File Offset: 0x0001E48C
		public AuthenticationDescription(IDictionary<string, object> properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.Properties = properties;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000202AC File Offset: 0x0001E4AC
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x000202B4 File Offset: 0x0001E4B4
		public IDictionary<string, object> Properties { get; private set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x000202C0 File Offset: 0x0001E4C0
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x000202D0 File Offset: 0x0001E4D0
		public string AuthenticationType
		{
			get
			{
				return this.GetString("AuthenticationType");
			}
			set
			{
				this.Properties["AuthenticationType"] = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x000202E4 File Offset: 0x0001E4E4
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x000202F4 File Offset: 0x0001E4F4
		public string Caption
		{
			get
			{
				return this.GetString("Caption");
			}
			set
			{
				this.Properties["Caption"] = value;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00020308 File Offset: 0x0001E508
		private string GetString(string name)
		{
			object obj;
			if (this.Properties.TryGetValue(name, out obj))
			{
				return Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x04000315 RID: 789
		private const string CaptionPropertyKey = "Caption";

		// Token: 0x04000316 RID: 790
		private const string AuthenticationTypePropertyKey = "AuthenticationType";
	}
}
