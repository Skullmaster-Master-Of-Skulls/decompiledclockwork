using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000258 RID: 600
	public class CmsAuthenticatedDataStreamGenerator : CmsAuthenticatedGenerator
	{
		// Token: 0x06000E8E RID: 3726 RVA: 0x000395DC File Offset: 0x000385DC
		public CmsAuthenticatedDataStreamGenerator()
		{
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000395F0 File Offset: 0x000385F0
		public CmsAuthenticatedDataStreamGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00039604 File Offset: 0x00038604
		public void SetBufferSize(int bufferSize)
		{
			this._bufferSize = bufferSize;
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00039618 File Offset: 0x00038618
		public void SetBerEncodeRecipients(bool berEncodeRecipientSet)
		{
			this._berEncodeRecipientSet = berEncodeRecipientSet;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0003962C File Offset: 0x0003862C
		private Stream Open(Stream outStr, string macOid, CipherKeyGenerator keyGen)
		{
			byte[] array = keyGen.GenerateKey();
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(macOid, array);
			Asn1Encodable asn1Encodable = this.GenerateAsn1Parameters(macOid, array);
			ICipherParameters cipherParameters;
			AlgorithmIdentifier algorithmIdentifier = this.GetAlgorithmIdentifier(macOid, keyParameter, asn1Encodable, out cipherParameters);
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.recipientInfoGenerators)
			{
				RecipientInfoGenerator recipientInfoGenerator = (RecipientInfoGenerator)obj;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { recipientInfoGenerator.Generate(keyParameter, this.rand) });
				}
				catch (InvalidKeyException ex)
				{
					throw new CmsException("key inappropriate for algorithm.", ex);
				}
				catch (GeneralSecurityException ex2)
				{
					throw new CmsException("error making encrypted content.", ex2);
				}
			}
			return this.Open(outStr, algorithmIdentifier, keyParameter, asn1EncodableVector);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00039744 File Offset: 0x00038744
		protected Stream Open(Stream outStr, AlgorithmIdentifier macAlgId, ICipherParameters cipherParameters, Asn1EncodableVector recipientInfos)
		{
			Stream stream3;
			try
			{
				BerSequenceGenerator berSequenceGenerator = new BerSequenceGenerator(outStr);
				berSequenceGenerator.AddObject(CmsObjectIdentifiers.AuthenticatedData);
				BerSequenceGenerator berSequenceGenerator2 = new BerSequenceGenerator(berSequenceGenerator.GetRawOutputStream(), 0, true);
				berSequenceGenerator2.AddObject(new DerInteger(AuthenticatedData.CalculateVersion(null)));
				Stream rawOutputStream = berSequenceGenerator2.GetRawOutputStream();
				Asn1Generator asn1Generator = (this._berEncodeRecipientSet ? new BerSetGenerator(rawOutputStream) : new DerSetGenerator(rawOutputStream));
				foreach (object obj in recipientInfos)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					asn1Generator.AddObject(asn1Encodable);
				}
				asn1Generator.Close();
				berSequenceGenerator2.AddObject(macAlgId);
				BerSequenceGenerator berSequenceGenerator3 = new BerSequenceGenerator(rawOutputStream);
				berSequenceGenerator3.AddObject(CmsObjectIdentifiers.Data);
				Stream stream = CmsUtilities.CreateBerOctetOutputStream(berSequenceGenerator3.GetRawOutputStream(), 0, false, this._bufferSize);
				IMac mac = MacUtilities.GetMac(macAlgId.Algorithm);
				mac.Init(cipherParameters);
				Stream stream2 = new TeeOutputStream(stream, new MacOutputStream(mac));
				stream3 = new CmsAuthenticatedDataStreamGenerator.CmsAuthenticatedDataOutputStream(stream2, mac, berSequenceGenerator, berSequenceGenerator2, berSequenceGenerator3);
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("couldn't create cipher.", ex);
			}
			catch (InvalidKeyException ex2)
			{
				throw new CmsException("key invalid in message.", ex2);
			}
			catch (IOException ex3)
			{
				throw new CmsException("exception decoding algorithm parameters.", ex3);
			}
			return stream3;
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000398E4 File Offset: 0x000388E4
		public Stream Open(Stream outStr, string encryptionOid)
		{
			CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
			keyGenerator.Init(new KeyGenerationParameters(this.rand, keyGenerator.DefaultStrength));
			return this.Open(outStr, encryptionOid, keyGenerator);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00039918 File Offset: 0x00038918
		public Stream Open(Stream outStr, string encryptionOid, int keySize)
		{
			CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
			keyGenerator.Init(new KeyGenerationParameters(this.rand, keySize));
			return this.Open(outStr, encryptionOid, keyGenerator);
		}

		// Token: 0x04000924 RID: 2340
		private int _bufferSize;

		// Token: 0x04000925 RID: 2341
		private bool _berEncodeRecipientSet;

		// Token: 0x02000259 RID: 601
		private class CmsAuthenticatedDataOutputStream : BaseOutputStream
		{
			// Token: 0x06000E96 RID: 3734 RVA: 0x00039948 File Offset: 0x00038948
			public CmsAuthenticatedDataOutputStream(Stream macStream, IMac mac, BerSequenceGenerator cGen, BerSequenceGenerator authGen, BerSequenceGenerator eiGen)
			{
				this.macStream = macStream;
				this.mac = mac;
				this.cGen = cGen;
				this.authGen = authGen;
				this.eiGen = eiGen;
			}

			// Token: 0x06000E97 RID: 3735 RVA: 0x00039980 File Offset: 0x00038980
			public override void WriteByte(byte b)
			{
				this.macStream.WriteByte(b);
			}

			// Token: 0x06000E98 RID: 3736 RVA: 0x0003999C File Offset: 0x0003899C
			public override void Write(byte[] bytes, int off, int len)
			{
				this.macStream.Write(bytes, off, len);
			}

			// Token: 0x06000E99 RID: 3737 RVA: 0x000399B8 File Offset: 0x000389B8
			public override void Close()
			{
				Platform.Dispose(this.macStream);
				this.eiGen.Close();
				byte[] array = MacUtilities.DoFinal(this.mac);
				this.authGen.AddObject(new DerOctetString(array));
				this.authGen.Close();
				this.cGen.Close();
				base.Close();
			}

			// Token: 0x04000926 RID: 2342
			private readonly Stream macStream;

			// Token: 0x04000927 RID: 2343
			private readonly IMac mac;

			// Token: 0x04000928 RID: 2344
			private readonly BerSequenceGenerator cGen;

			// Token: 0x04000929 RID: 2345
			private readonly BerSequenceGenerator authGen;

			// Token: 0x0400092A RID: 2346
			private readonly BerSequenceGenerator eiGen;
		}
	}
}
