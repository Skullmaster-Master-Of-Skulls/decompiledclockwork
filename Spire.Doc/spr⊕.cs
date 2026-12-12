using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x02000444 RID: 1092
internal class spr\u2295
{
	// Token: 0x06003CDA RID: 15578 RVA: 0x0038B22C File Offset: 0x0038A22C
	private spr\u2295()
	{
	}

	// Token: 0x06003CDB RID: 15579 RVA: 0x0038B240 File Offset: 0x0038A240
	internal static DigitalSignature ᜀ(BinaryReader A_0, byte[] A_1)
	{
		int num = 16;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			}
			break;
		}
		DigitalSignature digitalSignature = new DigitalSignature(DigitalSignatureType.CryptoApi);
		DateTime minValue = DateTime.MinValue;
		bool flag;
		try
		{
			for (;;)
			{
				int num2 = A_0.ReadInt32();
				int num3 = A_0.ReadInt32();
				spr\u2295.ᜀ(A_0);
				uint num4 = A_0.ReadUInt32();
				uint num5 = A_0.ReadUInt32();
				long num6 = (long)((ulong)num4);
				num6 <<= 32;
				num6 |= (long)((ulong)num5);
				digitalSignature.ᜀ(DateTime.FromFileTimeUtc(num6));
				A_0.ReadInt32();
				int num7 = A_0.ReadInt32();
				int num8 = A_0.ReadInt32();
				A_0.ReadInt32();
				int num9 = A_0.ReadInt32();
				int num10 = A_0.ReadInt32();
				A_0.ReadInt32();
				sprឱ.ᜃ(A_0, (num2 + 1) * 2);
				sprឱ.ᜃ(A_0, (num3 + 1) * 2);
				byte[] array = A_0.ReadBytes(num7);
				byte[] array2 = A_0.ReadBytes(num8);
				A_0.ReadBytes(num9);
				A_0.ReadBytes(num10);
				int num11 = 1;
				for (;;)
				{
					switch (num11)
					{
					case 0:
						goto IL_0237;
					case 1:
					{
						if (num8 == 0)
						{
							num11 = 2;
							continue;
						}
						X509Certificate2 x509Certificate = new X509Certificate2(array2);
						digitalSignature.ᜀ(x509Certificate);
						RSACryptoServiceProvider rsacryptoServiceProvider = (RSACryptoServiceProvider)x509Certificate.PublicKey.Key;
						RSAParameters rsaparameters = rsacryptoServiceProvider.ExportParameters(false);
						Array.Reverse(array);
						byte[] array3 = sprὔ.ᜀ(array);
						Rsa rsa = new Rsa(rsaparameters.Modulus, rsaparameters.Exponent);
						byte[] array4 = sprὔ.ᜀ(rsa, array3);
						byte[] array5 = sprὔ.ᜀ(array4, rsa.Modulus.ᜆ() >> 3);
						byte[] array6 = new byte[16];
						Array.Copy(array5, array5.Length - 16, array6, 0, 16);
						Spire.Doc.Fields.Shape.MD5 md = new Spire.Doc.Fields.Shape.MD5();
						md.Update(A_1, A_1.Length);
						md.Update(BitConverter.GetBytes(num5), 4);
						md.Update(BitConverter.GetBytes(num4), 4);
						md.FinalUpdate();
						flag = sprὊ.ᜂ(array6, md.Digest);
						num11 = 0;
						continue;
					}
					case 2:
						goto IL_013E;
					}
					break;
				}
			}
			IL_013E:
			throw new InvalidOperationException(ClipboardData.b("≵ၷό\u0e7b᭽ꁿ\ueb81\uf783ꚅ\ue687\ue589겋\ued8d\uf58f\ue091\ue093ﾕﺗ\uf399ﾛﾝ풟잡蒣쎥얧좩즫쪭풯ힱ킳隵\udeb7햹캻麽ꆿ\ue2c1ꃃ꿅꿇ꏉ룋꿍볏\uf2d1ꟓ뿕뿗듙뷛ꫝ闟郡臣죥", num));
			IL_0237:;
		}
		catch (Exception)
		{
			flag = false;
		}
		digitalSignature.ᜂ(flag);
		return digitalSignature;
	}

	// Token: 0x06003CDC RID: 15580 RVA: 0x0038B4B0 File Offset: 0x0038A4B0
	private static DateTime ᜀ(BinaryReader A_0)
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
		long num = (long)((ulong)A_0.ReadUInt32());
		num <<= 32;
		num |= (long)((ulong)A_0.ReadUInt32());
		return DateTime.FromFileTimeUtc(num);
	}

	// Token: 0x04002C0A RID: 11274
	private const int ᜀ = 16;
}
