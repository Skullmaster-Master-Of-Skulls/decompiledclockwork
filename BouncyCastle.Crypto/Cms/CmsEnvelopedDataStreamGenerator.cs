using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000266 RID: 614
	public class CmsEnvelopedDataStreamGenerator : CmsEnvelopedGenerator
	{
		// Token: 0x06000ECF RID: 3791 RVA: 0x0003A624 File Offset: 0x00039624
		public CmsEnvelopedDataStreamGenerator()
		{
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0003A648 File Offset: 0x00039648
		public CmsEnvelopedDataStreamGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0003A66C File Offset: 0x0003966C
		public void SetBufferSize(int bufferSize)
		{
			this._bufferSize = bufferSize;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0003A680 File Offset: 0x00039680
		public void SetBerEncodeRecipients(bool berEncodeRecipientSet)
		{
			this._berEncodeRecipientSet = berEncodeRecipientSet;
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0003A694 File Offset: 0x00039694
		private DerInteger Version
		{
			get
			{
				int num = ((this._originatorInfo != null || this._unprotectedAttributes != null) ? 2 : 0);
				return new DerInteger(num);
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003A6BC File Offset: 0x000396BC
		private Stream Open(Stream outStream, string encryptionOid, CipherKeyGenerator keyGen)
		{
			byte[] array = keyGen.GenerateKey();
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(encryptionOid, array);
			Asn1Encodable asn1Encodable = this.GenerateAsn1Parameters(encryptionOid, array);
			ICipherParameters cipherParameters;
			AlgorithmIdentifier algorithmIdentifier = this.GetAlgorithmIdentifier(encryptionOid, keyParameter, asn1Encodable, out cipherParameters);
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
			return this.Open(outStream, algorithmIdentifier, cipherParameters, asn1EncodableVector);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003A7D4 File Offset: 0x000397D4
		private Stream Open(Stream outStream, AlgorithmIdentifier encAlgID, ICipherParameters cipherParameters, Asn1EncodableVector recipientInfos)
		{
			Stream stream2;
			try
			{
				BerSequenceGenerator berSequenceGenerator = new BerSequenceGenerator(outStream);
				berSequenceGenerator.AddObject(CmsObjectIdentifiers.EnvelopedData);
				BerSequenceGenerator berSequenceGenerator2 = new BerSequenceGenerator(berSequenceGenerator.GetRawOutputStream(), 0, true);
				berSequenceGenerator2.AddObject(this.Version);
				Stream rawOutputStream = berSequenceGenerator2.GetRawOutputStream();
				Asn1Generator asn1Generator = (this._berEncodeRecipientSet ? new BerSetGenerator(rawOutputStream) : new DerSetGenerator(rawOutputStream));
				foreach (object obj in recipientInfos)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					asn1Generator.AddObject(asn1Encodable);
				}
				asn1Generator.Close();
				BerSequenceGenerator berSequenceGenerator3 = new BerSequenceGenerator(rawOutputStream);
				berSequenceGenerator3.AddObject(CmsObjectIdentifiers.Data);
				berSequenceGenerator3.AddObject(encAlgID);
				Stream stream = CmsUtilities.CreateBerOctetOutputStream(berSequenceGenerator3.GetRawOutputStream(), 0, false, this._bufferSize);
				IBufferedCipher cipher = CipherUtilities.GetCipher(encAlgID.Algorithm);
				cipher.Init(true, new ParametersWithRandom(cipherParameters, this.rand));
				CipherStream cipherStream = new CipherStream(stream, null, cipher);
				stream2 = new CmsEnvelopedDataStreamGenerator.CmsEnvelopedDataOutputStream(this, cipherStream, berSequenceGenerator, berSequenceGenerator2, berSequenceGenerator3);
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
			return stream2;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0003A974 File Offset: 0x00039974
		public Stream Open(Stream outStream, string encryptionOid)
		{
			CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
			keyGenerator.Init(new KeyGenerationParameters(this.rand, keyGenerator.DefaultStrength));
			return this.Open(outStream, encryptionOid, keyGenerator);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0003A9A8 File Offset: 0x000399A8
		public Stream Open(Stream outStream, string encryptionOid, int keySize)
		{
			CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
			keyGenerator.Init(new KeyGenerationParameters(this.rand, keySize));
			return this.Open(outStream, encryptionOid, keyGenerator);
		}

		// Token: 0x0400094A RID: 2378
		private object _originatorInfo = null;

		// Token: 0x0400094B RID: 2379
		private object _unprotectedAttributes = null;

		// Token: 0x0400094C RID: 2380
		private int _bufferSize;

		// Token: 0x0400094D RID: 2381
		private bool _berEncodeRecipientSet;

		// Token: 0x02000267 RID: 615
		private class CmsEnvelopedDataOutputStream : BaseOutputStream
		{
			// Token: 0x06000ED8 RID: 3800 RVA: 0x0003A9D8 File Offset: 0x000399D8
			public CmsEnvelopedDataOutputStream(CmsEnvelopedGenerator outer, CipherStream outStream, BerSequenceGenerator cGen, BerSequenceGenerator envGen, BerSequenceGenerator eiGen)
			{
				this._outer = outer;
				this._out = outStream;
				this._cGen = cGen;
				this._envGen = envGen;
				this._eiGen = eiGen;
			}

			// Token: 0x06000ED9 RID: 3801 RVA: 0x0003AA10 File Offset: 0x00039A10
			public override void WriteByte(byte b)
			{
				this._out.WriteByte(b);
			}

			// Token: 0x06000EDA RID: 3802 RVA: 0x0003AA2C File Offset: 0x00039A2C
			public override void Write(byte[] bytes, int off, int len)
			{
				this._out.Write(bytes, off, len);
			}

			// Token: 0x06000EDB RID: 3803 RVA: 0x0003AA48 File Offset: 0x00039A48
			public override void Close()
			{
				Platform.Dispose(this._out);
				this._eiGen.Close();
				if (this._outer.unprotectedAttributeGenerator != null)
				{
					Org.BouncyCastle.Asn1.Cms.AttributeTable attributes = this._outer.unprotectedAttributeGenerator.GetAttributes(Platform.CreateHashtable());
					Asn1Set asn1Set = new BerSet(attributes.ToAsn1EncodableVector());
					this._envGen.AddObject(new DerTaggedObject(false, 1, asn1Set));
				}
				this._envGen.Close();
				this._cGen.Close();
				base.Close();
			}

			// Token: 0x0400094E RID: 2382
			private readonly CmsEnvelopedGenerator _outer;

			// Token: 0x0400094F RID: 2383
			private readonly CipherStream _out;

			// Token: 0x04000950 RID: 2384
			private readonly BerSequenceGenerator _cGen;

			// Token: 0x04000951 RID: 2385
			private readonly BerSequenceGenerator _envGen;

			// Token: 0x04000952 RID: 2386
			private readonly BerSequenceGenerator _eiGen;
		}
	}
}
