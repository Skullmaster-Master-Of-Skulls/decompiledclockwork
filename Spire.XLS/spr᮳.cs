using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x020003B9 RID: 953
internal class spr᮳ : spr\u2389
{
	// Token: 0x06003A5D RID: 14941 RVA: 0x0020D910 File Offset: 0x0020C910
	public override Stream ᜀ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				spr\u1FDC spr_u1FDC;
				MemoryStream memoryStream;
				switch (num2)
				{
				case 1:
					try
					{
						for (;;)
						{
							bool flag = this.ᜀ(spr_u1FDC, this.ᜄ, this.ᜂ.ᜅ().ᜀ(), this.ᜂ.ᜂ().ᜁ(), this.ᜂ.ᜂ().ᜀ());
							num2 = 8;
							for (;;)
							{
								byte[] array2;
								int num8;
								byte[] array3;
								byte[] array4;
								uint num9;
								int num10;
								switch (num2)
								{
								case 0:
								{
									int num3;
									byte[] array = spr\u21CA.ᜀ(array2, num3, 0);
									memoryStream = new MemoryStream(array);
									num2 = 2;
									continue;
								}
								case 1:
								{
									int num4;
									if (num4 > 0)
									{
										num2 = 6;
										continue;
									}
									goto IL_0285;
								}
								case 2:
									goto IL_02D0;
								case 3:
									goto IL_0285;
								case 4:
									goto IL_0195;
								case 5:
									goto IL_0195;
								case 6:
								{
									int num5;
									num5++;
									int num4;
									int num7;
									int num6 = num7 + num8 - num4;
									array3 = new byte[num6];
									Buffer.BlockCopy(array4, 0, array3, 0, array4.Length);
									spr\u21CA.ᜀ(array3, array3.Length, 0);
									array4 = array3;
									num2 = 3;
									continue;
								}
								case 7:
									goto IL_00EA;
								case 8:
								{
									if (!flag)
									{
										num2 = 7;
										continue;
									}
									spr_u1FDC.Position = 0L;
									byte[] array5 = new byte[8];
									spr_u1FDC.Read(array5, 0, 8);
									int num3 = BitConverter.ToInt32(array5, 0);
									num8 = 4096;
									array4 = new byte[spr_u1FDC.Length - 8L];
									spr_u1FDC.Read(array4, 0, array4.Length);
									int num7 = array4.Length;
									int num5 = num7 / num8;
									int num4 = num7 % num8;
									num2 = 1;
									continue;
								}
								case 9:
								{
									int num5;
									if ((ulong)num9 >= (ulong)((long)num5))
									{
										num2 = 0;
										continue;
									}
									Buffer.BlockCopy(array4, num10, array3, 0, array3.Length);
									byte[] array6 = spr\u21CA.ᜀ(this.ᜂ.ᜅ().ᜀ(), num9, this.ᜂ.ᜄ().HashAlgorithm);
									byte[] array7 = spr\u21CA.ᜀ(array3, this.ᜄ, array6, 16, num8);
									Buffer.BlockCopy(array7, 0, array2, num10, array7.Length);
									num10 += num8;
									num9 += 1U;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0195;
									default:
										if (false)
										{
										}
										num2 = 4;
										continue;
									}
									break;
								}
								}
								break;
								IL_0195:
								num2 = 9;
								continue;
								IL_0285:
								array2 = new byte[array4.Length];
								array3 = new byte[num8];
								num10 = 0;
								num9 = 0U;
								num2 = 5;
							}
						}
						IL_00EA:
						throw new InvalidOperationException(RecordTableEnumerator.b("\u0a43⥅㱇橉ⵋ湍♏㍑㡓㽕㱗穙㥛そ\u035fၡᵣᙥᱧཀྵ\u086b乭ᙯ\u1b71ᡳ፵噷", num));
						IL_02D0:
						return memoryStream;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0310;
							case 1:
								((IDisposable)spr_u1FDC).Dispose();
								num2 = 0;
								continue;
							}
							if (spr_u1FDC == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_0310:;
					}
					goto IL_0313;
				case 2:
					goto IL_005B;
				}
				if (true)
				{
				}
				if (this.ᜄ == null)
				{
					num2 = 2;
					continue;
				}
				IL_0313:
				memoryStream = new MemoryStream();
				this.ᜂ.ᜄ().BlockSize;
				spr_u1FDC = base.ᜁ().ᜁ(RecordTableEnumerator.b("Ń⡅⭇㡉㕋㹍\u244f㝑こ\u0655㥗㥙㝛㽝ݟݡ", num));
				num2 = 1;
			}
			IL_005B:
			throw new InvalidOperationException(RecordTableEnumerator.b("\u0d43⡅⭇╉㹋㱍㕏ㅑ⁓癕⡗㭙⽛ⵝ\u175fൡᙣɥ䙧", num));
		}
		}
	}

	// Token: 0x06003A5E RID: 14942 RVA: 0x0020DCA4 File Offset: 0x0020CCA4
	public override bool ᜀ(string A_0)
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
		EncryptedKeyInfo encryptedKeyInfo = this.ᜂ.ᜄ();
		this.ᜄ = this.ᜀ(A_0, encryptedKeyInfo);
		return this.ᜄ != null;
	}

	// Token: 0x06003A5F RID: 14943 RVA: 0x0020DD08 File Offset: 0x0020CD08
	private byte[] ᜀ(string A_0, EncryptedKeyInfo A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				byte[] array;
				byte[] array4;
				byte[] array5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					byte[] bytes;
					byte[] array2;
					switch (num2)
					{
					case 0:
						array = this.ᜂ(A_1.KeyValue, bytes, array2, A_1.SpinCount, A_1.KeyBits);
						num2 = 4;
						continue;
					case 1:
						goto IL_0103;
					case 3:
						goto IL_0065;
					case 4:
						return array;
					}
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					array = null;
					array2 = A_1.SaltValue;
					bytes = Encoding.Unicode.GetBytes(A_0);
					byte[] array3 = this.ᜀ(A_1.VerifierHashInput, bytes, array2, A_1.SpinCount, A_1.KeyBits);
					array4 = this.ᜁ(A_1.VerifierHashValue, bytes, array2, A_1.SpinCount, A_1.KeyBits);
					array5 = spr\u21CA.ᜀ(array3, A_1.HashAlgorithm);
					num2 = 1;
					continue;
				}
				}
				IL_0103:
				if (!BiffRecordRaw.CompareArrays(array5, 0, array4, 0, array5.Length))
				{
					return array;
				}
				if (true)
				{
				}
				num2 = 0;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u0b3f❁㵃晅ṇ⽉㹋❍㙏㭑ㅓ\u2455", num));
		}
		}
	}

	// Token: 0x06003A60 RID: 14944 RVA: 0x0020DE58 File Offset: 0x0020CE58
	internal new byte[] ᜂ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4)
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
		byte[] array = new byte[] { 20, 110, 11, 231, 171, 172, 208, 214 };
		byte[] array2 = spr\u21CA.ᜀ(A_1, A_2, array, A_3, A_4, this.ᜂ.ᜄ().HashAlgorithm);
		return spr\u21CA.ᜀ(A_0, array2, A_2, A_4, A_4);
	}

	// Token: 0x06003A61 RID: 14945 RVA: 0x0020DED0 File Offset: 0x0020CED0
	private byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4)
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
		byte[] array = new byte[] { 254, 167, 210, 118, 59, 75, 158, 121 };
		byte[] array2 = spr\u21CA.ᜀ(A_1, A_2, array, A_3, A_4, this.ᜂ.ᜄ().HashAlgorithm);
		return spr\u21CA.ᜀ(A_0, array2, A_2, A_4, A_2.Length);
	}

	// Token: 0x06003A62 RID: 14946 RVA: 0x0020DF4C File Offset: 0x0020CF4C
	internal byte[] ᜁ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4)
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
		byte[] array = new byte[] { 215, 170, 15, 109, 48, 97, 52, 78 };
		byte[] array2 = spr\u21CA.ᜀ(A_1, A_2, array, A_3, A_4, this.ᜂ.ᜄ().HashAlgorithm);
		return spr\u21CA.ᜀ(A_0, array2, A_2, A_4, this.ᜂ.ᜄ().HashSize);
	}

	// Token: 0x06003A63 RID: 14947 RVA: 0x0020DFD4 File Offset: 0x0020CFD4
	internal byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3)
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
		byte[] array = new byte[] { 95, 178, 173, 1, 12, 185, 225, 246 };
		byte[] array2 = spr\u21CA.ᜀ(A_2, array, this.ᜂ.ᜄ().HashAlgorithm);
		byte[] array3 = spr\u21CA.ᜀ(A_0, A_1, array2, A_1.Length, A_1.Length);
		return spr\u21CA.ᜀ(array3, A_3, 0);
	}

	// Token: 0x06003A64 RID: 14948 RVA: 0x0020E054 File Offset: 0x0020D054
	internal byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2)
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
		byte[] array = new byte[] { 160, 103, 127, 2, 178, 44, 132, 51 };
		byte[] array2 = spr\u21CA.ᜀ(A_2, array, this.ᜂ.ᜄ().HashAlgorithm);
		return spr\u21CA.ᜀ(A_0, A_1, array2, A_1.Length, A_1.Length);
	}

	// Token: 0x06003A65 RID: 14949 RVA: 0x0020E0CC File Offset: 0x0020D0CC
	internal bool ᜀ(Stream A_0, byte[] A_1, byte[] A_2, byte[] A_3, byte[] A_4)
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
		byte[] array = this.ᜀ(A_3, A_1, A_2, this.ᜂ.ᜄ().HashSize);
		HMAC hmac = spr\u21CA.ᜁ(this.ᜂ.ᜄ().HashAlgorithm);
		hmac.Key = array;
		byte[] array2 = new byte[A_0.Length];
		A_0.Read(array2, 0, array2.Length);
		byte[] array3 = hmac.ComputeHash(array2);
		byte[] array4 = this.ᜀ(A_4, A_1, A_2);
		array4 = spr\u21CA.ᜀ(array4, array3.Length, 0);
		return BiffRecordRaw.CompareArrays(array4, array3);
	}
}
