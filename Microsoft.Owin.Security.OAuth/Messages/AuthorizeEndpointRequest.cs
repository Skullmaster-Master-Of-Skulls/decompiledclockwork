using System;
using System.Collections.Generic;

namespace Microsoft.Owin.Security.OAuth.Messages
{
	/// <summary>
	/// Data object representing the information contained in the query string of an Authorize endpoint request.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public class AuthorizeEndpointRequest
	{
		/// <summary>
		/// Creates a new instance populated with values from the query string parameters.
		/// </summary>
		/// <param name="parameters">Query string parameters from a request.</param>
		// Token: 0x0600000E RID: 14 RVA: 0x00002140 File Offset: 0x00000340
		public AuthorizeEndpointRequest(IReadableStringCollection parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			this.Scope = new List<string>();
			foreach (KeyValuePair<string, string[]> keyValuePair in parameters)
			{
				this.AddParameter(keyValuePair.Key, parameters.Get(keyValuePair.Key));
			}
		}

		/// <summary>
		/// The "response_type" query string parameter of the Authorize request. Known values are "code" and "token".
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021C4 File Offset: 0x000003C4
		public string ResponseType { get; set; }

		/// <summary>
		/// The "response_mode" query string parameter of the Authorize request. Known values are "query", "fragment" and "form_post"
		/// See also, http://openid.net/specs/oauth-v2-form-post-response-mode-1_0.html
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000021CD File Offset: 0x000003CD
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000021D5 File Offset: 0x000003D5
		public string ResponseMode { get; set; }

		/// <summary>
		/// The "client_id" query string parameter of the Authorize request. 
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000021DE File Offset: 0x000003DE
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000021E6 File Offset: 0x000003E6
		public string ClientId { get; set; }

		/// <summary>
		/// The "redirect_uri" query string parameter of the Authorize request. May be absent if the server should use the 
		/// redirect uri known to be registered to the client id.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000021EF File Offset: 0x000003EF
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000021F7 File Offset: 0x000003F7
		public string RedirectUri { get; set; }

		/// <summary>
		/// The "scope" query string parameter of the Authorize request. May be absent if the server should use default scopes.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002208 File Offset: 0x00000408
		public IList<string> Scope { get; private set; }

		/// <summary>
		/// The "scope" query string parameter of the Authorize request. May be absent if the client does not require state to be 
		/// included when returning to the RedirectUri.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002211 File Offset: 0x00000411
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002219 File Offset: 0x00000419
		public string State { get; set; }

		/// <summary>
		/// True if the "response_type" query string parameter is "code".
		/// See also, http://tools.ietf.org/html/rfc6749#section-4.1.1
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002222 File Offset: 0x00000422
		public bool IsAuthorizationCodeGrantType
		{
			get
			{
				return this.ContainsGrantType("code");
			}
		}

		/// <summary>
		/// True if the "response_type" query string parameter is "token".
		/// See also, http://tools.ietf.org/html/rfc6749#section-4.2.1
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000222F File Offset: 0x0000042F
		public bool IsImplicitGrantType
		{
			get
			{
				return this.ContainsGrantType("token");
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public bool IsFormPostResponseMode
		{
			get
			{
				return string.Equals(this.ResponseMode, "form_post", StringComparison.Ordinal);
			}
		}

		/// <summary>
		/// True if the "response_type" query string contains the passed responseType.
		/// See also, http://openid.net/specs/oauth-v2-multiple-response-types-1_0.html
		/// </summary>
		/// <param name="responseType">The responseType that is expected within the "response_type" query string</param>
		/// <returns>True if the "response_type" query string contains the passed responseType.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x00002250 File Offset: 0x00000450
		public bool ContainsGrantType(string responseType)
		{
			string[] array = this.ResponseType.Split(new char[] { ' ' });
			foreach (string text in array)
			{
				if (string.Equals(text, responseType, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000022A4 File Offset: 0x000004A4
		private void AddParameter(string name, string value)
		{
			if (string.Equals(name, "response_type", StringComparison.Ordinal))
			{
				this.ResponseType = value;
				return;
			}
			if (string.Equals(name, "client_id", StringComparison.Ordinal))
			{
				this.ClientId = value;
				return;
			}
			if (string.Equals(name, "redirect_uri", StringComparison.Ordinal))
			{
				this.RedirectUri = value;
				return;
			}
			if (string.Equals(name, "scope", StringComparison.Ordinal))
			{
				this.Scope = value.Split(new char[] { ' ' });
				return;
			}
			if (string.Equals(name, "state", StringComparison.Ordinal))
			{
				this.State = value;
				return;
			}
			if (string.Equals(name, "response_mode", StringComparison.Ordinal))
			{
				this.ResponseMode = value;
			}
		}
	}
}
