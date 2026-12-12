using System;
using System.Configuration;
using System.Text;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures the identity of a Web application. This class cannot be inherited.</summary>
	// Token: 0x02000706 RID: 1798
	public sealed class IdentitySection : ConfigurationSection
	{
		// Token: 0x060056D0 RID: 22224 RVA: 0x0012F5A8 File Offset: 0x0012D7A8
		static IdentitySection()
		{
			IdentitySection._properties.Add(IdentitySection._propImpersonate);
			IdentitySection._properties.Add(IdentitySection._propUserName);
			IdentitySection._properties.Add(IdentitySection._propPassword);
		}

		// Token: 0x060056D1 RID: 22225 RVA: 0x0012F64C File Offset: 0x0012D84C
		protected override object GetRuntimeObject()
		{
			if (!this._credentialsValidated)
			{
				object credentialsValidatedLock = this._credentialsValidatedLock;
				lock (credentialsValidatedLock)
				{
					if (!this._credentialsValidated)
					{
						this.ValidateCredentials();
						this._credentialsValidated = true;
					}
				}
			}
			return base.GetRuntimeObject();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.IdentitySection" /> class using default parameters.</summary>
		// Token: 0x060056D2 RID: 22226 RVA: 0x0012F6AC File Offset: 0x0012D8AC
		public IdentitySection()
		{
			this.impersonateCached = false;
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x060056D3 RID: 22227 RVA: 0x0012F6E1 File Offset: 0x0012D8E1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IdentitySection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether client impersonation is used on each request.</summary>
		/// <returns>
		///     <see langword="true" /> if client impersonation is used; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x060056D4 RID: 22228 RVA: 0x0012F6E8 File Offset: 0x0012D8E8
		// (set) Token: 0x060056D5 RID: 22229 RVA: 0x0012F715 File Offset: 0x0012D915
		[ConfigurationProperty("impersonate", DefaultValue = false)]
		public bool Impersonate
		{
			get
			{
				if (!this.impersonateCached)
				{
					this.impersonateCache = (bool)base[IdentitySection._propImpersonate];
					this.impersonateCached = true;
				}
				return this.impersonateCache;
			}
			set
			{
				base[IdentitySection._propImpersonate] = value;
				this.impersonateCache = value;
			}
		}

		/// <summary>Gets or sets a value indicating the user name to use for impersonation.</summary>
		/// <returns>The user name to use for impersonation. </returns>
		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x060056D6 RID: 22230 RVA: 0x0012F72F File Offset: 0x0012D92F
		// (set) Token: 0x060056D7 RID: 22231 RVA: 0x0012F741 File Offset: 0x0012D941
		[ConfigurationProperty("userName", DefaultValue = "")]
		public string UserName
		{
			get
			{
				return (string)base[IdentitySection._propUserName];
			}
			set
			{
				base[IdentitySection._propUserName] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the password to use for impersonation. </summary>
		/// <returns>The password to use for impersonation. </returns>
		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x060056D8 RID: 22232 RVA: 0x0012F74F File Offset: 0x0012D94F
		// (set) Token: 0x060056D9 RID: 22233 RVA: 0x0012F761 File Offset: 0x0012D961
		[ConfigurationProperty("password", DefaultValue = "")]
		public string Password
		{
			get
			{
				return (string)base[IdentitySection._propPassword];
			}
			set
			{
				base[IdentitySection._propPassword] = value;
			}
		}

		// Token: 0x060056DA RID: 22234 RVA: 0x0012F770 File Offset: 0x0012D970
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			IdentitySection identitySection = parentElement as IdentitySection;
			if (identitySection != null)
			{
				this._impersonateTokenRef = identitySection._impersonateTokenRef;
				if (this.Impersonate)
				{
					this.UserName = null;
					this.Password = null;
					this._impersonateTokenRef = new ImpersonateTokenRef(IntPtr.Zero);
				}
				this.impersonateCached = false;
				this._credentialsValidated = false;
			}
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x0012F7D0 File Offset: 0x0012D9D0
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			IdentitySection identitySection = sourceElement as IdentitySection;
			if (this.Impersonate != identitySection.Impersonate)
			{
				this.Impersonate = identitySection.Impersonate;
			}
			if (this.Impersonate && (identitySection.ElementInformation.Properties[IdentitySection._propUserName.Name].IsModified || identitySection.ElementInformation.Properties[IdentitySection._propPassword.Name].IsModified))
			{
				this.UserName = identitySection.UserName;
				this.Password = identitySection.Password;
			}
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x0012F86C File Offset: 0x0012DA6C
		private void ValidateCredentials()
		{
			this._username = this.UserName;
			this._password = this.Password;
			if (!HandlerBase.CheckAndReadRegistryValue(ref this._username, false))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_registry_config"), base.ElementInformation.Source, base.ElementInformation.LineNumber);
			}
			if (!HandlerBase.CheckAndReadRegistryValue(ref this._password, false))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_registry_config"), base.ElementInformation.Source, base.ElementInformation.LineNumber);
			}
			if (this._username != null && this._username.Length < 1)
			{
				this._username = null;
			}
			if (this._username != null && this.Impersonate)
			{
				if (this._password == null)
				{
					this._password = string.Empty;
				}
			}
			else if (this._password != null && this._username == null && this._password.Length > 0 && this.Impersonate)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_credentials"), base.ElementInformation.Properties["password"].Source, base.ElementInformation.Properties["password"].LineNumber);
			}
			if (!this.Impersonate || !(this.ImpersonateToken == IntPtr.Zero) || this._username == null)
			{
				return;
			}
			if (this.error.Length > 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_credentials_2", new object[] { this.error }), base.ElementInformation.Properties["userName"].Source, base.ElementInformation.Properties["userName"].LineNumber);
			}
			throw new ConfigurationErrorsException(SR.GetString("Invalid_credentials"), base.ElementInformation.Properties["userName"].Source, base.ElementInformation.Properties["userName"].LineNumber);
		}

		// Token: 0x060056DD RID: 22237 RVA: 0x0012FA78 File Offset: 0x0012DC78
		private void InitializeToken()
		{
			this.error = string.Empty;
			IntPtr intPtr = IdentitySection.CreateUserToken(this._username, this._password, out this.error);
			this._impersonateTokenRef = new ImpersonateTokenRef(intPtr);
			if (!(this._impersonateTokenRef.Handle == IntPtr.Zero))
			{
				return;
			}
			if (this.error.Length > 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_credentials_2", new object[] { this.error }), base.ElementInformation.Properties["userName"].Source, base.ElementInformation.Properties["userName"].LineNumber);
			}
			throw new ConfigurationErrorsException(SR.GetString("Invalid_credentials"), base.ElementInformation.Properties["userName"].Source, base.ElementInformation.Properties["userName"].LineNumber);
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x060056DE RID: 22238 RVA: 0x0012FB73 File Offset: 0x0012DD73
		internal IntPtr ImpersonateToken
		{
			get
			{
				if (this._impersonateTokenRef.Handle == IntPtr.Zero && this._username != null && this.Impersonate)
				{
					this.InitializeToken();
				}
				return this._impersonateTokenRef.Handle;
			}
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x0012FBB0 File Offset: 0x0012DDB0
		internal static IntPtr CreateUserToken(string name, string password, out string error)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (VersionInfo.ExeName == "aspnet_wp")
			{
				byte[] array = new byte[IntPtr.Size];
				byte[] bytes = Encoding.Unicode.GetBytes(name + "\t" + password);
				byte[] array2 = new byte[bytes.Length + 2];
				Buffer.BlockCopy(bytes, 0, array2, 0, bytes.Length);
				if (UnsafeNativeMethods.PMCallISAPI(IntPtr.Zero, UnsafeNativeMethods.CallISAPIFunc.GenerateToken, array2, array2.Length, array, array.Length) == 1)
				{
					long num = 0L;
					for (int i = 0; i < IntPtr.Size; i++)
					{
						num = num * 256L + (long)((ulong)array[i]);
					}
					intPtr = (IntPtr)num;
				}
			}
			if (intPtr == IntPtr.Zero)
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				intPtr = UnsafeNativeMethods.CreateUserToken(name, password, 1, stringBuilder, 256);
				error = stringBuilder.ToString();
				if (intPtr != IntPtr.Zero)
				{
				}
			}
			else
			{
				error = string.Empty;
			}
			intPtr == IntPtr.Zero;
			return intPtr;
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x060056E0 RID: 22240 RVA: 0x0012FCAC File Offset: 0x0012DEAC
		internal ContextInformation ProtectedEvaluationContext
		{
			get
			{
				return base.EvaluationContext;
			}
		}

		// Token: 0x04002E20 RID: 11808
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E21 RID: 11809
		private static readonly ConfigurationProperty _propImpersonate = new ConfigurationProperty("impersonate", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002E22 RID: 11810
		private static readonly ConfigurationProperty _propUserName = new ConfigurationProperty("userName", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002E23 RID: 11811
		private static readonly ConfigurationProperty _propPassword = new ConfigurationProperty("password", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002E24 RID: 11812
		private ImpersonateTokenRef _impersonateTokenRef = new ImpersonateTokenRef(IntPtr.Zero);

		// Token: 0x04002E25 RID: 11813
		private string _username;

		// Token: 0x04002E26 RID: 11814
		private string _password;

		// Token: 0x04002E27 RID: 11815
		private bool impersonateCache;

		// Token: 0x04002E28 RID: 11816
		private bool impersonateCached;

		// Token: 0x04002E29 RID: 11817
		private bool _credentialsValidated;

		// Token: 0x04002E2A RID: 11818
		private object _credentialsValidatedLock = new object();

		// Token: 0x04002E2B RID: 11819
		private string error = string.Empty;
	}
}
