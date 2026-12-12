using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000029 RID: 41
	public class PkiStatusEncodable : Asn1Encodable
	{
		// Token: 0x060000FA RID: 250 RVA: 0x000053B0 File Offset: 0x000043B0
		private PkiStatusEncodable(PkiStatus status)
			: this(new DerInteger((int)status))
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000053CC File Offset: 0x000043CC
		private PkiStatusEncodable(DerInteger status)
		{
			this.status = status;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000053E8 File Offset: 0x000043E8
		public static PkiStatusEncodable GetInstance(object obj)
		{
			if (obj is PkiStatusEncodable)
			{
				return (PkiStatusEncodable)obj;
			}
			if (obj is DerInteger)
			{
				return new PkiStatusEncodable((DerInteger)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00005434 File Offset: 0x00004434
		public virtual BigInteger Value
		{
			get
			{
				return this.status.Value;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000544C File Offset: 0x0000444C
		public override Asn1Object ToAsn1Object()
		{
			return this.status;
		}

		// Token: 0x040000C2 RID: 194
		public static readonly PkiStatusEncodable granted = new PkiStatusEncodable(PkiStatus.Granted);

		// Token: 0x040000C3 RID: 195
		public static readonly PkiStatusEncodable grantedWithMods = new PkiStatusEncodable(PkiStatus.GrantedWithMods);

		// Token: 0x040000C4 RID: 196
		public static readonly PkiStatusEncodable rejection = new PkiStatusEncodable(PkiStatus.Rejection);

		// Token: 0x040000C5 RID: 197
		public static readonly PkiStatusEncodable waiting = new PkiStatusEncodable(PkiStatus.Waiting);

		// Token: 0x040000C6 RID: 198
		public static readonly PkiStatusEncodable revocationWarning = new PkiStatusEncodable(PkiStatus.RevocationWarning);

		// Token: 0x040000C7 RID: 199
		public static readonly PkiStatusEncodable revocationNotification = new PkiStatusEncodable(PkiStatus.RevocationNotification);

		// Token: 0x040000C8 RID: 200
		public static readonly PkiStatusEncodable keyUpdateWaiting = new PkiStatusEncodable(PkiStatus.KeyUpdateWarning);

		// Token: 0x040000C9 RID: 201
		private readonly DerInteger status;
	}
}
