using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Utility;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200023E RID: 574
	public class UsernameToken : SecurityToken, IMutableSecurityToken, IDerivableToken
	{
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0004A28C File Offset: 0x0004928C
		public override IIdentity Identity
		{
			get
			{
				if (this.Principal != null)
				{
					return this.Principal.Identity;
				}
				return new GenericIdentity(this._username);
			}
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0004A2AD File Offset: 0x000492AD
		public UsernameToken(string username, string password)
			: this(username, password, PasswordOption.SendHashed)
		{
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0004A2B8 File Offset: 0x000492B8
		public UsernameToken(string username, string password, PasswordOption passwordOption)
		{
			this._anyElements = new ElementList();
			this._passwordOption = PasswordOption.SendHashed;
			base..ctor("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken");
			if (username == null || username.Length == 0)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null || password.Length == 0)
			{
				throw new ArgumentNullException("password");
			}
			this._username = username;
			this._password = password;
			this._passwordOption = passwordOption;
			this._nonce = new Nonce(16);
			this._created = new Created(DateTime.Now);
			ISecurityTokenManager securityTokenManager = WebServicesConfiguration.SecurityConfiguration.SecurityTokenManagers["http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken"] as ISecurityTokenManager;
			if (securityTokenManager is UsernameTokenManager)
			{
				this._label = ((UsernameTokenManager)securityTokenManager).Label;
			}
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0004A373 File Offset: 0x00049373
		public UsernameToken(XmlElement element)
		{
			this._anyElements = new ElementList();
			this._passwordOption = PasswordOption.SendHashed;
			base..ctor(element, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken");
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0004A394 File Offset: 0x00049394
		private UsernameToken(UsernameToken other)
		{
			this._anyElements = new ElementList();
			this._passwordOption = PasswordOption.SendHashed;
			base..ctor("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken");
			foreach (object obj in other._anyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				this._anyElements.Add(xmlElement);
			}
			this._created = other._created;
			this._nonce = other._nonce;
			this._password = other._password;
			this._authenticatedPassword = other._authenticatedPassword;
			this._passwordOption = other._passwordOption;
			this._passwordDigest = other.PasswordDigest;
			this._username = other._username;
			this._label = other._label;
			this.Principal = other.Principal;
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0004A47C File Offset: 0x0004947C
		public byte[] KeyBytes
		{
			get
			{
				return ((SymmetricKeyAlgorithm)this.Key).KeyBytes;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0004A48E File Offset: 0x0004948E
		public ElementList AnyElements
		{
			get
			{
				return this._anyElements;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0004A498 File Offset: 0x00049498
		private string AuthenticatedPassword
		{
			get
			{
				string text = null;
				if (this._password != null && this._password.Length > 0)
				{
					text = this._password;
				}
				else if (this._authenticatedPassword != null && this._authenticatedPassword.Length > 0)
				{
					text = this._authenticatedPassword;
				}
				return text;
			}
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0004A4E4 File Offset: 0x000494E4
		private void CheckValid()
		{
			if (this._username == null || this._username.Length == 0)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
			}
			if (this._passwordOption == PasswordOption.SendHashed)
			{
				if (this._nonce == null || this.Created == DateTime.MinValue)
				{
					throw new FormatException(SR.GetString("WSE2439"));
				}
			}
			else if (this._passwordOption == PasswordOption.SendPlainText && this._password == null)
			{
				throw new FormatException("The incoming Username token must contain password if the password option is set to be SendPlainText.");
			}
			if (this.Created != DateTime.MinValue && DateTime.Now < this.Created.Subtract(WebServicesConfiguration.SecurityConfiguration.TimeToleranceInSeconds))
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0004A5AB File Offset: 0x000495AB
		IMutableSecurityToken IMutableSecurityToken.Clone()
		{
			return new UsernameToken(this);
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0004A5B3 File Offset: 0x000495B3
		public DateTime Created
		{
			get
			{
				if (this._created == null)
				{
					return DateTime.MinValue;
				}
				return this._created.Value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0004A5D0 File Offset: 0x000495D0
		private PSHA1 DerivedKeyGenerator
		{
			get
			{
				if (this._nonce != null && this.AuthenticatedPassword != null && DateTime.MinValue != this.Created)
				{
					byte[] array = Convert.FromBase64String(this._nonce.Value);
					byte[] bytes = Encoding.UTF8.GetBytes(this.Created.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
					byte[] bytes2 = Encoding.UTF8.GetBytes(this.AuthenticatedPassword);
					byte[] array2 = new byte[array.Length + bytes.Length];
					array.CopyTo(array2, 0);
					bytes.CopyTo(array2, array.Length);
					return new PSHA1(bytes2, this._label, array2);
				}
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, new InvalidOperationException(SR.GetString("WSE542")));
			}
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0004A6A0 File Offset: 0x000496A0
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			UsernameToken usernameToken = (UsernameToken)token;
			if (!(usernameToken.Username == this.Username) || usernameToken.PasswordOption != this.PasswordOption)
			{
				return false;
			}
			if (this.AuthenticatedPassword != null)
			{
				return this.AuthenticatedPassword == usernameToken.AuthenticatedPassword;
			}
			return Utility.CompareArray(this._passwordDigest, usernameToken._passwordDigest);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0004A715 File Offset: 0x00049715
		public override int GetHashCode()
		{
			return this.Username.GetHashCode();
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0004A724 File Offset: 0x00049724
		public static byte[] ComputePasswordDigest(byte[] nonce, DateTime created, string secret)
		{
			if (nonce == null || nonce.Length == 0)
			{
				throw new ArgumentNullException("nonce");
			}
			if (secret == null)
			{
				throw new ArgumentNullException("secret");
			}
			byte[] bytes = Encoding.UTF8.GetBytes(XmlConvert.ToString(created.ToUniversalTime(), "yyyy-MM-ddTHH:mm:ssZ"));
			byte[] bytes2 = Encoding.UTF8.GetBytes(secret);
			byte[] array = new byte[nonce.Length + bytes.Length + bytes2.Length];
			Array.Copy(nonce, array, nonce.Length);
			Array.Copy(bytes, 0, array, nonce.Length, bytes.Length);
			Array.Copy(bytes2, 0, array, nonce.Length + bytes.Length, bytes2.Length);
			return UsernameToken.Hash(array);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0004A7BC File Offset: 0x000497BC
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "UsernameToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (this.Id != null && this.Id.Length != 0)
			{
				xmlElement.SetAttribute("xmlns:wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlElement.SetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd", this.Id);
			}
			XmlElement xmlElement2 = document.CreateElement("wsse", "Username", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			xmlElement2.InnerText = this._username;
			xmlElement.AppendChild(xmlElement2);
			if (this.AuthenticatedPassword != null && this.AuthenticatedPassword.Length != 0 && this.PasswordOption != PasswordOption.SendNone)
			{
				xmlElement2 = document.CreateElement("wsse", "Password", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
				if (this._passwordOption == PasswordOption.SendHashed)
				{
					this._passwordDigest = UsernameToken.ComputePasswordDigest(this._nonce.GetValueBytes(), this.Created, this.AuthenticatedPassword);
					xmlElement2.SetAttribute("Type", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest");
					xmlElement2.InnerText = Convert.ToBase64String(this._passwordDigest);
					xmlElement.AppendChild(xmlElement2);
				}
				else
				{
					xmlElement2.SetAttribute("Type", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText");
					xmlElement2.InnerText = this.AuthenticatedPassword;
					xmlElement.AppendChild(xmlElement2);
				}
			}
			xmlElement.AppendChild(this._nonce.GetXml(document));
			if (this._created != null)
			{
				xmlElement.AppendChild(this._created.GetXml(document));
			}
			foreach (object obj in this._anyElements)
			{
				XmlElement xmlElement3 = (XmlElement)obj;
				xmlElement.AppendChild(document.ImportNode(xmlElement3, true));
			}
			Interlocked.Exchange(ref this._hasMutated, 0);
			return xmlElement;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0004A99C File Offset: 0x0004999C
		private static byte[] Hash(byte[] value)
		{
			return SHA1.Create().ComputeHash(value);
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0004A9AC File Offset: 0x000499AC
		public override KeyAlgorithm Key
		{
			get
			{
				if (this._key == null)
				{
					this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
					this._key.KeyBytes = this.DerivedKeyGenerator.GetKeyBytes(0, this._key.KeySize >> 3);
				}
				return this._key;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0004AA0A File Offset: 0x00049A0A
		public override bool IsCurrent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0004AA0D File Offset: 0x00049A0D
		public override bool IsExpired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0004AA10 File Offset: 0x00049A10
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0004AA18 File Offset: 0x00049A18
		public string Label
		{
			get
			{
				return this._label;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("Label");
				}
				this._label = value;
				this._key = null;
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0004AA40 File Offset: 0x00049A40
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "UsernameToken" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "UsernameToken", element.LocalName, element.NamespaceURI }));
			}
			if (element.HasAttributes)
			{
				foreach (object obj in element.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					if (xmlAttribute.LocalName == "Id" && xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
					{
						this.Id = xmlAttribute.InnerText;
					}
				}
			}
			this._anyElements = new ElementList();
			this._created = null;
			this._nonce = null;
			this._username = null;
			this._password = null;
			this._passwordDigest = null;
			this._passwordOption = PasswordOption.SendNone;
			this._key = null;
			if (element.HasChildNodes)
			{
				foreach (object obj2 in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement != null)
						{
							if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
							{
								string localName;
								if ((localName = xmlElement.LocalName) != null)
								{
									if (localName == "Username")
									{
										this._username = Utility.GetNodeText(xmlElement, true);
										continue;
									}
									if (!(localName == "Password"))
									{
										if (localName == "Nonce")
										{
											if (this._nonce != null)
											{
												throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
											}
											try
											{
												this._nonce = new Nonce(xmlElement);
												continue;
											}
											catch (Exception ex)
											{
												throw new SecurityFormatException(SecurityFormatException.InvalidNonce, ex);
											}
										}
									}
									else
									{
										string text = xmlElement.GetAttribute("Type");
										if (text.Length == 0)
										{
											text = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText";
										}
										if (text == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText")
										{
											this._password = Utility.GetNodeText(xmlElement, true);
											this._passwordOption = PasswordOption.SendPlainText;
											continue;
										}
										if (text == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest")
										{
											this._passwordDigest = Convert.FromBase64String(Utility.GetNodeText(xmlElement, true));
											this._passwordOption = PasswordOption.SendHashed;
											continue;
										}
										throw new SecurityFormatException(SR.GetString("WSE530", new object[] { text }));
									}
								}
								this._anyElements.Add(xmlElement);
							}
							else
							{
								if (!(xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"))
								{
									this._anyElements.Add(xmlElement);
									break;
								}
								string localName2;
								if ((localName2 = xmlElement.LocalName) != null && localName2 == "Created")
								{
									try
									{
										this._created = new Created(xmlElement);
										continue;
									}
									catch (Exception ex2)
									{
										throw new SecurityFormatException(SecurityFormatException.InvalidCreated, ex2);
									}
								}
								this._anyElements.Add(xmlElement);
							}
						}
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0004ADD4 File Offset: 0x00049DD4
		public void Mutate()
		{
			if (this._hasMutated == 0)
			{
				this._created = new Created(DateTime.Now);
				this._nonce = new Nonce(16);
				this._key = null;
				this._passwordDigest = null;
				Interlocked.Exchange(ref this._hasMutated, 1);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0004AE21 File Offset: 0x00049E21
		public byte[] Nonce
		{
			get
			{
				if (this._nonce != null)
				{
					return this._nonce.GetValueBytes();
				}
				return null;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0004AE38 File Offset: 0x00049E38
		internal string NonceString
		{
			get
			{
				if (this._nonce != null)
				{
					return this._nonce.Value;
				}
				return null;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0004AE4F File Offset: 0x00049E4F
		public string Password
		{
			get
			{
				return this._password;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0004AE57 File Offset: 0x00049E57
		public byte[] PasswordDigest
		{
			get
			{
				if (this._passwordDigest != null)
				{
					return this._passwordDigest.Clone() as byte[];
				}
				return null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0004AE73 File Offset: 0x00049E73
		public PasswordOption PasswordOption
		{
			get
			{
				return this._passwordOption;
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0004AE7B File Offset: 0x00049E7B
		internal void SetAuthenticatedPassword(string authenticatedPassword)
		{
			this._authenticatedPassword = authenticatedPassword;
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0004AE84 File Offset: 0x00049E84
		public override bool SupportsDataEncryption
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0004AE87 File Offset: 0x00049E87
		public override bool SupportsDigitalSignature
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0004AE8A File Offset: 0x00049E8A
		public string Username
		{
			get
			{
				return this._username;
			}
		}

		// Token: 0x040009A7 RID: 2471
		private ElementList _anyElements;

		// Token: 0x040009A8 RID: 2472
		private Created _created;

		// Token: 0x040009A9 RID: 2473
		private Nonce _nonce;

		// Token: 0x040009AA RID: 2474
		private string _password;

		// Token: 0x040009AB RID: 2475
		private string _authenticatedPassword;

		// Token: 0x040009AC RID: 2476
		private PasswordOption _passwordOption;

		// Token: 0x040009AD RID: 2477
		private byte[] _passwordDigest;

		// Token: 0x040009AE RID: 2478
		private string _username;

		// Token: 0x040009AF RID: 2479
		private int _hasMutated;

		// Token: 0x040009B0 RID: 2480
		private SymmetricKeyAlgorithm _key;

		// Token: 0x040009B1 RID: 2481
		private string _label;
	}
}
