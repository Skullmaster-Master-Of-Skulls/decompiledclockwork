using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types
{
	// Token: 0x02000E80 RID: 3712
	public class ICCProfileHeader
	{
		// Token: 0x06006D6D RID: 28013 RVA: 0x0058E524 File Offset: 0x0058D524
		public ICCProfileHeader()
		{
		}

		// Token: 0x06006D6E RID: 28014 RVA: 0x0058E544 File Offset: 0x0058D544
		public ICCProfileHeader(byte[] data)
		{
			this.dwProfileSize = ICCProfile.getInt(data, ICCProfileHeader.ᜎ);
			this.dwCMMTypeSignature = ICCProfile.getInt(data, ICCProfileHeader.ᜏ);
			this.dwProfileClass = ICCProfile.getInt(data, ICCProfileHeader.ᜑ);
			this.dwColorSpaceType = ICCProfile.getInt(data, ICCProfileHeader.\u1712);
			this.dwPCSType = ICCProfile.getInt(data, ICCProfileHeader.\u1713);
			this.dwProfileSignature = ICCProfile.getInt(data, ICCProfileHeader.\u1715);
			this.dwPlatformSignature = ICCProfile.getInt(data, ICCProfileHeader.\u1716);
			this.dwCMMFlags = ICCProfile.getInt(data, ICCProfileHeader.\u1717);
			this.dwDeviceManufacturer = ICCProfile.getInt(data, ICCProfileHeader.\u1718);
			this.dwDeviceModel = ICCProfile.getInt(data, ICCProfileHeader.\u1719);
			this.dwDeviceAttributes1 = ICCProfile.getInt(data, ICCProfileHeader.\u171B);
			this.dwDeviceAttributesReserved = ICCProfile.getInt(data, ICCProfileHeader.\u171B);
			this.dwRenderingIntent = ICCProfile.getInt(data, ICCProfileHeader.\u171C);
			this.dwCreatorSig = ICCProfile.getInt(data, ICCProfileHeader.\u171E);
			this.profileVersion = ICCProfile.getICCProfileVersion(data, ICCProfileHeader.ᜐ);
			this.dateTime = ICCProfile.getICCDateTime(data, ICCProfileHeader.\u1714);
			this.PCSIlluminant = ICCProfile.getXYZNumber(data, ICCProfileHeader.\u171D);
			for (int i = 0; i < this.reserved.Length; i++)
			{
				this.reserved[i] = data[ICCProfileHeader.ᜟ + i];
			}
		}

		// Token: 0x06006D6F RID: 28015 RVA: 0x0058E6B0 File Offset: 0x0058D6B0
		public virtual void write(FileStream raf)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			raf.Seek((long)ICCProfileHeader.ᜎ, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwProfileSize);
			raf.Seek((long)ICCProfileHeader.ᜏ, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwCMMTypeSignature);
			raf.Seek((long)ICCProfileHeader.ᜐ, SeekOrigin.Begin);
			this.profileVersion.write(raf);
			raf.Seek((long)ICCProfileHeader.ᜑ, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwProfileClass);
			raf.Seek((long)ICCProfileHeader.\u1712, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwColorSpaceType);
			raf.Seek((long)ICCProfileHeader.\u1713, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwPCSType);
			raf.Seek((long)ICCProfileHeader.\u1714, SeekOrigin.Begin);
			this.dateTime.write(raf);
			raf.Seek((long)ICCProfileHeader.\u1715, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwProfileSignature);
			raf.Seek((long)ICCProfileHeader.\u1716, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwPlatformSignature);
			raf.Seek((long)ICCProfileHeader.\u1717, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwCMMFlags);
			raf.Seek((long)ICCProfileHeader.\u1718, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwDeviceManufacturer);
			raf.Seek((long)ICCProfileHeader.\u1719, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwDeviceModel);
			raf.Seek((long)ICCProfileHeader.\u171A, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwDeviceAttributes1);
			raf.Seek((long)ICCProfileHeader.\u171B, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwDeviceAttributesReserved);
			raf.Seek((long)ICCProfileHeader.\u171C, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwRenderingIntent);
			raf.Seek((long)ICCProfileHeader.\u171D, SeekOrigin.Begin);
			this.PCSIlluminant.write(raf);
			raf.Seek((long)ICCProfileHeader.\u171E, SeekOrigin.Begin);
			raf.WriteByte((byte)this.dwCreatorSig);
			raf.Seek((long)ICCProfileHeader.ᜟ, SeekOrigin.Begin);
			raf.Write(this.reserved, 0, this.reserved.Length);
		}

		// Token: 0x06006D70 RID: 28016 RVA: 0x0058E8D8 File Offset: 0x0058D8D8
		public override string ToString()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("\udb7f쮁잃얅\ud887\uf889\ue38b\ue88d憐ﺑ\uf193\ude95ﶗﮙ\uf89bﮝ튟颡蒣", num));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍낏슑\ue693秊ﺗ\uf399\uf09bﮝ\uf39f쮡\udea3쎥銧誩", num) + Convert.ToString(this.dwProfileSize, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅ쮇잉솋\uda8d\ue98f\ue291\uf193얕\uf197ﶙ\uf29bﾝ풟힡횣쎥銧誩", num) + Convert.ToString(this.dwCMMTypeSignature, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍삏\ue091ﮓ\uf095\uf197\uf699鍊\udd9d첟쎡힣향銧誩", num) + Convert.ToString(this.dwProfileClass, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ쾋\ue18dﲏ\ufd91\ue693얕\ue897ﮙﾛﮝ\uf49f\udba1풣쎥銧誩", num) + Convert.ToString(this.dwColorSpaceType, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍낏늑뒓\uf295\uef97쪙\udf9b춝\uf49f\udba1풣쎥銧誩", num) + Convert.ToString(this.dwPCSType, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁ\ue083\uf185\ud887\uf889\ue38b\ue88d憐ﺑ\uf193얕\uf197ﶙ\uf29bﾝ풟힡횣쎥銧誩", num) + Convert.ToString(this.dwProfileSignature, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿ\ue681\uf383횅\ue487\ueb89\uf88b\ue88dﾏ\ue091煉얕\uf197ﶙ\uf29bﾝ풟힡횣쎥銧誩", num) + Convert.ToString(this.dwPlatformSignature, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍낏늑\uf093\ue195\udb97힙톛\ud89d첟쎡쎣향銧誩", num) + Convert.ToString(this.dwCMMFlags, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("\ue47f\uf581삃\ue385ﺇ\ue389\uef8b\ueb8d\udd8f\uf391望\ue395ﺗﮙﾛ\uea9d햟킡솣풥銧誩", num) + Convert.ToString(this.dwDeviceManufacturer, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋\uea8d\ue78f횑\uf193\ue095\uf197蓮鍊펝쾟욡솣쪥銧誩", num) + Convert.ToString(this.dwDeviceModel, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿ\ue681\uf383슅\ued87ﲉ\ue58b\ued8d\uf58f펑\ue093\ue295\uea97\uf399ﺛ\ueb9d풟잡힣鞥銧誩", num) + Convert.ToString(this.dwDeviceAttributes1, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃ\ue285ﾇ\ud889\ue98b\ue08d\uf48f\uf791\ue693ﾕ\uf697ﶙ햛\uf09d풟잡쪣튥銧誩", num) + Convert.ToString(this.dwRenderingIntent, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍\uf48f\ue591힓\ue495ﶗﮙ\ue89b\uf19d튟\uf1a1춣솥銧誩", num) + Convert.ToString(this.dwCreatorSig, 16));
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉﲋﲍﾏ\uf491ﶓ歹ﶗ척鍊\uec9d펟쮡쮣좥銧誩", num) + this.profileVersion);
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋꺍낏늑뒓뚕ﲗﮙ\ue89bﮝ\uf49f쮡즣쎥銧誩", num) + this.dateTime);
			stringBuilder.Append(ICCProfileHeader.ᜌ + PdfNamedAction.b("ꁿꊁꒃꚅꢇꪉ겋\ude8d펏솑\udd93歹\uf497\uef99\uf19b\uf79d캟쎡쪣튥銧誩", num) + this.PCSIlluminant);
			return stringBuilder.Append(PdfNamedAction.b("\udd7f", num)).ToString();
		}

		// Token: 0x06006D71 RID: 28017 RVA: 0x0058EBF4 File Offset: 0x0058DBF4
		// Note: this type is marked as 'beforefieldinit'.
		static ICCProfileHeader()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			ICCProfileHeader.ᜌ = Environment.NewLine;
			ICCProfileHeader.ᜍ = ICCProfile.getInt(Encoding.ASCII.GetBytes(PdfNamedAction.b("\uef8d\uf38f\ue191\ue493", num)), 0);
			ICCProfileHeader.kdwProfileSigReverse = ICCProfile.getInt(Encoding.ASCII.GetBytes(PdfNamedAction.b("ﺍ\ue38f\uf191\uf593", num)), 0);
			ICCProfileHeader.ᜎ = 0;
			ICCProfileHeader.ᜏ = ICCProfileHeader.ᜎ + 4;
			ICCProfileHeader.ᜐ = ICCProfileHeader.ᜏ + 4;
			ICCProfileHeader.ᜑ = ICCProfileHeader.ᜐ + ICCProfileVersion.size;
			ICCProfileHeader.\u1712 = ICCProfileHeader.ᜑ + 4;
			ICCProfileHeader.\u1713 = ICCProfileHeader.\u1712 + 4;
			ICCProfileHeader.\u1714 = ICCProfileHeader.\u1713 + 4;
			ICCProfileHeader.\u1715 = ICCProfileHeader.\u1714 + ICCDateTime.size;
			ICCProfileHeader.\u1716 = ICCProfileHeader.\u1715 + 4;
			ICCProfileHeader.\u1717 = ICCProfileHeader.\u1716 + 4;
			ICCProfileHeader.\u1718 = ICCProfileHeader.\u1717 + 4;
			ICCProfileHeader.\u1719 = ICCProfileHeader.\u1718 + 4;
			ICCProfileHeader.\u171A = ICCProfileHeader.\u1719 + 4;
			ICCProfileHeader.\u171B = ICCProfileHeader.\u171A + 4;
			ICCProfileHeader.\u171C = ICCProfileHeader.\u171B + 4;
			ICCProfileHeader.\u171D = ICCProfileHeader.\u171C + 4;
			ICCProfileHeader.\u171E = ICCProfileHeader.\u171D + XYZNumber.size;
			ICCProfileHeader.ᜟ = ICCProfileHeader.\u171E + 4;
			ICCProfileHeader.size = ICCProfileHeader.ᜟ + 44;
		}

		// Token: 0x04005A9B RID: 23195
		private const string ᜀ = "scnr";

		// Token: 0x04005A9C RID: 23196
		private const string ᜁ = "mntr";

		// Token: 0x04005A9D RID: 23197
		private long \u25D8\u0099\u0094\u0091;

		// Token: 0x04005A9E RID: 23198
		private const string ᜂ = "RGB ";

		// Token: 0x04005A9F RID: 23199
		private const string ᜃ = "GRAY";

		// Token: 0x04005AA0 RID: 23200
		private const string ᜄ = "XYZ ";

		// Token: 0x04005AA1 RID: 23201
		private const string ᜅ = "kTRC";

		// Token: 0x04005AA2 RID: 23202
		private const string ᜆ = "rXYZ";

		// Token: 0x04005AA3 RID: 23203
		private const string ᜇ = "gXYZ";

		// Token: 0x04005AA4 RID: 23204
		private const string ᜈ = "bXYZ";

		// Token: 0x04005AA5 RID: 23205
		private const string ᜉ = "rTRC";

		// Token: 0x04005AA6 RID: 23206
		private const string ᜊ = "gTRC";

		// Token: 0x04005AA7 RID: 23207
		private const string ᜋ = "bTRC";

		// Token: 0x04005AA8 RID: 23208
		private static readonly string ᜌ;

		// Token: 0x04005AA9 RID: 23209
		private static int ᜍ;

		// Token: 0x04005AAA RID: 23210
		public static int kdwProfileSigReverse;

		// Token: 0x04005AAB RID: 23211
		private static int ᜎ;

		// Token: 0x04005AAC RID: 23212
		private static int ᜏ;

		// Token: 0x04005AAD RID: 23213
		private static int ᜐ;

		// Token: 0x04005AAE RID: 23214
		private static int ᜑ;

		// Token: 0x04005AAF RID: 23215
		private static int \u1712;

		// Token: 0x04005AB0 RID: 23216
		private static int \u1713;

		// Token: 0x04005AB1 RID: 23217
		private static int \u1714;

		// Token: 0x04005AB2 RID: 23218
		private static int \u1715;

		// Token: 0x04005AB3 RID: 23219
		private static int \u1716;

		// Token: 0x04005AB4 RID: 23220
		private static int \u1717;

		// Token: 0x04005AB5 RID: 23221
		private static int \u1718;

		// Token: 0x04005AB6 RID: 23222
		private static int \u1719;

		// Token: 0x04005AB7 RID: 23223
		private static int \u171A;

		// Token: 0x04005AB8 RID: 23224
		private static int \u171B;

		// Token: 0x04005AB9 RID: 23225
		private static int \u171C;

		// Token: 0x04005ABA RID: 23226
		private static int \u171D;

		// Token: 0x04005ABB RID: 23227
		private static int \u171E;

		// Token: 0x04005ABC RID: 23228
		private static int ᜟ;

		// Token: 0x04005ABD RID: 23229
		public static int size;

		// Token: 0x04005ABE RID: 23230
		public int dwProfileSize;

		// Token: 0x04005ABF RID: 23231
		public int dwCMMTypeSignature;

		// Token: 0x04005AC0 RID: 23232
		public int dwProfileClass;

		// Token: 0x04005AC1 RID: 23233
		public int dwColorSpaceType;

		// Token: 0x04005AC2 RID: 23234
		public int dwPCSType;

		// Token: 0x04005AC3 RID: 23235
		public int dwProfileSignature;

		// Token: 0x04005AC4 RID: 23236
		public int dwPlatformSignature;

		// Token: 0x04005AC5 RID: 23237
		public int dwCMMFlags;

		// Token: 0x04005AC6 RID: 23238
		private byte \u2609\u0082\u00AB\u0099;

		// Token: 0x04005AC7 RID: 23239
		public int dwDeviceManufacturer;

		// Token: 0x04005AC8 RID: 23240
		public int dwDeviceModel;

		// Token: 0x04005AC9 RID: 23241
		public int dwDeviceAttributes1;

		// Token: 0x04005ACA RID: 23242
		public int dwDeviceAttributesReserved;

		// Token: 0x04005ACB RID: 23243
		public int dwRenderingIntent;

		// Token: 0x04005ACC RID: 23244
		public int dwCreatorSig;

		// Token: 0x04005ACD RID: 23245
		public byte[] reserved = new byte[44];

		// Token: 0x04005ACE RID: 23246
		public ICCProfileVersion profileVersion;

		// Token: 0x04005ACF RID: 23247
		public ICCDateTime dateTime;

		// Token: 0x04005AD0 RID: 23248
		public XYZNumber PCSIlluminant;
	}
}
