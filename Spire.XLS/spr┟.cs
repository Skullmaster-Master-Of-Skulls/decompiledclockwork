using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x02000267 RID: 615
[CLSCompliant(false)]
internal abstract class spr\u251F : BiffRecordRaw, IDisposable
{
	// Token: 0x060024D3 RID: 9427 RVA: 0x00155D68 File Offset: 0x00154D68
	protected spr\u251F()
	{
		if (this.NeedDataArray)
		{
			this.ᜀ = new byte[0];
		}
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x00155D94 File Offset: 0x00154D94
	protected spr\u251F(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x00155DAC File Offset: 0x00154DAC
	protected spr\u251F(BinaryReader A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x00155DC4 File Offset: 0x00154DC4
	protected spr\u251F(int A_0)
	{
		int num = 1;
		base..ctor(A_0);
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帶欸帺丼娾㍀㕂⁄", num), RecordTableEnumerator.b("收尸䠺堼䴾㝀♂⅄杆⑈⹊⁌⁎⍐⩒畔㑖㙘⹚㍜⭞䅠\u0e62\u1064ᑦᵨ䭪ཬ੮兰ᑲݴቶᡸ\u0f7a\u187cൾꆀ\uf782\ued84\ue686\ue788ꮊ\uf78c\uea8e\ue390ﲒ뮔", num));
		}
		this.ᜀ = new byte[A_0];
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x00155E18 File Offset: 0x00154E18
	protected virtual void ᜣ()
	{
		try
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
			this.ᜱ();
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x00155E74 File Offset: 0x00154E74
	public virtual byte[] ᜯ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ(ExcelVersion.Version97to2003);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_006B;
			}
			IL_001C:
			if (base.NeedInfill)
			{
				num = 1;
				continue;
			}
			break;
			IL_0008:
			goto IL_001C;
		}
		IL_006B:
		return this.ᜀ;
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x00155EF4 File Offset: 0x00154EF4
	public virtual void ᜁ(byte[] A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.ᜀ = A_0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				num = 0;
				continue;
			}
			IL_001C:
			if (A_0 != null)
			{
				num = 2;
				continue;
			}
			break;
			IL_0008:
			goto IL_001C;
		}
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x00155F6C File Offset: 0x00154F6C
	public virtual bool ᜭ()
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
		return this.ᜁ;
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x00155FB0 File Offset: 0x00154FB0
	public virtual void ᜌ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x00155FF4 File Offset: 0x00154FF4
	public virtual int ᜀ(BinaryWriter A_0, DataProvider A_1, IEncryptor A_2, int A_3)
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
		return this.ᜀ(A_0, A_2, A_3);
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x0015603C File Offset: 0x0015503C
	public virtual int ᜀ(BinaryWriter A_0, IEncryptor A_1, int A_2)
	{
		int num = 18;
		int num2 = 14;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				this.ᜀ(ExcelVersion.Version97to2003);
				goto IL_00B2;
			case 1:
				goto IL_021D;
			case 2:
				goto IL_021D;
			case 3:
				num3 = 0;
				goto IL_0103;
			case 4:
				if (num4 > 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_02A0;
			case 5:
				num2 = 11;
				continue;
			case 6:
				num2 = 9;
				continue;
			case 7:
				goto IL_0126;
			case 8:
				goto IL_0249;
			case 9:
				num3 = this.ᜀ.Length;
				goto IL_0103;
			case 10:
			{
				int startDecodingOffset = this.StartDecodingOffset;
				A_1.Encrypt(this.ᜀ, startDecodingOffset, this.m_iLength - startDecodingOffset, (long)(A_2 + startDecodingOffset));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B2;
				default:
					if (false)
					{
					}
					num2 = 19;
					continue;
				}
				break;
			}
			case 11:
				if (A_1 != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_012B;
			case 12:
				if (this.m_iLength < 0)
				{
					num2 = 8;
					continue;
				}
				A_0.Write((ushort)this.m_iCode);
				A_0.Write((ushort)this.m_iLength);
				A_2 += 4;
				num2 = 16;
				continue;
			case 13:
				goto IL_0074;
			case 15:
				if (base.NeedInfill)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				base.NeedInfill = true;
				num2 = 1;
				continue;
			case 16:
				if (this.ᜀ != null)
				{
					num2 = 6;
					continue;
				}
				num2 = 3;
				continue;
			case 17:
				if (num4 < this.m_iLength)
				{
					num2 = 7;
					continue;
				}
				num2 = 4;
				continue;
			case 18:
				goto IL_0149;
			case 19:
				goto IL_012B;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 15;
			continue;
			IL_00B2:
			num2 = 2;
			continue;
			IL_0103:
			num4 = num3;
			num2 = 17;
			continue;
			IL_012B:
			A_0.Write(this.ᜀ, 0, this.m_iLength);
			num2 = 18;
			continue;
			IL_021D:
			num2 = 12;
		}
		IL_0074:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_0126:
		throw new ApplicationException(RecordTableEnumerator.b("ч⽉≋⥍\u244f㩑瑓㥕㹗穙㡛㽝ᑟ\u0361䑣ཥ᭧䩩୫ᱭᕯ፱s፵\u0a77婹ࡻᙽ\ue17f\uec81ꒃ\uef85\ue687ﺉ\ue98bﲍﺏ\uf391\uf893뚕\ueb97\uee99\uf39b\uec9d솟얡솣蚥쮧얩슫\udaad톯\udbb1\udab3억隷\uf5b9\udebb풽ꖿꇁ냃\ue6c5鳇돉볋ꯍ\uf0cf믑ꟓ\uf6d5", num) + base.GetType().Name);
		IL_0149:
		goto IL_02A0;
		IL_0249:
		throw new ApplicationException(RecordTableEnumerator.b("\u1f47㡉⍋⁍㝏牑\u0653㍕㭗㕙⹛㩝䁟١գብ१䩩իmᙯ\u1b71ᡳ\u1a75噷婹", num) + base.TypeCode.ToString());
		IL_02A0:
		return this.m_iLength + 4;
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x001562F4 File Offset: 0x001552F4
	public virtual void ᜀ(DataProvider A_0, int A_1, int A_2, ExcelVersion A_3)
	{
		for (;;)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				this.ᜀ = new byte[A_2];
				this.m_iLength = A_2;
				A_0.CopyTo(A_1, this.ᜀ, 0, A_2);
				this.ᜂ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!this.NeedDataArray)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						this.ᜀ = new byte[0];
						this.AutoGrowData = true;
						num = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
				break;
			}
			}
		}
	}

	// Token: 0x060024DF RID: 9439
	public abstract void ᜀ(ExcelVersion A_0);

	// Token: 0x060024E0 RID: 9440 RVA: 0x001563A8 File Offset: 0x001553A8
	public virtual void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
	{
		int num = 18;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.m_iLength > 0)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				return;
			case 1:
				A_0.WriteBytes(A_1, this.ᜀ, 0, this.m_iLength);
				num2 = 4;
				continue;
			case 2:
				goto IL_0054;
			case 4:
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				this.ᜀ(ExcelVersion.Version97to2003);
				break;
			}
			num2 = 0;
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("㡇㡉⍋㡍㥏㙑ㅓ\u2455", num));
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x00156474 File Offset: 0x00155474
	protected void ᜂ(int A_0, int A_1)
	{
		int num = 18;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = this.ᜀ.Length;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (A_1 > num2)
					{
						num3 = 3;
						continue;
					}
					num3 = 9;
					continue;
				case 1:
					num3 = 4;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						if (false)
						{
						}
						if (A_0 >= 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_00B1;
					}
					break;
				case 3:
					goto IL_00AF;
				case 4:
					if (A_0 > num2)
					{
						num3 = 8;
						continue;
					}
					num3 = 7;
					continue;
				case 5:
					goto IL_012E;
				case 6:
					goto IL_0095;
				case 7:
					if (A_1 >= 0)
					{
						num3 = 6;
						continue;
					}
					goto IL_007C;
				case 8:
					goto IL_0110;
				case 9:
					if (A_1 + A_0 > num2)
					{
						num3 = 5;
						continue;
					}
					return;
				}
				break;
				IL_0095:
				num3 = 0;
			}
		}
		IL_007C:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⑇⽉≋⥍\u244f㩑", num), "");
		IL_00AF:
		goto IL_007C;
		IL_00B1:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("❇ⱉ⩋㵍㕏♑", num), "");
		IL_0110:
		goto IL_00B1;
		IL_012E:
		throw new ArgumentException(RecordTableEnumerator.b("ч⽉≋⥍\u244f㩑瑓㥕⩗穙㍛㡝\u065fᅡţብ䡧ɩ൫ᵭ偯ձٳ\u1975ᙷᵹ屻ࡽ\ue17f\uee81\uf183\ue385ꚇ", num), RecordTableEnumerator.b("⑇⽉≋⥍\u244f㩑瑓灕硗㕙㩛㡝\u135fݡ\u1063", num));
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x001565D4 File Offset: 0x001555D4
	protected new byte[] ᜃ(int A_0, int A_1)
	{
		if (A_1 != 0)
		{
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
				this.ᜂ(A_0, A_1);
				byte[] array = new byte[A_1];
				Buffer.BlockCopy(this.ᜀ, A_0, array, 0, A_1);
				return array;
			}
			}
		}
		if (true)
		{
		}
		return new byte[0];
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x0015663C File Offset: 0x0015563C
	protected byte ᜎ(int A_0)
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
		this.ᜂ(A_0, 1);
		return this.ᜀ[A_0];
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x00156688 File Offset: 0x00155688
	protected ushort ᜌ(int A_0)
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
		this.ᜂ(A_0, 2);
		return BitConverter.ToUInt16(this.ᜀ, A_0);
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x001566D8 File Offset: 0x001556D8
	protected short ᜐ(int A_0)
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
		this.ᜂ(A_0, 2);
		return BitConverter.ToInt16(this.ᜀ, A_0);
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x00156728 File Offset: 0x00155728
	protected int ᜑ(int A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜂ(A_0, 4);
		return BitConverter.ToInt32(this.ᜀ, A_0);
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x00156778 File Offset: 0x00155778
	protected uint \u1714(int A_0)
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
		this.ᜂ(A_0, 4);
		return BitConverter.ToUInt32(this.ᜀ, A_0);
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x001567C8 File Offset: 0x001557C8
	protected long \u1712(int A_0)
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
		this.ᜂ(A_0, 28);
		return BitConverter.ToInt64(this.ᜀ, A_0);
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x00156818 File Offset: 0x00155818
	protected ulong ᜋ(int A_0)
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
		this.ᜂ(A_0, 8);
		return BitConverter.ToUInt64(this.ᜀ, A_0);
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x00156868 File Offset: 0x00155868
	protected float \u1713(int A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜂ(A_0, 4);
		return BitConverter.ToSingle(this.ᜀ, A_0);
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x001568B8 File Offset: 0x001558B8
	protected double ᜍ(int A_0)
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
		this.ᜂ(A_0, 8);
		return BitConverter.ToDouble(this.ᜀ, A_0);
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x00156908 File Offset: 0x00155908
	protected bool ᜁ(int A_0, int A_1)
	{
		int num = 1;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				goto IL_009E;
			case 3:
				if (A_1 <= 7)
				{
					goto IL_00A0;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A0;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			if (A_1 < 0)
			{
				break;
			}
			num2 = 0;
		}
		IL_0041:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唶倸伺洼倾㉀", num), RecordTableEnumerator.b("甶倸伺ᴼ漾⹀あⱄ㍆⁈⑊⍌潎㉐㉒㭔睖㭘㹚絜╞Ѡᅢ\u0a64୦౨ᡪṬ佮ṰŲ啴ၶ\u0b78Ṻᱼ\u0b7e\ue480\uf182ꖄ\uf386\ue188\uea8a\ue38c꾎Ꚑ붒", num));
		IL_009E:
		goto IL_0041;
		IL_00A0:
		this.ᜂ(A_0, 1);
		return ((int)this.ᜀ[A_0] & (1 << A_1)) != 0;
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x001569D4 File Offset: 0x001559D4
	protected string ᜀ(ref int A_0, out bool A_1)
	{
		if (true)
		{
		}
		int num = (int)this.ᜌ(A_0);
		A_0 += 2;
		A_1 = false;
		if (num <= 0)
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
				A_0++;
				return string.Empty;
			}
		}
		int num2;
		string text = this.ᜀ(A_0, num, out num2);
		A_0 += num2 + 1;
		A_1 = num2 == num;
		return text;
	}

	// Token: 0x060024EE RID: 9454 RVA: 0x00156A50 File Offset: 0x00155A50
	protected string ᜋ(ref int A_0)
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
		bool flag;
		return this.ᜀ(ref A_0, out flag);
	}

	// Token: 0x060024EF RID: 9455 RVA: 0x00156A94 File Offset: 0x00155A94
	protected string ᜀ(ref int A_0, int A_1)
	{
		if (A_1 <= 0)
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
				return string.Empty;
			}
		}
		int num;
		string text = this.ᜀ(A_0, A_1, out num);
		A_0 += num + 1;
		return text;
	}

	// Token: 0x060024F0 RID: 9456 RVA: 0x00156AF0 File Offset: 0x00155AF0
	protected string ᜏ(int A_0)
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
		int num = (int)this.ᜀ[A_0];
		return this.ᜅ(A_0 + 1, num);
	}

	// Token: 0x060024F1 RID: 9457 RVA: 0x00156B40 File Offset: 0x00155B40
	protected string ᜀ(int A_0, out int A_1)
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
		int num = (int)this.ᜀ[A_0];
		return this.ᜀ(A_0 + 1, num, out A_1);
	}

	// Token: 0x060024F2 RID: 9458 RVA: 0x00156B90 File Offset: 0x00155B90
	protected internal string ᜅ(int A_0, int A_1)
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
		int num;
		return this.ᜀ(A_0, A_1, out num);
	}

	// Token: 0x060024F3 RID: 9459 RVA: 0x00156BD8 File Offset: 0x00155BD8
	protected internal string ᜀ(int A_0, int A_1, out int A_2)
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
		return this.ᜀ(A_0, A_1, out A_2, false);
	}

	// Token: 0x060024F4 RID: 9460 RVA: 0x00156C20 File Offset: 0x00155C20
	protected internal string ᜀ(int A_0, int A_1, out int A_2, bool A_3)
	{
		int num = 7;
		for (;;)
		{
			byte b = this.ᜀ[A_0];
			int num2 = 3;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_006F;
				case 1:
					if (num3 > this.m_iLength)
					{
						num2 = 2;
						continue;
					}
					num2 = 8;
					continue;
				case 2:
					goto IL_0145;
				case 3:
					if (b != 0)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_0091;
				case 4:
					num2 = 11;
					continue;
				case 5:
					num4 = 2 * A_1;
					goto IL_011C;
				case 6:
					goto IL_0091;
				case 7:
					num4 = A_1;
					goto IL_011C;
				case 8:
					if (b == 0)
					{
						num2 = 9;
						continue;
					}
					num2 = 0;
					continue;
				case 9:
					A_2 = A_1;
					this.ᜂ(A_0 + 1, A_1);
					num2 = 10;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						goto IL_00FE;
					}
					break;
				case 11:
					if (A_3)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				}
				break;
				IL_0091:
				num2 = 7;
				continue;
				IL_0123:
				num2 = 1;
				continue;
				IL_011C:
				num3 = num4;
				num3 += A_0 + 1;
				goto IL_0123;
			}
		}
		IL_006F:
		A_2 = (A_3 ? A_1 : (A_1 * 2));
		this.ᜂ(A_0 + 1, A_2);
		return Encoding.Unicode.GetString(this.ᜀ, A_0 + 1, A_2);
		IL_00FE:
		if (false)
		{
		}
		return BiffRecordRaw.LatinEncoding.GetString(this.ᜀ, A_0 + 1, A_1);
		IL_0145:
		throw new sprῩ(string.Format(RecordTableEnumerator.b("渼䬾㍀⩂⭄⁆楈⩊⍌⭎煐㹒\u0a54㍖㡘⽚㱜罞`ᅢᝤ٦\u1068䭪६n兰ᵲ\u1a74Ͷ奸ᵺᑼ\u0b7eꆀ\ue682\ue484\ue486\ue188ꮊ\ue28cﮎ戀\uf692\ue794랖\ue298ꮚ\ue09c놞", num), base.TypeCode));
	}

	// Token: 0x060024F5 RID: 9461 RVA: 0x00156DCC File Offset: 0x00155DCC
	protected string ᜀ(int A_0, IList<int> A_1, int A_2, ref int A_3, out int A_4, out byte[] A_5, out byte[] A_6)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				string text = null;
				int num = 3;
				A_5 = null;
				A_6 = null;
				ushort num2 = BitConverter.ToUInt16(this.ᜀ, A_0);
				byte b = this.ᜀ[A_0 + 2];
				bool flag = (b & 1) == 1;
				bool flag2 = (b & 4) != 0;
				bool flag3 = (b & 8) != 0;
				int num3 = 3;
				short num4 = 0;
				int num5 = 0;
				int num6 = 8;
				for (;;)
				{
					int num7;
					int num8;
					int num10;
					int num9;
					Encoding encoding;
					string text2;
					int num12;
					Encoding encoding2;
					string text3;
					Encoding encoding3;
					switch (num6)
					{
					case 0:
						goto IL_04FC;
					case 1:
						goto IL_0456;
					case 2:
						if (text == null)
						{
							num6 = 35;
							continue;
						}
						return text;
					case 3:
						goto IL_04BD;
					case 4:
						if (this.ᜀ[num7 + num8] == 1)
						{
							num6 = 26;
							continue;
						}
						goto IL_043C;
					case 5:
						num4 = this.ᜐ(A_0 + num3);
						num3 += 2;
						num += 2;
						num6 = 9;
						continue;
					case 6:
						num9 = (int)num2 - num10;
						goto IL_0257;
					case 7:
						goto IL_0456;
					case 8:
						if (true)
						{
						}
						if (flag3)
						{
							num6 = 5;
							continue;
						}
						goto IL_0171;
					case 9:
						goto IL_0171;
					case 10:
						encoding = Encoding.Unicode;
						goto IL_0422;
					case 11:
						A_6 = this.ᜃ(A_0 + num, num5);
						num += num5;
						num6 = 0;
						continue;
					case 12:
						goto IL_043C;
					case 13:
						if (!flag)
						{
							num6 = 17;
							continue;
						}
						num6 = 31;
						continue;
					case 14:
					{
						string @string;
						text2 = @string;
						goto IL_02E3;
					}
					case 15:
					{
						int num11 = (int)(num4 * 4);
						A_5 = this.ᜃ(A_0 + num, num11);
						num += num11;
						num6 = 3;
						continue;
					}
					case 16:
					{
						if (num12 <= num8)
						{
							num6 = 38;
							continue;
						}
						string string2 = encoding2.GetString(this.ᜀ, num7, num8);
						num6 = 46;
						continue;
					}
					case 17:
						num6 = 42;
						continue;
					case 18:
					{
						string string2;
						text3 = string2;
						goto IL_0350;
					}
					case 19:
						goto IL_0478;
					case 20:
						if (flag3)
						{
							num6 = 15;
							continue;
						}
						goto IL_04BD;
					case 21:
						num6 = 45;
						continue;
					case 22:
						if (num10 >= (int)num2)
						{
							num6 = 19;
							continue;
						}
						num6 = 36;
						continue;
					case 23:
						num5 = this.ᜑ(A_0 + num3);
						num3 += 4;
						num += 4;
						num6 = 24;
						continue;
					case 24:
						goto IL_01B3;
					case 25:
						if (flag2)
						{
							num6 = 23;
							continue;
						}
						goto IL_01B3;
					case 26:
						goto IL_03CD;
					case 27:
						if (!flag)
						{
							num6 = 21;
							continue;
						}
						num6 = 10;
						continue;
					case 28:
						num9 = ((int)num2 - num10) * 2;
						goto IL_0257;
					case 29:
						num6 = 4;
						continue;
					case 30:
						num10 += (flag ? (num8 / 2) : num8);
						num6 = 43;
						continue;
					case 31:
						encoding3 = Encoding.Unicode;
						goto IL_0200;
					case 32:
						goto IL_02BD;
					case 33:
					{
						string string2;
						text3 = text + string2;
						goto IL_0350;
					}
					case 34:
						num6 = 33;
						continue;
					case 35:
						goto IL_0537;
					case 36:
						if (!flag)
						{
							num6 = 39;
							continue;
						}
						num6 = 28;
						continue;
					case 37:
						if (flag2)
						{
							num6 = 11;
							continue;
						}
						goto IL_04FC;
					case 38:
					{
						string @string = encoding2.GetString(this.ᜀ, num7, num12);
						num6 = 40;
						continue;
					}
					case 39:
						num6 = 6;
						continue;
					case 40:
						if (text != null)
						{
							num6 = 32;
							continue;
						}
						num6 = 14;
						continue;
					case 41:
					{
						string @string;
						text2 = text + @string;
						goto IL_02E3;
					}
					case 42:
						encoding3 = BiffRecordRaw.LatinEncoding;
						goto IL_0200;
					case 43:
						if (this.ᜀ[num7 + num8] != 0)
						{
							num6 = 29;
							continue;
						}
						goto IL_03CD;
					case 44:
						goto IL_0478;
					case 45:
						encoding = BiffRecordRaw.LatinEncoding;
						goto IL_0422;
					case 46:
						if (text != null)
						{
							num6 = 34;
							continue;
						}
						num6 = 18;
						continue;
					}
					break;
					IL_0171:
					num6 = 25;
					continue;
					IL_01B3:
					num7 = A_0 + num3;
					num10 = 0;
					num6 = 13;
					continue;
					IL_0200:
					encoding2 = encoding3;
					num6 = 1;
					continue;
					IL_0257:
					num12 = num9;
					int num13 = BiffRecordRaw.FindNextBreak(A_1, A_2, num7, ref A_3);
					num8 = num13 - num7;
					num6 = 16;
					continue;
					IL_02BD:
					num6 = 41;
					continue;
					IL_04FC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02BD;
					default:
						if (false)
						{
						}
						A_4 = num;
						num6 = 2;
						continue;
					}
					IL_02E3:
					text = text2;
					num += num12;
					num6 = 44;
					continue;
					IL_0350:
					text = text3;
					num6 = 30;
					continue;
					IL_03CD:
					flag = this.ᜀ[num7 + num8] == 1;
					num6 = 27;
					continue;
					IL_0422:
					encoding2 = encoding;
					num7++;
					num++;
					num6 = 12;
					continue;
					IL_043C:
					num7 += num8;
					num += num8;
					num6 = 7;
					continue;
					IL_0456:
					num6 = 22;
					continue;
					IL_0478:
					num6 = 20;
					continue;
					IL_04BD:
					num6 = 37;
				}
			}
			IL_0537:
			return string.Empty;
		}
	}

	// Token: 0x060024F6 RID: 9462 RVA: 0x0015731C File Offset: 0x0015631C
	protected TAddr \u1716(int A_0)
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
		return new TAddr
		{
			FirstRow = (int)this.ᜌ(A_0),
			LastRow = (int)this.ᜌ(A_0 + 2),
			FirstCol = (int)this.ᜌ(A_0 + 4),
			LastCol = (int)this.ᜌ(A_0 + 6)
		};
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x001573A0 File Offset: 0x001563A0
	protected Rectangle ᜊ(int A_0)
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
		int num = (int)this.ᜌ(A_0);
		int num2 = (int)this.ᜌ(A_0 + 2);
		int num3 = (int)this.ᜌ(A_0 + 4);
		int num4 = (int)this.ᜌ(A_0 + 6);
		return Rectangle.FromLTRB(num3, num, num4, num2);
	}

	// Token: 0x060024F8 RID: 9464 RVA: 0x0015740C File Offset: 0x0015640C
	protected void ᜄ(int A_0, int A_1)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			byte[] array;
			int num3;
			int num4;
			switch (num)
			{
			case 0:
				num2 = 0;
				goto IL_00FA;
			case 1:
				Buffer.BlockCopy(this.ᜀ, 0, array, 0, num3);
				num = 3;
				continue;
			case 2:
				array = new byte[num4];
				num = 4;
				continue;
			case 3:
				goto IL_0074;
			case 4:
				if (num3 > 0)
				{
					goto IL_0160;
				}
				goto IL_0074;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0160;
				default:
					if (false)
					{
					}
					if (num4 > num3)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			case 7:
				if (A_0 + A_1 > this.ᜀ.Length)
				{
					num = 13;
					continue;
				}
				return;
			case 8:
				if (true)
				{
				}
				num = 7;
				continue;
			case 9:
				num2 = this.ᜀ.Length;
				goto IL_00FA;
			case 10:
				return;
			case 11:
				if (this.ᜀ != null)
				{
					num = 12;
					continue;
				}
				num = 0;
				continue;
			case 12:
				num = 9;
				continue;
			case 13:
				goto IL_005A;
			}
			if (this.ᜀ != null)
			{
				num = 8;
				continue;
			}
			IL_005A:
			num = 11;
			continue;
			IL_0074:
			this.ᜀ = array;
			num = 10;
			continue;
			IL_00FA:
			num3 = num2;
			num4 = Math.Min(A_0 * 2 + A_1 + 16, this.MaximumMemorySize);
			num = 6;
			continue;
			IL_0160:
			num = 1;
		}
	}

	// Token: 0x060024F9 RID: 9465 RVA: 0x00157594 File Offset: 0x00156594
	protected internal void \u1715(int A_0)
	{
		if (this.ᜀ.Length > A_0)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
		byte[] array = new byte[A_0];
		Buffer.BlockCopy(this.ᜀ, 0, array, 0, this.ᜀ.Length);
		this.ᜀ = array;
	}

	// Token: 0x060024FA RID: 9466 RVA: 0x00157604 File Offset: 0x00156604
	protected internal void ᜀ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 10;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.AutoGrowData)
				{
					num2 = 1;
					continue;
				}
				num2 = 11;
				continue;
			case 1:
				this.ᜄ(A_0, A_3);
				num2 = 4;
				continue;
			case 2:
				if (A_2 < 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 8;
				continue;
			case 3:
				if (A_2 + A_3 > A_1.Length)
				{
					num2 = 10;
					continue;
				}
				num2 = 0;
				continue;
			case 4:
				goto IL_0142;
			case 6:
				goto IL_007C;
			case 7:
				goto IL_01ED;
			case 8:
				if (A_3 < 0)
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 9:
				goto IL_010E;
			case 10:
				goto IL_00C0;
			case 11:
				if (A_0 + A_3 > this.ᜀ.Length)
				{
					num2 = 9;
					continue;
				}
				goto IL_01F2;
			case 12:
				goto IL_00E2;
			}
			if (A_1 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0147;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 6;
					break;
				}
			}
			else
			{
				num2 = 2;
			}
		}
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㘿⍁⡃㍅ⵇ", num));
		IL_00C0:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㘿⍁⡃㍅ⵇ", num), RecordTableEnumerator.b("ဿⵁ㝃⽅㱇⍉⍋⁍灏㵑♓癕㑗㽙㉛㥝ᑟ\u0a61䑣\u0e65१ᥩ䱫ᥭɯᵱ\u1a73ᅵ塷౹ᵻች\uf57f\ue781ꪃ", num));
		IL_00E2:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("〿ⵁ㝃", num), RecordTableEnumerator.b("ဿⵁ㝃⽅㱇⍉⍋⁍灏ㅑ㕓㡕㙗㕙⡛繝ɟݡ䑣ᱥ൧ᡩ\u036bɭᕯűݳ塵", num));
		IL_010E:
		goto IL_0147;
		IL_0142:
		goto IL_01F2;
		IL_0147:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⴿᵁ⁃❅㱇⭉", num), RecordTableEnumerator.b("\u093fⱁぃ⍅㩇⑉ⵋ≍灏㍑♓\u2455㥗⍙籛ⵝय़ᡡţ䙥ŧᥩ䱫\u1a6dὯᵱ味յᕷ᭹ၻች깿", num));
		IL_01ED:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⰿ❁⩃ⅅ㱇≉", num), RecordTableEnumerator.b("\u0c3f❁⩃ⅅ㱇≉汋⅍㙏牑こ㝕ⱗ㭙籛⩝ཟ䉡ݣ॥ᡧ፩䱫\u036dկűs噵\u1a77ό屻\u197d\uf27f\ue781\ue583\uf285\ued87\uf889겋揄\uf88f\uf791望뚕\ue297ﾙ\uee9b\uf19d躟", num));
		IL_01F2:
		Buffer.BlockCopy(A_1, A_2, this.ᜀ, A_0, A_3);
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x00157814 File Offset: 0x00156814
	protected internal void ᜁ(int A_0, byte[] A_1)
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
		this.ᜀ(A_0, A_1, 0, A_1.Length);
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x0015785C File Offset: 0x0015685C
	protected internal void ᜀ(int A_0, byte A_1)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0050;
			case 2:
				this.ᜄ(A_0, 1);
				num = 1;
				continue;
			}
			if (!this.AutoGrowData)
			{
				goto IL_006E;
			}
			num = 2;
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		IL_006E:
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x001578E0 File Offset: 0x001568E0
	protected internal void ᜀ(int A_0, byte A_1, int A_2)
	{
		byte[] array;
		for (;;)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005B:
				num = 0;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				array = new byte[A_2];
				num2 = 0;
				num = 3;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0063;
				case 1:
					if (num2 >= A_2)
					{
						goto IL_005B;
					}
					array[num2] = A_1;
					num2++;
					num = 2;
					continue;
				case 2:
					goto IL_004F;
				case 3:
					goto IL_004F;
				}
				break;
				IL_004F:
				num = 1;
			}
		}
		IL_0063:
		this.ᜀ(A_0, array, 0, A_2);
	}

	// Token: 0x060024FE RID: 9470 RVA: 0x00157978 File Offset: 0x00156978
	protected internal void ᜀ(int A_0, ushort A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜄ(A_0, 2);
				num = 1;
				continue;
			case 1:
				goto IL_0048;
			}
			if (!this.AutoGrowData)
			{
				goto IL_006E;
			}
			num = 0;
		}
		IL_0048:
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
			break;
		}
		IL_006E:
		byte b = (byte)(A_1 & 255);
		byte b2 = (byte)((A_1 >> 8) & 255);
		this.ᜀ[A_0] = b;
		this.ᜀ[A_0 + 1] = b2;
	}

	// Token: 0x060024FF RID: 9471 RVA: 0x00157A1C File Offset: 0x00156A1C
	protected internal void ᜀ(int A_0, short A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 2);
	}

	// Token: 0x06002500 RID: 9472 RVA: 0x00157A68 File Offset: 0x00156A68
	protected internal void ᜆ(int A_0, int A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				this.ᜄ(A_0, 4);
				num = 1;
				continue;
			case 1:
				goto IL_0050;
			}
			if (!this.AutoGrowData)
			{
				goto IL_006E;
			}
			num = 0;
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		IL_006E:
		Buffer.BlockCopy(BitConverter.GetBytes(A_1), 0, this.ᜀ, A_0, 4);
	}

	// Token: 0x06002501 RID: 9473 RVA: 0x00157AF8 File Offset: 0x00156AF8
	protected internal void ᜀ(int A_0, uint A_1)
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
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 4);
	}

	// Token: 0x06002502 RID: 9474 RVA: 0x00157B44 File Offset: 0x00156B44
	protected internal void ᜀ(int A_0, long A_1)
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
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 8);
	}

	// Token: 0x06002503 RID: 9475 RVA: 0x00157B90 File Offset: 0x00156B90
	protected internal void ᜀ(int A_0, ulong A_1)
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
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 8);
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x00157BDC File Offset: 0x00156BDC
	protected internal void ᜀ(int A_0, float A_1)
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
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 4);
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x00157C28 File Offset: 0x00156C28
	protected internal void ᜀ(int A_0, double A_1)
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
		this.ᜀ(A_0, BitConverter.GetBytes(A_1), 0, 8);
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x00157C74 File Offset: 0x00156C74
	protected internal void ᜀ(int A_0, bool A_1, int A_2)
	{
		int num = 5;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.AutoGrowData)
				{
					num2 = 5;
					continue;
				}
				goto IL_0056;
			case 1:
				if (A_1)
				{
					num2 = 3;
					continue;
				}
				goto IL_0125;
			case 2:
				num2 = 8;
				continue;
			case 3:
				goto IL_006C;
			case 4:
				goto IL_00BE;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					this.ᜄ(A_0, 1);
					num2 = 6;
					continue;
				}
				break;
			case 6:
				goto IL_0056;
			case 8:
				if (A_2 > 7)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_2 >= 0)
			{
				if (true)
				{
				}
				num2 = 2;
				continue;
			}
			goto IL_00EB;
			IL_0056:
			num2 = 1;
		}
		IL_006C:
		byte[] array = this.ᜀ;
		array[A_0] |= (byte)(1 << A_2);
		return;
		IL_00BE:
		IL_00EB:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夺吼䬾ᅀⱂ㙄", num), RecordTableEnumerator.b("示吼䬾慀ፂ⩄㑆⁈㽊\u244c⁎㽐獒㙔㙖㝘筚㽜㩞䅠ᥢdᕦ٨䭪ɬᵮ兰ᑲݴቶᡸ\u0f7a\u187cൾꆀ\uf782\ued84\ue686\ue788ꮊ몌ꆎ", num));
		IL_0125:
		byte[] array2 = this.ᜀ;
		array2[A_0] &= (byte)(~(byte)(1 << A_2));
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x00157DC8 File Offset: 0x00156DC8
	protected internal void ᜀ(ref int A_0, string A_1, bool A_2)
	{
		int num = 9;
		byte[] bytes;
		for (;;)
		{
			Encoding encoding2;
			Encoding encoding;
			switch (num)
			{
			case 0:
				encoding = encoding2;
				goto IL_00F3;
			case 1:
				goto IL_0064;
			case 2:
				goto IL_0056;
			case 3:
				if (!A_2)
				{
					num = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 4:
				num = 1;
				continue;
			case 5:
				goto IL_009C;
			case 6:
				if (true)
				{
				}
				encoding = Encoding.Unicode;
				goto IL_00F3;
			case 7:
				if (!A_2)
				{
					num = 4;
					continue;
				}
				num = 2;
				continue;
			case 8:
				num = 11;
				continue;
			case 10:
				num = 6;
				continue;
			case 11:
				if (A_1.Length == 0)
				{
					num = 5;
					continue;
				}
				goto IL_009E;
			}
			if (A_1 != null)
			{
				num = 8;
				continue;
			}
			break;
			IL_009E:
			encoding2 = Encoding.Default;
			num = 3;
			continue;
			IL_00F3:
			encoding2 = encoding;
			bytes = encoding2.GetBytes(A_1);
			num = 7;
		}
		return;
		IL_0056:
		byte b = 0;
		goto IL_011D;
		IL_0064:
		b = 1;
		goto IL_011D;
		IL_009C:
		return;
		IL_011D:
		byte b2 = b;
		this.ᜀ(A_0, b2);
		this.ᜀ(A_0 + 1, bytes, 0, bytes.Length);
		A_0 += bytes.Length + 1;
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x00157F18 File Offset: 0x00156F18
	protected internal int ᜂ(int A_0, string A_1)
	{
		if (spr\u251F.ᜀ(A_1))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0020;
				}
			}
			IL_0020:
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ(A_0, A_1, true, true);
		}
		return this.ᜁ(A_0, A_1);
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x00157F70 File Offset: 0x00156F70
	internal static bool ᜀ(string A_0)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 7;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					num = 9;
					continue;
				case 1:
					return flag;
				case 2:
					return flag;
				case 3:
					goto IL_0087;
				case 4:
					if (A_0[num2] > '\u007f')
					{
						num = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (false)
						{
						}
						num2++;
						num = 5;
						continue;
					}
					break;
				case 5:
					if (true)
					{
					}
					goto IL_0087;
				case 6:
					goto IL_0092;
				case 7:
					if (A_0 == null)
					{
						num = 0;
						continue;
					}
					num = 10;
					continue;
				case 8:
					flag = false;
					num = 2;
					continue;
				case 9:
					num3 = 0;
					goto IL_00F0;
				case 10:
					num3 = A_0.Length;
					goto IL_00F0;
				}
				break;
				IL_0092:
				int num4;
				if (num2 >= num4)
				{
					num = 1;
					continue;
				}
				num = 4;
				continue;
				IL_0087:
				num = 6;
				continue;
				IL_00F0:
				num4 = num3;
				num2 = 0;
				num = 3;
			}
		}
		return flag;
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x00158080 File Offset: 0x00157080
	protected internal int ᜁ(int A_0, string A_1)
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
		return this.ᜁ(A_0, A_1, false, false);
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x001580C8 File Offset: 0x001570C8
	protected internal int ᜁ(int A_0, string A_1, bool A_2, bool A_3)
	{
		int num = 4;
		byte[] bytes;
		for (;;)
		{
			Encoding encoding;
			switch (num)
			{
			case 0:
				if (A_2)
				{
					num = 7;
					continue;
				}
				return 0;
			case 1:
				if (A_1.Length == 0)
				{
					num = 12;
					continue;
				}
				num = 6;
				continue;
			case 2:
				goto IL_0065;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0106;
				}
				break;
			case 5:
				encoding = Encoding.Default;
				goto IL_010F;
			case 6:
				if (!A_3)
				{
					num = 11;
					continue;
				}
				num = 5;
				continue;
			case 7:
				goto IL_00C7;
			case 8:
				num = 3;
				continue;
			case 9:
				if (!A_3)
				{
					num = 8;
					continue;
				}
				if (true)
				{
				}
				num = 2;
				continue;
			case 10:
				num = 1;
				continue;
			case 11:
				num = 13;
				continue;
			case 12:
				goto IL_00AE;
			case 13:
				encoding = Encoding.Unicode;
				goto IL_010F;
			}
			if (A_1 != null)
			{
				num = 10;
				continue;
			}
			IL_00AE:
			num = 0;
			continue;
			IL_010F:
			Encoding encoding2 = encoding;
			bytes = encoding2.GetBytes(A_1);
			num = 9;
		}
		IL_0065:
		byte b = 0;
		goto IL_014B;
		IL_00C7:
		this.ᜀ(A_0, 0);
		return 1;
		IL_0106:
		if (false)
		{
		}
		b = 1;
		IL_014B:
		byte b2 = b;
		this.ᜀ(A_0, b2);
		this.ᜀ(A_0 + 1, bytes, 0, bytes.Length);
		return bytes.Length + 1;
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x00158240 File Offset: 0x00157240
	protected internal int ᜀ(int A_0, string A_1)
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
		this.ᜀ(A_0, (byte)A_1.Length);
		return this.ᜁ(A_0 + 1, A_1) + 1;
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x00158298 File Offset: 0x00157298
	protected internal new int ᜃ(int A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_0073;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0063;
			}
			if (A_1 == null)
			{
				num = 0;
			}
			else
			{
				num = 3;
			}
		}
		IL_0063:
		ushort num2 = (ushort)A_1.Length;
		goto IL_0076;
		IL_0073:
		num2 = 0;
		IL_0076:
		ushort num3 = num2;
		this.ᜀ(A_0, num3);
		return 2 + this.ᜁ(A_0 + 2, A_1);
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x00158334 File Offset: 0x00157334
	protected internal int ᜀ(int A_0, string A_1, bool A_2, bool A_3)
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
		this.ᜀ(A_0, (ushort)A_1.Length);
		return 2 + this.ᜁ(A_0 + 2, A_1, A_2, A_3);
	}

	// Token: 0x0600250F RID: 9487 RVA: 0x0015838C File Offset: 0x0015738C
	protected internal void ᜀ(ref int A_0, string A_1)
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
		this.ᜀ(A_0, (ushort)A_1.Length);
		A_0 += 2;
		this.ᜀ(ref A_0, A_1, false);
	}

	// Token: 0x06002510 RID: 9488 RVA: 0x001583E8 File Offset: 0x001573E8
	protected internal void ᜁ(ref int A_0, string A_1, bool A_2)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_0, (ushort)A_1.Length);
		A_0 += 2;
		this.ᜀ(ref A_0, A_1, A_2);
	}

	// Token: 0x06002511 RID: 9489 RVA: 0x00158444 File Offset: 0x00157444
	protected internal void ᜀ(int A_0, TAddr A_1)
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
		this.ᜀ(A_0, (ushort)A_1.FirstRow);
		this.ᜀ(A_0 + 2, (ushort)A_1.LastRow);
		this.ᜀ(A_0 + 4, (ushort)A_1.FirstCol);
		this.ᜀ(A_0 + 6, (ushort)A_1.LastCol);
	}

	// Token: 0x06002512 RID: 9490 RVA: 0x001584C4 File Offset: 0x001574C4
	protected internal void ᜀ(int A_0, Rectangle A_1)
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
		this.ᜀ(A_0, (ushort)A_1.Top);
		this.ᜀ(A_0 + 2, (ushort)A_1.Bottom);
		this.ᜀ(A_0 + 4, (ushort)A_1.Left);
		this.ᜀ(A_0 + 6, (ushort)A_1.Right);
	}

	// Token: 0x06002513 RID: 9491 RVA: 0x00158544 File Offset: 0x00157544
	protected SortedList<spr\u2429, FieldInfo> ᜬ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 8;
			SortedList<spr\u2429, FieldInfo> sortedList;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0165;
				case 1:
					goto IL_0072;
				case 2:
					BiffRecordRaw.ᜃ[this.m_iCode] = sortedList;
					num = 3;
					continue;
				case 3:
					return sortedList;
				case 4:
				{
					object[] customAttributes;
					if (customAttributes.Length > 0)
					{
						num = 5;
						continue;
					}
					goto IL_0165;
				}
				case 5:
				{
					object[] customAttributes;
					FieldInfo fieldInfo;
					sortedList.Add((spr\u2429)customAttributes[0], fieldInfo);
					num = 0;
					continue;
				}
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0165;
					default:
					{
						if (false)
						{
						}
						Type type = base.GetType();
						FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
						sortedList = new SortedList<spr\u2429, FieldInfo>(new spr\u19AF());
						num2 = 0;
						int num3 = fields.Length;
						num = 1;
						continue;
					}
					}
					break;
				case 7:
					goto IL_0072;
				case 9:
				{
					int num3;
					if (num2 >= num3)
					{
						num = 2;
						continue;
					}
					FieldInfo[] fields;
					FieldInfo fieldInfo = fields[num2];
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(spr\u2429), true);
					num = 4;
					continue;
				}
				}
				if (!BiffRecordRaw.ᜃ.TryGetValue(this.m_iCode, out sortedList))
				{
					num = 6;
					continue;
				}
				break;
				IL_0072:
				num = 9;
				continue;
				IL_0165:
				num2++;
				num = 7;
			}
			return sortedList;
		}
		}
	}

	// Token: 0x06002514 RID: 9492 RVA: 0x001586CC File Offset: 0x001576CC
	protected void ᜰ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0073:
			if (true)
			{
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0043;
			}
			break;
		}
		int num2;
		int count;
		IList<spr\u2429> keys;
		IList<FieldInfo> values;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				goto IL_0092;
			case 1:
			{
				if (num2 >= count)
				{
					num = 0;
					continue;
				}
				spr\u2429 spr_u = keys[num2];
				FieldInfo fieldInfo = values[num2];
				fieldInfo.SetValue(this, this.ᜀ(spr_u));
				num2++;
				num = 3;
				continue;
			}
			case 2:
				goto IL_0071;
			case 3:
				goto IL_00D0;
			}
			goto IL_0043;
		}
		IL_0071:
		goto IL_0073;
		IL_0092:
		Debug.IndentLevel = 0;
		return;
		IL_00D0:
		goto IL_0073;
		IL_0043:
		SortedList<spr\u2429, FieldInfo> sortedList = this.ᜬ();
		Debug.IndentLevel = 1;
		keys = sortedList.Keys;
		values = sortedList.Values;
		num2 = 0;
		count = sortedList.Count;
		num = 2;
		goto IL_002C;
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x001587B4 File Offset: 0x001577B4
	protected object ᜀ(spr\u2429 A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2;
			byte b;
			ushort num7;
			ushort num8;
			for (;;)
			{
				IL_00CB:
				num2 = A_0.ᜄ();
				int num3 = 18;
				for (;;)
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
						switch (num3)
						{
						case 0:
							goto IL_018D;
						case 1:
							if (A_0.ᜆ())
							{
								num3 = 21;
								continue;
							}
							num3 = 29;
							continue;
						case 2:
							goto IL_0420;
						case 3:
						{
							b = this.ᜀ[A_0.ᜄ()];
							int num4 = A_0.ᜄ() + (int)b;
							num3 = 13;
							continue;
						}
						case 4:
						{
							if (A_0.ᜃ())
							{
								num3 = 17;
								continue;
							}
							int num5 = A_0.ᜁ();
							num3 = 7;
							continue;
						}
						case 5:
							if (A_0.ᜀ())
							{
								num3 = 3;
								continue;
							}
							num3 = 4;
							continue;
						case 6:
							goto IL_042E;
						case 7:
						{
							int num5;
							switch (num5)
							{
							case 1:
								goto IL_0366;
							case 2:
								num3 = 28;
								continue;
							case 3:
								goto IL_050B;
							case 4:
								goto IL_04E3;
							default:
								num3 = 19;
								continue;
							}
							break;
						}
						case 8:
							goto IL_02C0;
						case 9:
							if (A_0.ᜅ())
							{
								num3 = 16;
								continue;
							}
							goto IL_0310;
						case 10:
							goto IL_0244;
						case 11:
							goto IL_0506;
						case 12:
						{
							int num6;
							if (num6 > this.ᜀ.Length)
							{
								num3 = 8;
								continue;
							}
							num3 = 32;
							continue;
						}
						case 13:
						{
							int num4;
							if (num4 > this.ᜀ.Length)
							{
								num3 = 10;
								continue;
							}
							num3 = 15;
							continue;
						}
						case 14:
							num3 = 6;
							continue;
						case 15:
							if (b != 0)
							{
								num3 = 22;
								continue;
							}
							goto IL_03CB;
						case 16:
							goto IL_03C6;
						case 17:
						{
							num7 = this.ᜌ(A_0.ᜄ());
							int num6 = A_0.ᜄ() + (int)num7 + 2;
							num3 = 12;
							continue;
						}
						case 18:
							if (A_0.ᜂ())
							{
								num3 = 27;
								continue;
							}
							num3 = 20;
							continue;
						case 19:
							num3 = 23;
							continue;
						case 20:
							if (A_0.ᜇ())
							{
								num3 = 25;
								continue;
							}
							num3 = 31;
							continue;
						case 21:
							goto IL_026C;
						case 22:
							goto IL_030E;
						case 23:
						{
							int num5;
							if (num5 != 8)
							{
								num3 = 14;
								continue;
							}
							num3 = 1;
							continue;
						}
						case 24:
							if (A_0.ᜆ())
							{
								num3 = 11;
								continue;
							}
							num3 = 9;
							continue;
						case 25:
							goto IL_045D;
						case 26:
							goto IL_0482;
						case 27:
							goto IL_00F5;
						case 28:
							if (A_0.ᜅ())
							{
								num3 = 26;
								continue;
							}
							goto IL_00FA;
						case 29:
							if (A_0.ᜅ())
							{
								num3 = 30;
								continue;
							}
							goto IL_0271;
						case 30:
							goto IL_01C2;
						case 31:
							if (A_0.ᜈ())
							{
								num3 = 33;
								continue;
							}
							num3 = 5;
							continue;
						case 32:
							if (num7 != 0)
							{
								if (true)
								{
								}
								num3 = 2;
								continue;
							}
							goto IL_04B2;
						case 33:
							num8 = this.ᜌ(A_0.ᜄ());
							num3 = 34;
							continue;
						case 34:
							if (num8 <= 0)
							{
								num3 = 0;
								continue;
							}
							goto IL_02DA;
						}
						goto IL_00CB;
					}
					IL_04E3:
					num3 = 24;
				}
			}
			IL_00F5:
			return this.ᜁ(A_0.ᜄ(), A_0.ᜁ());
			IL_00FA:
			return this.ᜌ(num2);
			IL_018D:
			return string.Empty;
			IL_01C2:
			return this.\u1712(num2);
			IL_0244:
			throw new sprῩ(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐Œご㑖㙘⥚㥜罞ՠɢᅤ٦卨䭪Ṭ\u1b6eͰ\u1a72᭴ၶ奸ቺ\u0e7c彾\uf580\uec82\uea84Ꞇ\ue588\ue48a\ue38c\ue88e뾐", num));
			IL_026C:
			return this.ᜍ(num2);
			IL_0271:
			return this.ᜋ(num2);
			IL_02C0:
			throw new sprῩ(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐Œご㑖㙘⥚㥜罞ՠɢᅤ٦卨䭪Ṭ\u1b6eͰ\u1a72᭴ၶ奸ቺ\u0e7c彾\uf580\uec82\uea84Ꞇ\ue588\ue48a\ue38c\ue88e뾐", num));
			IL_02DA:
			return this.ᜅ(A_0.ᜄ() + 2, (int)num8);
			IL_030E:
			return BiffRecordRaw.LatinEncoding.GetString(this.ᜃ(A_0.ᜄ() + 1, (int)b), 0, (int)b);
			IL_0310:
			return this.\u1714(num2);
			IL_0366:
			return this.ᜎ(num2);
			IL_03C6:
			return this.ᜑ(num2);
			IL_03CB:
			return "";
			IL_0420:
			return BiffRecordRaw.LatinEncoding.GetString(this.ᜃ(A_0.ᜄ() + 2, (int)num7), 0, (int)num7);
			IL_042E:
			goto IL_050B;
			IL_045D:
			byte b2 = this.ᜀ[A_0.ᜄ()];
			return this.ᜅ(A_0.ᜄ() + 1, (int)b2);
			IL_0482:
			return this.ᜐ(num2);
			IL_04B2:
			return "";
			IL_0506:
			return this.\u1713(num2);
			IL_050B:
			throw new ApplicationException(string.Concat(new object[]
			{
				RecordTableEnumerator.b("ن㱈㽊≌ᵎ㑐㉒ㅔ㉖⭘筚灜罞㑠\u0d62\u0e64०٨ᱪ\u036c佮ɰ\u1a72\u0f74ቶ奸ᑺ᭼彾\ue880\uf782\ue084\uea86ꦈ\ued8a\ue48c\uea8e\ufd90\uf792뮔랖쮘ﺚﺜ\uf09e펠잢认", num),
				base.TypeCode,
				RecordTableEnumerator.b("楆楈ࡊ≌⭎㑐獒", num),
				base.RecordCode
			}));
		}
		}
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x00158D24 File Offset: 0x00157D24
	protected int ᜮ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008A:
			num = 2;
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
			default:
				goto IL_004B;
			}
			break;
		}
		int num2;
		int count;
		IList<spr\u2429> keys;
		IList<FieldInfo> values;
		int num4;
		for (;;)
		{
			IL_0034:
			switch (num)
			{
			case 0:
				goto IL_00FB;
			case 1:
				goto IL_0088;
			case 2:
			{
				if (num2 >= count)
				{
					num = 3;
					continue;
				}
				spr\u2429 spr_u = keys[num2];
				FieldInfo fieldInfo = values[num2];
				object value = fieldInfo.GetValue(this);
				int num3 = this.ᜀ(spr_u, value);
				num4 = Math.Max(num4, spr_u.ᜄ() + num3);
				num2++;
				num = 0;
				continue;
			}
			case 3:
				goto IL_00A2;
			}
			goto IL_004B;
		}
		IL_0088:
		goto IL_008A;
		IL_00A2:
		bool autoGrowData;
		this.AutoGrowData = autoGrowData;
		return num4;
		IL_00FB:
		goto IL_008A;
		IL_004B:
		SortedList<spr\u2429, FieldInfo> sortedList = this.ᜬ();
		autoGrowData = this.AutoGrowData;
		this.AutoGrowData = true;
		num4 = 0;
		keys = sortedList.Keys;
		values = sortedList.Values;
		num2 = 0;
		count = sortedList.Count;
		num = 1;
		goto IL_0034;
	}

	// Token: 0x06002517 RID: 9495 RVA: 0x00158E38 File Offset: 0x00157E38
	protected int ᜀ(spr\u2429 A_0, object A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = A_0.ᜄ();
				int num3 = 36;
				for (;;)
				{
					IL_0013:
					int num4;
					int num6;
					switch (num3)
					{
					case 0:
						goto IL_0279;
					case 1:
						this.ᜀ(num2, (short)A_1);
						num3 = 35;
						continue;
					case 2:
						goto IL_0279;
					case 3:
						return num;
					case 4:
						if (A_0.ᜅ())
						{
							num3 = 1;
							continue;
						}
						this.ᜀ(num2, (ushort)A_1);
						num3 = 39;
						continue;
					case 5:
						goto IL_0279;
					case 6:
						if (num4 > 0)
						{
							num3 = 12;
							continue;
						}
						return num;
					case 7:
						goto IL_0589;
					case 8:
					{
						string text;
						if (text == null)
						{
							num3 = 28;
							continue;
						}
						num3 = 41;
						continue;
					}
					case 9:
						while (A_0.ᜆ())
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
								num3 = 44;
								goto IL_0013;
							}
						}
						num3 = 18;
						continue;
					case 10:
						return num;
					case 11:
						goto IL_0279;
					case 12:
					{
						string text;
						byte[] bytes = Encoding.Unicode.GetBytes(text);
						this.ᜀ(num2 + 2, 1);
						this.ᜀ(num2 + 3, bytes, 0, bytes.Length);
						num = 3 + bytes.Length;
						num3 = 30;
						continue;
					}
					case 13:
						return num;
					case 14:
						return num;
					case 15:
					{
						int num5;
						if (num5 != 8)
						{
							num3 = 25;
							continue;
						}
						num3 = 9;
						continue;
					}
					case 16:
					{
						byte[] bytes2 = BiffRecordRaw.LatinEncoding.GetBytes((string)A_1);
						this.ᜀ(num2, (byte)bytes2.Length);
						this.ᜀ(num2 + 1, bytes2, 0, bytes2.Length);
						num = 1 + bytes2.Length;
						num3 = 7;
						continue;
					}
					case 17:
						this.ᜀ(num2, (bool)A_1, A_0.ᜁ());
						num3 = 10;
						continue;
					case 18:
						if (A_0.ᜅ())
						{
							num3 = 42;
							continue;
						}
						this.ᜀ(num2, (ulong)A_1);
						num3 = 0;
						continue;
					case 19:
						if (A_0.ᜅ())
						{
							num3 = 40;
							continue;
						}
						this.ᜀ(num2, (uint)A_1);
						num3 = 29;
						continue;
					case 20:
					{
						int num5;
						switch (num5)
						{
						case 1:
							this.ᜀ(num2, (byte)A_1);
							num3 = 23;
							continue;
						case 2:
							num3 = 4;
							continue;
						case 3:
							goto IL_0279;
						case 4:
							num3 = 21;
							continue;
						default:
							num3 = 37;
							continue;
						}
						break;
					}
					case 21:
						if (A_0.ᜆ())
						{
							num3 = 27;
							continue;
						}
						num3 = 19;
						continue;
					case 22:
					{
						string text2 = (string)A_1;
						byte[] bytes3 = Encoding.Unicode.GetBytes(text2);
						this.ᜀ(num2, (byte)text2.Length);
						this.ᜀ(num2 + 1, 1);
						this.ᜀ(num2 + 2, bytes3, 0, bytes3.Length);
						num = 2 + bytes3.Length;
						num3 = 13;
						continue;
					}
					case 23:
						goto IL_0279;
					case 24:
						goto IL_0279;
					case 25:
						num3 = 24;
						continue;
					case 26:
					{
						string text = (string)A_1;
						num3 = 8;
						continue;
					}
					case 27:
						this.ᜀ(num2, (float)A_1);
						num3 = 2;
						continue;
					case 28:
						num3 = 45;
						continue;
					case 29:
						goto IL_0279;
					case 30:
						return num;
					case 31:
					{
						if (true)
						{
						}
						byte[] bytes4 = BiffRecordRaw.LatinEncoding.GetBytes((string)A_1);
						this.ᜀ(num2, (ushort)bytes4.Length);
						this.ᜀ(num2 + 2, bytes4, 0, bytes4.Length);
						num = 2 + bytes4.Length;
						num3 = 3;
						continue;
					}
					case 32:
						if (A_0.ᜇ())
						{
							num3 = 22;
							continue;
						}
						num3 = 33;
						continue;
					case 33:
						if (A_0.ᜈ())
						{
							num3 = 26;
							continue;
						}
						num3 = 43;
						continue;
					case 34:
						if (A_0.ᜃ())
						{
							num3 = 31;
							continue;
						}
						num3 = 32;
						continue;
					case 35:
						goto IL_0279;
					case 36:
						if (A_0.ᜀ())
						{
							num3 = 16;
							continue;
						}
						goto IL_0589;
					case 37:
						num3 = 15;
						continue;
					case 38:
						goto IL_0279;
					case 39:
						goto IL_0279;
					case 40:
						this.ᜆ(num2, (int)A_1);
						num3 = 11;
						continue;
					case 41:
					{
						string text;
						num6 = text.Length;
						goto IL_0375;
					}
					case 42:
						this.ᜀ(num2, (long)A_1);
						num3 = 5;
						continue;
					case 43:
					{
						if (A_0.ᜂ())
						{
							num3 = 17;
							continue;
						}
						int num5 = A_0.ᜁ();
						num3 = 20;
						continue;
					}
					case 44:
						this.ᜀ(num2, (double)A_1);
						num3 = 38;
						continue;
					case 45:
						num6 = 0;
						goto IL_0375;
					}
					break;
					IL_0279:
					num = A_0.ᜁ();
					num3 = 14;
					continue;
					IL_0375:
					num4 = num6;
					this.ᜀ(num2, (ushort)num4);
					num = 2;
					num3 = 6;
					continue;
					IL_0589:
					num3 = 34;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x00159434 File Offset: 0x00158434
	public virtual void \u1732()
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
		this.ᜀ = new byte[0];
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x0015947C File Offset: 0x0015847C
	public virtual bool ᜁ(BiffRecordRaw A_0)
	{
		for (;;)
		{
			for (;;)
			{
				spr\u251F spr_u251F = A_0 as spr\u251F;
				int num = 5;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_00B3;
					case 1:
					{
						int num2;
						if (this.ᜀ[num2] != spr_u251F.ᜀ[num2])
						{
							num = 7;
							continue;
						}
						num2++;
						num = 4;
						continue;
					}
					case 2:
					{
						int num2;
						if (num2 >= this.m_iLength)
						{
							num = 6;
							continue;
						}
						num = 1;
						continue;
					}
					case 3:
						if (this.m_iLength == spr_u251F.m_iLength)
						{
							num = 9;
							continue;
						}
						return true;
					case 4:
						goto IL_00B3;
					case 5:
						if (spr_u251F != null)
						{
							num = 8;
							continue;
						}
						return false;
					case 6:
						goto IL_00D2;
					case 7:
						goto IL_00FF;
					case 8:
						this.ᜀ(ExcelVersion.Version2007);
						spr_u251F.ᜀ(ExcelVersion.Version2007);
						num = 3;
						continue;
					case 9:
					{
						int num2 = 0;
						num = 0;
						continue;
					}
					}
					break;
					IL_00B3:
					num = 2;
				}
			}
			IL_00FF:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0115;
			}
		}
		return true;
		IL_00D2:
		return true;
		IL_0115:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x001595AC File Offset: 0x001585AC
	public virtual void ᜂ(BiffRecordRaw A_0)
	{
		int num = 8;
		if (base.RecordCode != A_0.RecordCode)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005B;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("氽┿⅁⭃㑅ⱇ㥉汋㵍㡏㵑⅓㩕㱗穙㑛㽝ᙟݡ䑣ᕥ१ݩ५乭ѯୱѳ፵塷ᱹ፻౽ꁿ\ue181\ueb83\uf685\uf187ꒉ", num));
		}
		IL_005B:
		spr\u251F spr_u251F = A_0 as spr\u251F;
		this.ᜀ(ExcelVersion.Version2007);
		spr_u251F.ᜀ = new byte[base.Length];
		Array.Copy(this.ᜀ, 0, spr_u251F.ᜀ, 0, base.Length);
		spr_u251F.m_iLength = this.m_iLength;
		spr_u251F.ᜂ();
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x00159660 File Offset: 0x00158660
	protected internal void ᜂ(byte[] A_0)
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
		this.ᜀ(A_0, true);
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x001596A4 File Offset: 0x001586A4
	protected void ᜀ(byte[] A_0, bool A_1)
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
		this.ᜀ = A_0;
		base.NeedInfill = A_1;
	}

	// Token: 0x0600251D RID: 9501
	public abstract void ᜂ();

	// Token: 0x0600251E RID: 9502 RVA: 0x001596F0 File Offset: 0x001586F0
	public virtual int ᜁ(ExcelVersion A_0)
	{
		int minimumRecordSize;
		for (;;)
		{
			minimumRecordSize = this.MinimumRecordSize;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (base.NeedInfill)
					{
						num = 1;
						continue;
					}
					goto IL_0096;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
					default:
						if (false)
						{
						}
						this.ᜀ(A_0);
						base.NeedInfill = false;
						num = 3;
						continue;
					}
					break;
				case 2:
					if (minimumRecordSize == this.MaximumRecordSize)
					{
						num = 4;
						continue;
					}
					if (true)
					{
					}
					num = 0;
					continue;
				case 3:
					goto IL_0054;
				case 4:
					return minimumRecordSize;
				}
				break;
			}
		}
		return minimumRecordSize;
		IL_0054:
		IL_0096:
		return this.m_iLength;
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x001597A4 File Offset: 0x001587A4
	public virtual void ᜱ()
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
		this.ᜟ();
		this.ᜀ = null;
		GC.SuppressFinalize(this);
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x001597F4 File Offset: 0x001587F4
	protected virtual void ᜟ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x04001296 RID: 4758
	protected internal new byte[] ᜀ;

	// Token: 0x04001297 RID: 4759
	private bool ᜁ;
}
