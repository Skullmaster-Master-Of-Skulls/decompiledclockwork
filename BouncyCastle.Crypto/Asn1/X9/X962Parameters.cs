using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001AD RID: 429
	public class X962Parameters : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002B718 File Offset: 0x0002A718
		public static X962Parameters GetInstance(object obj)
		{
			if (obj == null || obj is X962Parameters)
			{
				return (X962Parameters)obj;
			}
			if (obj is Asn1Object)
			{
				return new X962Parameters((Asn1Object)obj);
			}
			if (obj is byte[])
			{
				try
				{
					return new X962Parameters(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (Exception ex)
				{
					throw new ArgumentException("unable to parse encoded data: " + ex.Message, ex);
				}
			}
			throw new ArgumentException("unknown object in getInstance()");
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002B7A8 File Offset: 0x0002A7A8
		public X962Parameters(X9ECParameters ecParameters)
		{
			this._params = ecParameters.ToAsn1Object();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002B7C8 File Offset: 0x0002A7C8
		public X962Parameters(DerObjectIdentifier namedCurve)
		{
			this._params = namedCurve;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002B7E4 File Offset: 0x0002A7E4
		public X962Parameters(Asn1Object obj)
		{
			this._params = obj;
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0002B800 File Offset: 0x0002A800
		public bool IsNamedCurve
		{
			get
			{
				return this._params is DerObjectIdentifier;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0002B81C File Offset: 0x0002A81C
		public bool IsImplicitlyCA
		{
			get
			{
				return this._params is Asn1Null;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0002B838 File Offset: 0x0002A838
		public Asn1Object Parameters
		{
			get
			{
				return this._params;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002B84C File Offset: 0x0002A84C
		public override Asn1Object ToAsn1Object()
		{
			return this._params;
		}

		// Token: 0x04000714 RID: 1812
		private readonly Asn1Object _params;
	}
}
