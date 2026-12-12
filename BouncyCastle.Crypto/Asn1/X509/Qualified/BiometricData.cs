using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x0200013C RID: 316
	public class BiometricData : Asn1Encodable
	{
		// Token: 0x060007A1 RID: 1953 RVA: 0x0001F38C File Offset: 0x0001E38C
		public static BiometricData GetInstance(object obj)
		{
			if (obj == null || obj is BiometricData)
			{
				return (BiometricData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new BiometricData(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001F3DC File Offset: 0x0001E3DC
		private BiometricData(Asn1Sequence seq)
		{
			this.typeOfBiometricData = TypeOfBiometricData.GetInstance(seq[0]);
			this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			this.biometricDataHash = Asn1OctetString.GetInstance(seq[2]);
			if (seq.Count > 3)
			{
				this.sourceDataUri = DerIA5String.GetInstance(seq[3]);
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0001F440 File Offset: 0x0001E440
		public BiometricData(TypeOfBiometricData typeOfBiometricData, AlgorithmIdentifier hashAlgorithm, Asn1OctetString biometricDataHash, DerIA5String sourceDataUri)
		{
			this.typeOfBiometricData = typeOfBiometricData;
			this.hashAlgorithm = hashAlgorithm;
			this.biometricDataHash = biometricDataHash;
			this.sourceDataUri = sourceDataUri;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001F470 File Offset: 0x0001E470
		public BiometricData(TypeOfBiometricData typeOfBiometricData, AlgorithmIdentifier hashAlgorithm, Asn1OctetString biometricDataHash)
		{
			this.typeOfBiometricData = typeOfBiometricData;
			this.hashAlgorithm = hashAlgorithm;
			this.biometricDataHash = biometricDataHash;
			this.sourceDataUri = null;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001F4A0 File Offset: 0x0001E4A0
		public TypeOfBiometricData TypeOfBiometricData
		{
			get
			{
				return this.typeOfBiometricData;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0001F4B4 File Offset: 0x0001E4B4
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0001F4C8 File Offset: 0x0001E4C8
		public Asn1OctetString BiometricDataHash
		{
			get
			{
				return this.biometricDataHash;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0001F4DC File Offset: 0x0001E4DC
		public DerIA5String SourceDataUri
		{
			get
			{
				return this.sourceDataUri;
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001F4F0 File Offset: 0x0001E4F0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.typeOfBiometricData, this.hashAlgorithm, this.biometricDataHash });
			if (this.sourceDataUri != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.sourceDataUri });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000566 RID: 1382
		private readonly TypeOfBiometricData typeOfBiometricData;

		// Token: 0x04000567 RID: 1383
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x04000568 RID: 1384
		private readonly Asn1OctetString biometricDataHash;

		// Token: 0x04000569 RID: 1385
		private readonly DerIA5String sourceDataUri;
	}
}
