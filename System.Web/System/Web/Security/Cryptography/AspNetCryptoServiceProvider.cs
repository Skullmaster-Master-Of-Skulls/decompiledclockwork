using System;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x020005FD RID: 1533
	internal sealed class AspNetCryptoServiceProvider : ICryptoServiceProvider
	{
		// Token: 0x06004D7C RID: 19836 RVA: 0x0010D188 File Offset: 0x0010B388
		internal AspNetCryptoServiceProvider(MachineKeySection machineKeySection = null, ICryptoAlgorithmFactory cryptoAlgorithmFactory = null, IMasterKeyProvider masterKeyProvider = null, IDataProtectorFactory dataProtectorFactory = null, KeyDerivationFunction keyDerivationFunction = null)
		{
			this._machineKeySection = machineKeySection;
			this._cryptoAlgorithmFactory = cryptoAlgorithmFactory;
			this._masterKeyProvider = masterKeyProvider;
			this._dataProtectorFactory = dataProtectorFactory;
			this._keyDerivationFunction = keyDerivationFunction;
			this.IsDefaultProvider = machineKeySection != null && machineKeySection.CompatibilityMode >= MachineKeyCompatibilityMode.Framework45;
			this._isDataProtectorEnabled = machineKeySection != null && !string.IsNullOrWhiteSpace(machineKeySection.DataProtectorType);
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06004D7D RID: 19837 RVA: 0x0010D1F2 File Offset: 0x0010B3F2
		internal static AspNetCryptoServiceProvider Instance
		{
			get
			{
				return AspNetCryptoServiceProvider._singleton.Value;
			}
		}

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06004D7E RID: 19838 RVA: 0x0010D1FE File Offset: 0x0010B3FE
		// (set) Token: 0x06004D7F RID: 19839 RVA: 0x0010D206 File Offset: 0x0010B406
		internal bool IsDefaultProvider { get; private set; }

		// Token: 0x06004D80 RID: 19840 RVA: 0x0010D210 File Offset: 0x0010B410
		public ICryptoService GetCryptoService(Purpose purpose, CryptoServiceOptions options = CryptoServiceOptions.None)
		{
			ICryptoService cryptoService;
			if (this._isDataProtectorEnabled && options == CryptoServiceOptions.None)
			{
				cryptoService = this.GetDataProtectorCryptoService(purpose);
			}
			else
			{
				cryptoService = this.GetNetFXCryptoService(purpose, options);
			}
			return new HomogenizingCryptoServiceWrapper(cryptoService);
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x0010D241 File Offset: 0x0010B441
		private DataProtectorCryptoService GetDataProtectorCryptoService(Purpose purpose)
		{
			return new DataProtectorCryptoService(this._dataProtectorFactory, purpose);
		}

		// Token: 0x06004D82 RID: 19842 RVA: 0x0010D250 File Offset: 0x0010B450
		private NetFXCryptoService GetNetFXCryptoService(Purpose purpose, CryptoServiceOptions options)
		{
			CryptographicKey derivedEncryptionKey = purpose.GetDerivedEncryptionKey(this._masterKeyProvider, this._keyDerivationFunction);
			CryptographicKey derivedValidationKey = purpose.GetDerivedValidationKey(this._masterKeyProvider, this._keyDerivationFunction);
			return new NetFXCryptoService(this._cryptoAlgorithmFactory, derivedEncryptionKey, derivedValidationKey, options == CryptoServiceOptions.CacheableOutput);
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x0010D294 File Offset: 0x0010B494
		private static AspNetCryptoServiceProvider GetSingletonCryptoServiceProvider()
		{
			MachineKeySection applicationConfig = MachineKeySection.GetApplicationConfig();
			return new AspNetCryptoServiceProvider(applicationConfig, new MachineKeyCryptoAlgorithmFactory(applicationConfig), new MachineKeyMasterKeyProvider(applicationConfig, null, null, null, null), new MachineKeyDataProtectorFactory(applicationConfig), new KeyDerivationFunction(SP800_108.DeriveKey));
		}

		// Token: 0x04002955 RID: 10581
		private static readonly Lazy<AspNetCryptoServiceProvider> _singleton = new Lazy<AspNetCryptoServiceProvider>(new Func<AspNetCryptoServiceProvider>(AspNetCryptoServiceProvider.GetSingletonCryptoServiceProvider));

		// Token: 0x04002956 RID: 10582
		private readonly ICryptoAlgorithmFactory _cryptoAlgorithmFactory;

		// Token: 0x04002957 RID: 10583
		private readonly IDataProtectorFactory _dataProtectorFactory;

		// Token: 0x04002958 RID: 10584
		private readonly bool _isDataProtectorEnabled;

		// Token: 0x04002959 RID: 10585
		private KeyDerivationFunction _keyDerivationFunction;

		// Token: 0x0400295A RID: 10586
		private readonly MachineKeySection _machineKeySection;

		// Token: 0x0400295B RID: 10587
		private readonly IMasterKeyProvider _masterKeyProvider;
	}
}
