using System;
using System.Configuration;
using System.Globalization;
using System.Security.Principal;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200023F RID: 575
	public class UsernameTokenManager : SecurityTokenManager
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x0004AE94 File Offset: 0x00049E94
		public UsernameTokenManager()
		{
			this._label = "WS-Security";
			this._cacheLimit = 2048;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0004AEE8 File Offset: 0x00049EE8
		public UsernameTokenManager(XmlNodeList configData)
		{
			if (configData != null && configData.Count > 0)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "keyAlgorithm"))
							{
								if (!(localName == "cacheLimit"))
								{
									if (!(localName == "label"))
									{
										if (localName == "replayDetection")
										{
											if (((XmlElement)xmlElement.ParentNode).GetElementsByTagName("replayDetection").Count > 1)
											{
												throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
												{
													xmlElement.ParentNode.LocalName,
													xmlElement.LocalName
												}), xmlElement);
											}
											string text = xmlElement.GetAttribute("enabled");
											if (text == null || text.Length == 0)
											{
												throw new ConfigurationErrorsException(SR.GetString("WSE023", new object[] { "replayDetection", "enabled" }), xmlElement);
											}
											this._enableReplayDetection = Convert.ToBoolean(text, CultureInfo.CurrentCulture);
											text = xmlElement.GetAttribute("windowInSeconds");
											if (text != null && text.Length > 0)
											{
												int num = Convert.ToInt32(text, CultureInfo.CurrentCulture);
												if (num < 0)
												{
													throw new ConfigurationErrorsException(SR.GetString("WSE047", new object[] { num }), xmlElement);
												}
												this._replayWindow = TimeSpan.FromSeconds((double)num);
											}
										}
									}
									else
									{
										if (((XmlElement)xmlElement.ParentNode).GetElementsByTagName("label").Count > 1)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
											{
												xmlElement.ParentNode.LocalName,
												xmlElement.LocalName
											}), xmlElement);
										}
										this._label = xmlElement.GetAttribute("value");
									}
								}
								else
								{
									if (((XmlElement)xmlElement.ParentNode).GetElementsByTagName("cacheLimit").Count > 1)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
										{
											xmlElement.ParentNode.LocalName,
											xmlElement.LocalName
										}), xmlElement);
									}
									string attribute = xmlElement.GetAttribute("value");
									if (attribute == null || attribute.Length == 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), xmlElement);
									}
									this._cacheLimit = Convert.ToInt32(attribute, CultureInfo.CurrentCulture);
									if (this._cacheLimit <= 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE033", new object[] { xmlElement.LocalName, this._cacheLimit }), xmlElement);
									}
								}
							}
							else
							{
								string attribute2 = xmlElement.GetAttribute("name");
								if (attribute2 == null || attribute2.Length == 0)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
								}
								this.DefaultKeyAlgorithm = xmlElement.GetAttribute("name");
							}
						}
					}
				}
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0004B2AC File Offset: 0x0004A2AC
		protected virtual void VerifyHashedPassword(UsernameToken token, string authenticatedPassword)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.PasswordOption != PasswordOption.SendHashed)
			{
				throw new ArgumentException(SR.GetString("WSE564", new object[] { "PasswordOption.SendHashed" }), "token");
			}
			if (authenticatedPassword == null)
			{
				throw new ArgumentException(SR.GetString("WSE562"));
			}
			byte[] array = UsernameToken.ComputePasswordDigest(token.Nonce, token.Created, authenticatedPassword);
			if (array.Length != token.PasswordDigest.Length)
			{
				throw new InvalidOperationException(SR.GetString("WSE563"));
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != token.PasswordDigest[i])
				{
					throw new InvalidOperationException(SR.GetString("WSE563"));
				}
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0004B364 File Offset: 0x0004A364
		protected virtual void VerifyPlainTextPassword(UsernameToken token, string authenticatedPassword)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.PasswordOption != PasswordOption.SendPlainText)
			{
				throw new ArgumentException(SR.GetString("WSE564", new object[] { "PasswordOption.SendPlainText" }), "token");
			}
			if (authenticatedPassword == null)
			{
				throw new ArgumentException(SR.GetString("WSE575"));
			}
			if (token.Password != authenticatedPassword)
			{
				throw new InvalidOperationException(SR.GetString("WSE565"));
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0004B3E0 File Offset: 0x0004A3E0
		protected virtual void VerifyPassword(UsernameToken token, string authenticatedPassword)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			switch (token.PasswordOption)
			{
			case PasswordOption.SendNone:
				if (authenticatedPassword == null)
				{
					throw new FormatException(SR.GetString("WSE566"));
				}
				break;
			case PasswordOption.SendHashed:
				this.VerifyHashedPassword(token, authenticatedPassword);
				return;
			case PasswordOption.SendPlainText:
				this.VerifyPlainTextPassword(token, authenticatedPassword);
				break;
			default:
				return;
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0004B43C File Offset: 0x0004A43C
		protected virtual void DetectReplay(UsernameToken token)
		{
			if (this._enableReplayDetection)
			{
				if (token.NonceString == null || token.Created == DateTime.MinValue)
				{
					throw new FormatException(SR.GetString("WSE567"));
				}
				if (DateTime.Now > token.Created + this._replayWindow + WebServicesConfiguration.SecurityConfiguration.TimeToleranceInSeconds)
				{
					throw new InvalidOperationException(SR.GetString("WSE560"));
				}
				this.NonceCache.Process(token.NonceString);
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0004B4C8 File Offset: 0x0004A4C8
		protected virtual string AuthenticateToken(UsernameToken token)
		{
			if (token.PasswordOption == PasswordOption.SendPlainText)
			{
				WindowsPrincipal windowsPrincipal = UsernameTokenManager.LogonUser(token.Username, token.Password);
				if (windowsPrincipal != null)
				{
					token.Principal = windowsPrincipal;
				}
				else
				{
					this.OnLogonUserFailed(token);
				}
				return token.Password;
			}
			return null;
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0004B50B File Offset: 0x0004A50B
		public int CacheCapacity
		{
			get
			{
				return this._cacheLimit;
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0004B514 File Offset: 0x0004A514
		public override void CacheSecurityToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (!(token is UsernameToken))
			{
				throw new ArgumentException(SR.GetString("WSE2442"));
			}
			ISecurityTokenCache tokenCache = this.TokenCache;
			if (tokenCache != null)
			{
				tokenCache.Add(((UsernameToken)token).Username, token);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0004B563 File Offset: 0x0004A563
		public string Label
		{
			get
			{
				return this._label;
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0004B56C File Offset: 0x0004A56C
		public static WindowsPrincipal LogonUser(string username, string password)
		{
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			IntPtr zero = IntPtr.Zero;
			WindowsPrincipal windowsPrincipal = null;
			try
			{
				string text = null;
				string[] array = username.Split(new char[] { '\\' });
				if (array.Length > 2)
				{
					throw new FormatException(SR.GetString("WSE568"));
				}
				if (array.Length == 2)
				{
					username = array[1];
					text = array[0];
				}
				else if (username.IndexOf("@", StringComparison.Ordinal) < 0)
				{
					text = ".";
				}
				bool flag = NativeMethods.LogonUser(username, text, password, LogonType.LOGON32_LOGON_NETWORK_CLEARTEXT, LogonProvider.LOGON32_PROVIDER_DEFAULT, ref zero);
				if (flag)
				{
					WindowsIdentity windowsIdentity = new WindowsIdentity(zero, "NTLM", WindowsAccountType.Normal, true);
					windowsPrincipal = new WindowsPrincipal(windowsIdentity);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					NativeMethods.CloseHandle(zero);
				}
			}
			return windowsPrincipal;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0004B644 File Offset: 0x0004A644
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			UsernameToken usernameToken = new UsernameToken(element);
			usernameToken.Label = this._label;
			this.DetectReplay(usernameToken);
			return usernameToken;
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0004B66C File Offset: 0x0004A66C
		private NonceTable NonceCache
		{
			get
			{
				if (this._nonceCache == null)
				{
					lock (this)
					{
						if (this._nonceCache == null)
						{
							this._nonceCache = new NonceTable(this._replayWindow);
						}
					}
				}
				return this._nonceCache;
			}
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0004B6C4 File Offset: 0x0004A6C4
		protected virtual void OnLogonUserFailed(UsernameToken token)
		{
			throw new SecurityFault("The security token could not be authenticated or authorized", SecurityFault.FailedAuthenticationCode);
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0004B6D5 File Offset: 0x0004A6D5
		public override string TokenType
		{
			get
			{
				return "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken";
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0004B6DC File Offset: 0x0004A6DC
		protected virtual ISecurityTokenCache TokenCache
		{
			get
			{
				if (this._cache == null)
				{
					lock (this)
					{
						if (this._cache == null)
						{
							this._cache = new MRUSecurityTokenCache(this._cacheLimit);
						}
					}
				}
				return this._cache;
			}
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0004B734 File Offset: 0x0004A734
		public override void VerifyToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			UsernameToken usernameToken = token as UsernameToken;
			if (usernameToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE561", new object[] { typeof(UsernameToken).FullName }), "token");
			}
			string text = this.AuthenticateToken(usernameToken);
			if (text == null || text.Length == 0)
			{
				UsernameToken usernameToken2 = this.TokenCache[usernameToken.Username] as UsernameToken;
				if (usernameToken2 != null && usernameToken2 != null && usernameToken2.Password != null && usernameToken2.Password.Length > 0)
				{
					text = usernameToken2.Password;
				}
			}
			this.VerifyPassword(usernameToken, text);
			usernameToken.SetAuthenticatedPassword(text);
		}

		// Token: 0x040009B2 RID: 2482
		private string _label = "WS-Security";

		// Token: 0x040009B3 RID: 2483
		private int _cacheLimit = 2048;

		// Token: 0x040009B4 RID: 2484
		private MRUSecurityTokenCache _cache;

		// Token: 0x040009B5 RID: 2485
		private TimeSpan _replayWindow = TimeSpan.FromMinutes(5.0);

		// Token: 0x040009B6 RID: 2486
		private bool _enableReplayDetection;

		// Token: 0x040009B7 RID: 2487
		private NonceTable _nonceCache;
	}
}
