using System;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Configuration;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001F9 RID: 505
	public abstract class KeyAlgorithm
	{
		// Token: 0x06000E8D RID: 3725 RVA: 0x00041754 File Offset: 0x00040754
		public static KeyAlgorithm Create(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentNullException("name");
			}
			KeyAlgorithmElement keyAlgorithmElement = WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyAlgorithms.Item(name);
			Type type = null;
			if (keyAlgorithmElement != null)
			{
				type = keyAlgorithmElement.Type;
			}
			if (type == null)
			{
				return null;
			}
			return Activator.CreateInstance(type) as KeyAlgorithm;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000417AC File Offset: 0x000407AC
		public static void VerifyValidAlgorithm(string algorithm)
		{
			if (algorithm == null || algorithm.Length == 0)
			{
				throw new ArgumentNullException("algorithm");
			}
			if (WebServicesConfiguration.IsInitialized() && !WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyAlgorithms.Contains(algorithm))
			{
				throw new ArgumentException(SR.GetString("WSE2379", new object[] { algorithm }));
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0004180C File Offset: 0x0004080C
		private static object CreateFormatter(object typeOrName)
		{
			Type type = null;
			if (typeOrName == null)
			{
				return null;
			}
			if (typeOrName is string)
			{
				type = TypeHelper.GetType(typeOrName as string, false);
			}
			else if (typeOrName is Type)
			{
				type = (Type)typeOrName;
			}
			if (type == null)
			{
				return null;
			}
			return Activator.CreateInstance(type);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00041851 File Offset: 0x00040851
		public static object CreateEncryptionFormatter(string uri)
		{
			if (uri == null || uri.Length == 0)
			{
				throw new ArgumentNullException("uri");
			}
			return KeyAlgorithm.CreateFormatter(WebServicesConfiguration.SecurityConfiguration.Cryptography.EncryptionFormatters.Item(uri).Type);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00041888 File Offset: 0x00040888
		public static object CreateKeyExchangeFormatter(string uri)
		{
			if (uri == null || uri.Length == 0)
			{
				throw new ArgumentNullException("uri");
			}
			return KeyAlgorithm.CreateFormatter(WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyExchangeFormatters.Item(uri).Type);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000418BF File Offset: 0x000408BF
		public static object CreateSignatureFormatter(string uri)
		{
			if (uri == null || uri.Length == 0)
			{
				throw new ArgumentNullException("uri");
			}
			return KeyAlgorithm.CreateFormatter(WebServicesConfiguration.SecurityConfiguration.Cryptography.SignatureFormatters.Item(uri).Type);
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000E93 RID: 3731
		public abstract EncryptionFormatter EncryptionFormatter { get; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000E94 RID: 3732
		public abstract KeyExchangeFormatter KeyExchangeFormatter { get; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000E95 RID: 3733
		public abstract SignatureFormatter SignatureFormatter { get; }
	}
}
