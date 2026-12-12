using System;
using System.IO;
using System.Security.Cryptography;

// Token: 0x02000A60 RID: 2656
internal class sprᴊ
{
	// Token: 0x0600526C RID: 21100 RVA: 0x00420C14 File Offset: 0x0041FC14
	public static ICryptoTransform ᜂ(byte[] A_0)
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
		return sprᴊ.ᜀ(A_0).CreateDecryptor();
	}

	// Token: 0x0600526D RID: 21101 RVA: 0x00420C5C File Offset: 0x0041FC5C
	public static ICryptoTransform ᜁ(byte[] A_0)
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
		return sprᴊ.ᜀ(A_0).CreateEncryptor();
	}

	// Token: 0x0600526E RID: 21102 RVA: 0x00420CA4 File Offset: 0x0041FCA4
	private static RijndaelManaged ᜀ(byte[] A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return new RijndaelManaged
		{
			BlockSize = 128,
			KeySize = A_0.Length * 8,
			Key = A_0,
			IV = A_0,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.None
		};
	}

	// Token: 0x0600526F RID: 21103 RVA: 0x00420D18 File Offset: 0x0041FD18
	public static void ᜀ(Stream A_0, Stream A_1, ICryptoTransform A_2)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		CryptoStream cryptoStream = new CryptoStream(A_0, A_2, CryptoStreamMode.Read);
		spr\u1CC6.ᜀ(cryptoStream, A_1);
	}
}
