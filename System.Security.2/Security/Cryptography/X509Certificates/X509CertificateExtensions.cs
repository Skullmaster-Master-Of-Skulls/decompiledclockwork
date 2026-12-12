using System;
using System.Reflection;
using System.Threading;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000069 RID: 105
	internal static class X509CertificateExtensions
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x00013DF6 File Offset: 0x00011FF6
		public static RSA GetRSAPublicKey(this X509Certificate2 certificate)
		{
			return CngLightup.GetRSAPublicKey(certificate);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00013DFE File Offset: 0x00011FFE
		public static RSA GetRSAPrivateKey(this X509Certificate2 certificate)
		{
			return CngLightup.GetRSAPrivateKey(certificate);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00013E06 File Offset: 0x00012006
		public static DSA GetDSAPublicKey(this X509Certificate2 certificate)
		{
			return CngLightup.GetDSAPublicKey(certificate);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00013E0E File Offset: 0x0001200E
		public static DSA GetDSAPrivateKey(this X509Certificate2 certificate)
		{
			return CngLightup.GetDSAPrivateKey(certificate);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00013E16 File Offset: 0x00012016
		public static AsymmetricAlgorithm GetECDsaPublicKey(this X509Certificate2 certificate)
		{
			return X509CertificateExtensions.s_getEcdsaPublicKey.Value(certificate);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00013E28 File Offset: 0x00012028
		public static AsymmetricAlgorithm GetECDsaPrivateKey(this X509Certificate2 certificate)
		{
			return X509CertificateExtensions.s_getEcdsaPrivateKey.Value(certificate);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00013E3C File Offset: 0x0001203C
		public static AsymmetricAlgorithm GetAnyPublicKey(this X509Certificate2 c)
		{
			AsymmetricAlgorithm asymmetricAlgorithm = c.GetRSAPublicKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			asymmetricAlgorithm = c.GetDSAPublicKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			asymmetricAlgorithm = c.GetECDsaPublicKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_KeyAlgorithm"));
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00013E7C File Offset: 0x0001207C
		private static Lazy<Func<X509Certificate2, T>> CreateLazyInvoker<T>(string algorithmName, bool isPublic) where T : AsymmetricAlgorithm
		{
			Func<Func<X509Certificate2, T>> func = delegate
			{
				string text = "System.Security.Cryptography.X509Certificates." + algorithmName + "CertificateExtensions, System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
				Type type = Type.GetType(text, false, false);
				if (type == null)
				{
					return (X509Certificate2 x509) => default(T);
				}
				string text2 = "Get" + algorithmName + (isPublic ? "Public" : "Private") + "Key";
				MethodInfo method = type.GetMethod(text2, BindingFlags.Static | BindingFlags.Public, null, new Type[] { typeof(X509Certificate2) }, null);
				return (Func<X509Certificate2, T>)method.CreateDelegate(typeof(Func<X509Certificate2, T>));
			};
			return new Lazy<Func<X509Certificate2, T>>(func, LazyThreadSafetyMode.PublicationOnly);
		}

		// Token: 0x040004A6 RID: 1190
		private static Lazy<Func<X509Certificate2, AsymmetricAlgorithm>> s_getEcdsaPublicKey = X509CertificateExtensions.CreateLazyInvoker<AsymmetricAlgorithm>("ECDsa", true);

		// Token: 0x040004A7 RID: 1191
		private static Lazy<Func<X509Certificate2, AsymmetricAlgorithm>> s_getEcdsaPrivateKey = X509CertificateExtensions.CreateLazyInvoker<AsymmetricAlgorithm>("ECDsa", false);
	}
}
