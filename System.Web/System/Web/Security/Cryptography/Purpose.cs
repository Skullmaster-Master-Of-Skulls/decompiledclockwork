using System;
using System.Collections.Generic;
using System.IO;

namespace System.Web.Security.Cryptography
{
	// Token: 0x0200060D RID: 1549
	internal sealed class Purpose
	{
		// Token: 0x06004DC6 RID: 19910 RVA: 0x0010DEEB File Offset: 0x0010C0EB
		public Purpose(string primaryPurpose, params string[] specificPurposes)
			: this(primaryPurpose, specificPurposes, null, null)
		{
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x0010DEF7 File Offset: 0x0010C0F7
		internal Purpose(string primaryPurpose, string[] specificPurposes, CryptographicKey derivedEncryptionKey, CryptographicKey derivedValidationKey)
		{
			this.PrimaryPurpose = primaryPurpose;
			this.SpecificPurposes = specificPurposes ?? new string[0];
			this.DerivedEncryptionKey = derivedEncryptionKey;
			this.DerivedValidationKey = derivedValidationKey;
			this.SaveDerivedKeys = this.SpecificPurposes.Length == 0;
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x0010DF36 File Offset: 0x0010C136
		// (set) Token: 0x06004DC9 RID: 19913 RVA: 0x0010DF3E File Offset: 0x0010C13E
		internal CryptographicKey DerivedEncryptionKey { get; private set; }

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06004DCA RID: 19914 RVA: 0x0010DF47 File Offset: 0x0010C147
		// (set) Token: 0x06004DCB RID: 19915 RVA: 0x0010DF4F File Offset: 0x0010C14F
		internal CryptographicKey DerivedValidationKey { get; private set; }

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06004DCC RID: 19916 RVA: 0x0010DF58 File Offset: 0x0010C158
		// (set) Token: 0x06004DCD RID: 19917 RVA: 0x0010DF60 File Offset: 0x0010C160
		internal bool SaveDerivedKeys { get; set; }

		// Token: 0x06004DCE RID: 19918 RVA: 0x0010DF6C File Offset: 0x0010C16C
		internal Purpose AppendSpecificPurpose(string specificPurpose)
		{
			string[] array = new string[this.SpecificPurposes.Length + 1];
			Array.Copy(this.SpecificPurposes, array, this.SpecificPurposes.Length);
			array[array.Length - 1] = specificPurpose;
			return new Purpose(this.PrimaryPurpose, array);
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x0010DFB4 File Offset: 0x0010C1B4
		internal Purpose AppendSpecificPurposes(IList<string> specificPurposes)
		{
			if (specificPurposes == null || specificPurposes.Count == 0)
			{
				return this;
			}
			string[] array = new string[this.SpecificPurposes.Length + specificPurposes.Count];
			Array.Copy(this.SpecificPurposes, array, this.SpecificPurposes.Length);
			specificPurposes.CopyTo(array, this.SpecificPurposes.Length);
			return new Purpose(this.PrimaryPurpose, array);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x0010E014 File Offset: 0x0010C214
		public CryptographicKey GetDerivedEncryptionKey(IMasterKeyProvider masterKeyProvider, KeyDerivationFunction keyDerivationFunction)
		{
			CryptographicKey cryptographicKey = this.DerivedEncryptionKey;
			if (cryptographicKey == null)
			{
				CryptographicKey encryptionKey = masterKeyProvider.GetEncryptionKey();
				cryptographicKey = keyDerivationFunction(encryptionKey, this);
				if (this.SaveDerivedKeys)
				{
					this.DerivedEncryptionKey = cryptographicKey;
				}
			}
			return cryptographicKey;
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x0010E04C File Offset: 0x0010C24C
		public CryptographicKey GetDerivedValidationKey(IMasterKeyProvider masterKeyProvider, KeyDerivationFunction keyDerivationFunction)
		{
			CryptographicKey cryptographicKey = this.DerivedValidationKey;
			if (cryptographicKey == null)
			{
				CryptographicKey validationKey = masterKeyProvider.GetValidationKey();
				cryptographicKey = keyDerivationFunction(validationKey, this);
				if (this.SaveDerivedKeys)
				{
					this.DerivedValidationKey = cryptographicKey;
				}
			}
			return cryptographicKey;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x0010E084 File Offset: 0x0010C284
		internal void GetKeyDerivationParameters(out byte[] label, out byte[] context)
		{
			if (this._derivedKeyLabel == null)
			{
				this._derivedKeyLabel = CryptoUtil.SecureUTF8Encoding.GetBytes(this.PrimaryPurpose);
			}
			if (this._derivedKeyContext == null)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, CryptoUtil.SecureUTF8Encoding))
					{
						foreach (string text in this.SpecificPurposes)
						{
							binaryWriter.Write(text);
						}
						this._derivedKeyContext = memoryStream.ToArray();
					}
				}
			}
			label = this._derivedKeyLabel;
			context = this._derivedKeyContext;
		}

		// Token: 0x0400297D RID: 10621
		public static readonly Purpose AnonymousIdentificationModule_Ticket = new Purpose("AnonymousIdentificationModule.Ticket", new string[0]);

		// Token: 0x0400297E RID: 10622
		public static readonly Purpose AssemblyResourceLoader_WebResourceUrl = new Purpose("AssemblyResourceLoader.WebResourceUrl", new string[0]);

		// Token: 0x0400297F RID: 10623
		public static readonly Purpose FormsAuthentication_Ticket = new Purpose("FormsAuthentication.Ticket", new string[0]);

		// Token: 0x04002980 RID: 10624
		public static readonly Purpose WebForms_Page_PreviousPageID = new Purpose("WebForms.Page.PreviousPageID", new string[0]);

		// Token: 0x04002981 RID: 10625
		public static readonly Purpose RolePrincipal_Ticket = new Purpose("RolePrincipal.Ticket", new string[0]);

		// Token: 0x04002982 RID: 10626
		public static readonly Purpose ScriptResourceHandler_ScriptResourceUrl = new Purpose("ScriptResourceHandler.ScriptResourceUrl", new string[0]);

		// Token: 0x04002983 RID: 10627
		public static readonly Purpose WebForms_ClientScriptManager_EventValidation = new Purpose("WebForms.ClientScriptManager.EventValidation", new string[0]);

		// Token: 0x04002984 RID: 10628
		public static readonly Purpose WebForms_DetailsView_KeyTable = new Purpose("WebForms.DetailsView.KeyTable", new string[0]);

		// Token: 0x04002985 RID: 10629
		public static readonly Purpose WebForms_GridView_DataKeys = new Purpose("WebForms.GridView.DataKeys", new string[0]);

		// Token: 0x04002986 RID: 10630
		public static readonly Purpose WebForms_GridView_SortExpression = new Purpose("WebForms.GridView.SortExpression", new string[0]);

		// Token: 0x04002987 RID: 10631
		public static readonly Purpose WebForms_HiddenFieldPageStatePersister_ClientState = new Purpose("WebForms.HiddenFieldPageStatePersister.ClientState", new string[0]);

		// Token: 0x04002988 RID: 10632
		public static readonly Purpose WebForms_ScriptManager_HistoryState = new Purpose("WebForms.ScriptManager.HistoryState", new string[0]);

		// Token: 0x04002989 RID: 10633
		public static readonly Purpose WebForms_SessionPageStatePersister_ClientState = new Purpose("WebForms.SessionPageStatePersister.ClientState", new string[0]);

		// Token: 0x0400298A RID: 10634
		public static readonly Purpose User_MachineKey_Protect = new Purpose("User.MachineKey.Protect", new string[0]);

		// Token: 0x0400298B RID: 10635
		public static readonly Purpose User_ObjectStateFormatter_Serialize = new Purpose("User.ObjectStateFormatter.Serialize", new string[0]);

		// Token: 0x0400298C RID: 10636
		public readonly string PrimaryPurpose;

		// Token: 0x0400298D RID: 10637
		public readonly string[] SpecificPurposes;

		// Token: 0x0400298E RID: 10638
		private byte[] _derivedKeyLabel;

		// Token: 0x0400298F RID: 10639
		private byte[] _derivedKeyContext;
	}
}
