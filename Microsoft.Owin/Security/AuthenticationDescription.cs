using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Contains information describing an authentication provider.
	/// </summary>
	// Token: 0x02000036 RID: 54
	public class AuthenticationDescription
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationDescription" /> class
		/// </summary>
		// Token: 0x06000188 RID: 392 RVA: 0x0000637D File Offset: 0x0000457D
		public AuthenticationDescription()
		{
			this.Properties = new Dictionary<string, object>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationDescription" /> class
		/// </summary>
		/// <param name="properties"></param>
		// Token: 0x06000189 RID: 393 RVA: 0x00006395 File Offset: 0x00004595
		public AuthenticationDescription(IDictionary<string, object> properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.Properties = properties;
		}

		/// <summary>
		/// Contains metadata about the authentication provider.
		/// </summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000063B2 File Offset: 0x000045B2
		// (set) Token: 0x0600018B RID: 395 RVA: 0x000063BA File Offset: 0x000045BA
		public IDictionary<string, object> Properties { get; private set; }

		/// <summary>
		/// Gets or sets the name used to reference the authentication middleware instance.
		/// </summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000063C3 File Offset: 0x000045C3
		// (set) Token: 0x0600018D RID: 397 RVA: 0x000063D0 File Offset: 0x000045D0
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

		/// <summary>
		/// Gets or sets the display name for the authentication provider.
		/// </summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600018E RID: 398 RVA: 0x000063E3 File Offset: 0x000045E3
		// (set) Token: 0x0600018F RID: 399 RVA: 0x000063F0 File Offset: 0x000045F0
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

		// Token: 0x06000190 RID: 400 RVA: 0x00006404 File Offset: 0x00004604
		private string GetString(string name)
		{
			object obj;
			if (this.Properties.TryGetValue(name, out obj))
			{
				return Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x040000AA RID: 170
		private const string CaptionPropertyKey = "Caption";

		// Token: 0x040000AB RID: 171
		private const string AuthenticationTypePropertyKey = "AuthenticationType";
	}
}
