using System;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;

// Token: 0x02000233 RID: 563
internal class sprᬟ : spr\u2562
{
	// Token: 0x06001AE7 RID: 6887 RVA: 0x001C3F10 File Offset: 0x001C2F10
	internal override int ᜀ()
	{
		int num = 1;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006C;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 2:
					this.ᜄ = 93;
					num = 0;
					continue;
				}
				if (this.ᜄ != 0)
				{
					goto IL_006E;
				}
				num = 2;
				break;
			}
		}
		IL_006C:
		IL_006E:
		return this.ᜄ;
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x001C3F94 File Offset: 0x001C2F94
	internal string ᜂ()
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
		return this.ᜆ;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x001C3FD8 File Offset: 0x001C2FD8
	internal string ᜁ()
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
		return this.ᜈ;
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x001C401C File Offset: 0x001C301C
	internal sprᬟ(spr\u2578 A_0)
	{
		this.ᜆ = string.Empty;
		this.ᜇ = string.Empty;
		this.ᜈ = string.Empty;
		this.ᜉ = 1907505652U;
		this.ᜊ = string.Empty;
		this.ᜋ = string.Empty;
		this.ᜌ = string.Empty;
		base..ctor();
		byte[] array = new byte[A_0.Length];
		A_0.Read(array, 0, array.Length);
		this.ᜁ(array, 0);
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x001C40A0 File Offset: 0x001C30A0
	internal sprᬟ(OleObjectType A_0)
	{
		int num = 4;
		this.ᜆ = string.Empty;
		this.ᜇ = string.Empty;
		this.ᜈ = string.Empty;
		this.ᜉ = 1907505652U;
		this.ᜊ = string.Empty;
		this.ᜋ = string.Empty;
		this.ᜌ = string.Empty;
		base..ctor();
		this.ᜅ = new sprᬟ.ᜀ();
		switch (A_0)
		{
		case OleObjectType.AdobeAcrobatDocument:
			this.ᜆ = ClipboardData.b("⭩ཫᱭὯ\u1071ᕳɵ塷㹹፻ᵽ\uf57f\uef81\ue183\ue885ﲇ誉", num);
			this.ᜈ = ClipboardData.b("⭩ཫᱭὯ㝱\u0c73ᕵၷ呹㡻ᅽ\ue37f\uf781\ue983\ue385\ue687ﺉꊋ릍邏", num);
			return;
		case OleObjectType.BitmapImage:
		case OleObjectType.MediaClip:
		case OleObjectType.Equation:
		case OleObjectType.GraphChart:
		case OleObjectType.Excel_97_2003_Worksheet:
		case OleObjectType.ExcelBinaryWorksheet:
		case OleObjectType.ExcelChart:
		case OleObjectType.ExcelMacroWorksheet:
		case OleObjectType.ExcelWorksheet:
		case OleObjectType.PowerPoint_97_2003_Presentation:
		case OleObjectType.PowerPoint_97_2003_Slide:
		case OleObjectType.PowerPointMacroPresentation:
		case OleObjectType.PowerPointMacroSlide:
		case OleObjectType.PowerPointPresentation:
		case OleObjectType.PowerPointSlide:
		case OleObjectType.Word_97_2003_Document:
		case OleObjectType.WordDocument:
		case OleObjectType.WordMacroDocument:
		case OleObjectType.MIDISequence:
		case OleObjectType.Package:
		case OleObjectType.VideoClip:
			this.ᜆ = spr\u20F5.ᜀ(A_0, true) + ClipboardData.b("橩", num);
			break;
		case OleObjectType.VisioDrawing:
		case OleObjectType.OpenDocumentPresentation:
		case OleObjectType.OpenDocumentSpreadsheet:
		case OleObjectType.OpenDocumentText:
		case OleObjectType.OpenOfficeSpreadsheet1_1:
		case OleObjectType.OpenOfficeText_1_1:
			break;
		case OleObjectType.WaveSound:
			this.ᜆ = ClipboardData.b("㵩൫ᡭᕯ剱❳\u1975൷ᑹ\u187b繽", num);
			this.ᜈ = ClipboardData.b("㥩\u036b\u1b6dṯᙱ♳፵᭷穹", num);
			return;
		default:
			return;
		}
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x001C420C File Offset: 0x001C320C
	internal override void ᜁ(byte[] A_0, int A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					this.ᜄ = A_0.Length;
					ASCIIEncoding asciiencoding = new ASCIIEncoding();
					UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
					this.ᜅ = new sprᬟ.ᜀ();
					this.ᜅ.ᜁ(A_0, A_1);
					A_1 += this.ᜅ.ᜀ();
					int num2 = spr\u2562.ᜃ(A_0, ref A_1);
					int num3 = 9;
					for (;;)
					{
						uint num4;
						switch (num3)
						{
						case 0:
						{
							byte[] array = spr\u2562.ᜀ(A_0, num2, ref A_1);
							this.ᜊ = unicodeEncoding.GetString(array);
							num3 = 10;
							continue;
						}
						case 1:
							if (this.ᜉ == 1907505652U)
							{
								num3 = 20;
								continue;
							}
							return;
						case 2:
							goto IL_03D6;
						case 3:
							if (num2 > 0)
							{
								num3 = 0;
								continue;
							}
							goto IL_045C;
						case 4:
							if (num4 > 400U)
							{
								num3 = 28;
								continue;
							}
							goto IL_0376;
						case 5:
							if (num2 > 0)
							{
								num3 = 32;
								continue;
							}
							goto IL_0376;
						case 6:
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
								byte[] array2 = spr\u2562.ᜀ(A_0, num2, ref A_1);
								this.ᜈ = asciiencoding.GetString(array2);
								num3 = 35;
								continue;
							}
							}
							break;
						case 7:
							goto IL_027C;
						case 8:
							goto IL_02CE;
						case 9:
							if (num2 > 0)
							{
								num3 = 21;
								continue;
							}
							goto IL_048B;
						case 10:
							goto IL_045C;
						case 11:
							if (num4 == 4294967294U)
							{
								num3 = 2;
								continue;
							}
							num3 = 23;
							continue;
						case 12:
							if (num4 == 4294967294U)
							{
								num3 = 16;
								continue;
							}
							num3 = 4;
							continue;
						case 13:
							goto IL_0376;
						case 14:
							goto IL_048B;
						case 15:
							num3 = 24;
							continue;
						case 16:
							goto IL_016E;
						case 17:
							num3 = 11;
							continue;
						case 18:
							num3 = 12;
							continue;
						case 19:
							if (num4 > 0U)
							{
								num3 = 15;
								continue;
							}
							goto IL_027C;
						case 20:
							num2 = spr\u2562.ᜃ(A_0, ref A_1);
							if (true)
							{
							}
							num3 = 3;
							continue;
						case 21:
						{
							byte[] array3 = spr\u2562.ᜀ(A_0, num2, ref A_1);
							this.ᜆ = asciiencoding.GetString(array3);
							num3 = 14;
							continue;
						}
						case 22:
							num3 = 25;
							continue;
						case 23:
							if (num4 > 400U)
							{
								num3 = 33;
								continue;
							}
							goto IL_027C;
						case 24:
							if (num4 != 4294967295U)
							{
								num3 = 17;
								continue;
							}
							goto IL_03D6;
						case 25:
							if (num2 <= 40)
							{
								num3 = 6;
								continue;
							}
							goto IL_0218;
						case 26:
							if (num2 > 0)
							{
								num3 = 22;
								continue;
							}
							goto IL_0218;
						case 27:
							if (num4 != 4294967295U)
							{
								num3 = 18;
								continue;
							}
							goto IL_016E;
						case 28:
							goto IL_0277;
						case 29:
							num3 = 30;
							continue;
						case 30:
							if (num2 <= 40)
							{
								num3 = 31;
								continue;
							}
							return;
						case 31:
						{
							byte[] array4 = spr\u2562.ᜀ(A_0, num2, ref A_1);
							this.ᜌ = unicodeEncoding.GetString(array4);
							num3 = 8;
							continue;
						}
						case 32:
							num3 = 27;
							continue;
						case 33:
							goto IL_03D1;
						case 34:
							if (num2 > 0)
							{
								num3 = 29;
								continue;
							}
							return;
						case 35:
							goto IL_0218;
						}
						break;
						IL_016E:
						byte[] array5 = spr\u2562.ᜀ(A_0, 4, ref A_1);
						this.ᜆ = asciiencoding.GetString(array5);
						num3 = 13;
						continue;
						IL_0218:
						this.ᜉ = spr\u2562.ᜀ(A_0, ref A_1);
						num3 = 1;
						continue;
						IL_027C:
						num2 = spr\u2562.ᜃ(A_0, ref A_1);
						num3 = 34;
						continue;
						IL_0376:
						num2 = spr\u2562.ᜃ(A_0, ref A_1);
						num3 = 26;
						continue;
						IL_03D6:
						byte[] array6 = spr\u2562.ᜀ(A_0, 4, ref A_1);
						this.ᜋ = unicodeEncoding.GetString(array6);
						num3 = 7;
						continue;
						IL_045C:
						num4 = spr\u2562.ᜀ(A_0, ref A_1);
						num3 = 19;
						continue;
						IL_048B:
						num4 = spr\u2562.ᜀ(A_0, ref A_1);
						num3 = 5;
					}
				}
			}
			IL_0277:
			throw new InvalidDataException(ClipboardData.b("㥵㑷㽹屻ൽ\uf47f\uf081\ue183\ue785\ue587ꪉ\ue58b\ue08d낏ﲑﮓ\ue295뢗\uec99ﶛ\uf29d즟욡", num));
			IL_02CE:
			return;
			IL_03D1:
			throw new InvalidDataException(ClipboardData.b("㥵㑷㽹屻ൽ\uf47f\uf081\ue183\ue785\ue587ꪉ\ue58b\ue08d낏ﲑﮓ\ue295뢗\uec99ﶛ\uf29d즟욡", num));
		}
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x001C46D4 File Offset: 0x001C36D4
	internal override int ᜀ(byte[] A_0, int A_1)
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
		throw new NotImplementedException(ClipboardData.b("♧թᡫ乭\u196fάѳ\u1a75ᵷ\u1779\u197bၽ\uf47f\ue781\ue083", num));
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x001C472C File Offset: 0x001C372C
	internal void ᜀ(sprᤘ A_0)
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
		int num = 4;
		this.ᜅ.ᜀ(A_0);
		this.ᜀ(A_0, this.ᜆ);
		this.ᜀ(A_0, this.ᜇ);
		this.ᜀ(A_0, this.ᜈ);
		this.ᜀ(A_0, num);
		this.ᜀ(A_0, num);
		this.ᜀ(A_0, num);
		this.ᜀ(A_0, num);
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x001C47BC File Offset: 0x001C37BC
	private void ᜀ(sprᤘ A_0, int A_1)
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
		byte[] array = new byte[A_1];
		A_0.Write(array, 0, A_1);
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x001C4808 File Offset: 0x001C3808
	private void ᜀ(sprᤘ A_0, string A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[4];
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				int num = 0;
				byte[] bytes = asciiencoding.GetBytes(A_1);
				spr\u2562.ᜀ(array, ref num, bytes.Length);
				A_0.Write(array, 0, array.Length);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						A_0.Write(bytes, 0, bytes.Length);
						num2 = 0;
						continue;
					case 2:
						if (bytes.Length <= 0)
						{
							return;
						}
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
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			return;
		}
	}

	// Token: 0x04001E87 RID: 7815
	private new const int ᜀ = 93;

	// Token: 0x04001E88 RID: 7816
	private new const int ᜁ = 400;

	// Token: 0x04001E89 RID: 7817
	private new const int ᜂ = 40;

	// Token: 0x04001E8A RID: 7818
	private new const uint ᜃ = 1907505652U;

	// Token: 0x04001E8B RID: 7819
	private new int ᜄ;

	// Token: 0x04001E8C RID: 7820
	private sprᬟ.ᜀ ᜅ;

	// Token: 0x04001E8D RID: 7821
	private string ᜆ;

	// Token: 0x04001E8E RID: 7822
	private string ᜇ;

	// Token: 0x04001E8F RID: 7823
	private string ᜈ;

	// Token: 0x04001E90 RID: 7824
	private uint ᜉ;

	// Token: 0x04001E91 RID: 7825
	private string ᜊ;

	// Token: 0x04001E92 RID: 7826
	private string ᜋ;

	// Token: 0x04001E93 RID: 7827
	private string ᜌ;

	// Token: 0x02000234 RID: 564
	private new class ᜀ : spr\u2562
	{
		// Token: 0x06001AF1 RID: 6897 RVA: 0x001C48C8 File Offset: 0x001C38C8
		internal override int ᜀ()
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
			return 28;
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x001C4908 File Offset: 0x001C3908
		internal ᜀ()
		{
			this.ᜂ = -131071;
			this.ᜃ = 2563;
			this.ᜄ = new byte[20];
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x001C4940 File Offset: 0x001C3940
		internal override void ᜁ(byte[] A_0, int A_1)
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
			this.ᜂ = spr\u2562.ᜃ(A_0, ref A_1);
			this.ᜃ = spr\u2562.ᜃ(A_0, ref A_1);
			this.ᜄ = spr\u2562.ᜀ(A_0, 20, ref A_1);
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x001C49A8 File Offset: 0x001C39A8
		internal override int ᜀ(byte[] A_0, int A_1)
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
			spr\u2562.ᜀ(A_0, ref A_1, -131071);
			spr\u2562.ᜀ(A_0, ref A_1, 2563);
			this.ᜄ = new byte[]
			{
				byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 101, 202, 1, 184, 252, 161,
				208, 17, 133, 173, 68, 69, 83, 84, 0, 0
			};
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜄ);
			return A_1;
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x001C4A24 File Offset: 0x001C3A24
		internal void ᜀ(sprᤘ A_0)
		{
			int num = 4;
			byte[] array = BitConverter.GetBytes(this.ᜂ);
			A_0.Write(array, 0, num);
			array = BitConverter.GetBytes(this.ᜃ);
			A_0.Write(array, 0, num);
			if (this.ᜄ == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					A_0.Write(new byte[20], 0, 20);
					return;
				}
			}
			A_0.Write(this.ᜄ, 0, 20);
		}

		// Token: 0x04001E94 RID: 7828
		internal new const int ᜀ = 28;

		// Token: 0x04001E95 RID: 7829
		internal new const int ᜁ = 20;

		// Token: 0x04001E96 RID: 7830
		internal new int ᜂ;

		// Token: 0x04001E97 RID: 7831
		internal new int ᜃ;

		// Token: 0x04001E98 RID: 7832
		internal new byte[] ᜄ;
	}
}
