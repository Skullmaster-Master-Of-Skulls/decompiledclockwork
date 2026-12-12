using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x02000143 RID: 323
	public class TypeOfBiometricData : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x0001FC70 File Offset: 0x0001EC70
		public static TypeOfBiometricData GetInstance(object obj)
		{
			if (obj == null || obj is TypeOfBiometricData)
			{
				return (TypeOfBiometricData)obj;
			}
			if (obj is DerInteger)
			{
				DerInteger instance = DerInteger.GetInstance(obj);
				int intValue = instance.Value.IntValue;
				return new TypeOfBiometricData(intValue);
			}
			if (obj is DerObjectIdentifier)
			{
				DerObjectIdentifier instance2 = DerObjectIdentifier.GetInstance(obj);
				return new TypeOfBiometricData(instance2);
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001FCE4 File Offset: 0x0001ECE4
		public TypeOfBiometricData(int predefinedBiometricType)
		{
			if (predefinedBiometricType == 0 || predefinedBiometricType == 1)
			{
				this.obj = new DerInteger(predefinedBiometricType);
				return;
			}
			throw new ArgumentException("unknow PredefinedBiometricType : " + predefinedBiometricType);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001FD20 File Offset: 0x0001ED20
		public TypeOfBiometricData(DerObjectIdentifier biometricDataOid)
		{
			this.obj = biometricDataOid;
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0001FD3C File Offset: 0x0001ED3C
		public bool IsPredefined
		{
			get
			{
				return this.obj is DerInteger;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0001FD58 File Offset: 0x0001ED58
		public int PredefinedBiometricType
		{
			get
			{
				return ((DerInteger)this.obj).Value.IntValue;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0001FD7C File Offset: 0x0001ED7C
		public DerObjectIdentifier BiometricDataOid
		{
			get
			{
				return (DerObjectIdentifier)this.obj;
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001FD94 File Offset: 0x0001ED94
		public override Asn1Object ToAsn1Object()
		{
			return this.obj.ToAsn1Object();
		}

		// Token: 0x0400057D RID: 1405
		public const int Picture = 0;

		// Token: 0x0400057E RID: 1406
		public const int HandwrittenSignature = 1;

		// Token: 0x0400057F RID: 1407
		internal Asn1Encodable obj;
	}
}
