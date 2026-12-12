using System;
using System.Security.Cryptography;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x0200060B RID: 1547
	internal sealed class MachineKeyCryptoAlgorithmFactory : ICryptoAlgorithmFactory
	{
		// Token: 0x06004DB7 RID: 19895 RVA: 0x0010DAEF File Offset: 0x0010BCEF
		public MachineKeyCryptoAlgorithmFactory(MachineKeySection machineKeySection)
		{
			this._machineKeySection = machineKeySection;
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x0010DAFE File Offset: 0x0010BCFE
		public SymmetricAlgorithm GetEncryptionAlgorithm()
		{
			if (this._encryptionAlgorithmFactory == null)
			{
				this._encryptionAlgorithmFactory = this.GetEncryptionAlgorithmFactory();
			}
			return this._encryptionAlgorithmFactory();
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x0010DB1F File Offset: 0x0010BD1F
		private Func<SymmetricAlgorithm> GetEncryptionAlgorithmFactory()
		{
			return this.GetGenericAlgorithmFactory<SymmetricAlgorithm>("decryption", this._machineKeySection.GetDecryptionAttributeSkipValidation(), delegate(string algorithmName)
			{
				if (algorithmName == "AES" || algorithmName == "Auto")
				{
					return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateAes);
				}
				if (algorithmName == "DES")
				{
					return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateDES);
				}
				if (!(algorithmName == "3DES"))
				{
					return null;
				}
				return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateTripleDES);
			}, "Wrong_decryption_enum");
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x0010DB5B File Offset: 0x0010BD5B
		public KeyedHashAlgorithm GetValidationAlgorithm()
		{
			if (this._validationAlgorithmFactory == null)
			{
				this._validationAlgorithmFactory = this.GetValidationAlgorithmFactory();
			}
			return this._validationAlgorithmFactory();
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x0010DB7C File Offset: 0x0010BD7C
		private Func<KeyedHashAlgorithm> GetValidationAlgorithmFactory()
		{
			return this.GetGenericAlgorithmFactory<KeyedHashAlgorithm>("validation", this._machineKeySection.GetValidationAttributeSkipValidation(), delegate(string algorithmName)
			{
				if (algorithmName == "SHA1")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA1);
				}
				if (algorithmName == "HMACSHA256")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA256);
				}
				if (algorithmName == "HMACSHA384")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA384);
				}
				if (!(algorithmName == "HMACSHA512"))
				{
					return null;
				}
				return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA512);
			}, "Wrong_validation_enum_FX45");
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x0010DBB8 File Offset: 0x0010BDB8
		private Func<TResult> GetGenericAlgorithmFactory<TResult>(string configAttributeName, string configAttributeValue, Func<string, Func<TResult>> switchStatement, string errorResourceString) where TResult : class, IDisposable
		{
			Func<TResult> func;
			if (configAttributeValue != null && configAttributeValue.StartsWith("alg:", StringComparison.Ordinal))
			{
				string algorithmName = configAttributeValue.Substring("alg:".Length);
				func = delegate
				{
					TResult tresult2;
					using (new ApplicationImpersonationContext())
					{
						tresult2 = (TResult)((object)CryptoConfig.CreateFromName(algorithmName));
					}
					return tresult2;
				};
			}
			else
			{
				func = switchStatement(configAttributeValue);
			}
			Exception ex = null;
			try
			{
				if (func != null)
				{
					TResult tresult = func();
					if (tresult != null)
					{
						tresult.Dispose();
						return func;
					}
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString(errorResourceString), ex, this._machineKeySection.ElementInformation.Properties[configAttributeName]);
		}

		// Token: 0x0400296C RID: 10604
		private Func<SymmetricAlgorithm> _encryptionAlgorithmFactory;

		// Token: 0x0400296D RID: 10605
		private readonly MachineKeySection _machineKeySection;

		// Token: 0x0400296E RID: 10606
		private Func<KeyedHashAlgorithm> _validationAlgorithmFactory;
	}
}
