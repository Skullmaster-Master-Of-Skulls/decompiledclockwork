using System;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B0 RID: 176
	public class AdditionalInformationSyntax : Asn1Encodable
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x00012B34 File Offset: 0x00011B34
		public static AdditionalInformationSyntax GetInstance(object obj)
		{
			if (obj is AdditionalInformationSyntax)
			{
				return (AdditionalInformationSyntax)obj;
			}
			if (obj is IAsn1String)
			{
				return new AdditionalInformationSyntax(DirectoryString.GetInstance(obj));
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00012B80 File Offset: 0x00011B80
		private AdditionalInformationSyntax(DirectoryString information)
		{
			this.information = information;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00012B9C File Offset: 0x00011B9C
		public AdditionalInformationSyntax(string information)
		{
			this.information = new DirectoryString(information);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00012BBC File Offset: 0x00011BBC
		public virtual DirectoryString Information
		{
			get
			{
				return this.information;
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00012BD0 File Offset: 0x00011BD0
		public override Asn1Object ToAsn1Object()
		{
			return this.information.ToAsn1Object();
		}

		// Token: 0x040002AF RID: 687
		private readonly DirectoryString information;
	}
}
