using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Doc;
using Spire.Doc.Documents;

// Token: 0x020001E3 RID: 483
internal class spr\u230C : spr\u2304
{
	// Token: 0x06001507 RID: 5383 RVA: 0x001567DC File Offset: 0x001557DC
	public SizeF[] ᜀ(spr\u1937[] A_0)
	{
		SizeF[] array;
		for (;;)
		{
			array = new SizeF[A_0.Length];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return array;
				case 1:
					goto IL_002B;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002B;
					default:
						if (false)
						{
						}
						if (num >= array.Length)
						{
							num2 = 0;
							continue;
						}
						array[num] = this.ᜀ(A_0[num]);
						num++;
						num2 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_0035;
				}
				break;
				IL_0035:
				num2 = 2;
				continue;
				IL_002B:
				if (true)
				{
				}
				goto IL_0035;
			}
		}
		return array;
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x00156884 File Offset: 0x00155884
	private SizeF ᜀ(spr\u1937 A_0)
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
		sprᾔ sprᾔ = this.ᜀ(A_0);
		sprṏ sprṏ = new sprṏ(new spr\u1F9B(A_0), sprᾔ, null);
		float num = sprᣛ.ᜀ(A_0);
		return sprᣛ.ᜀ(sprṏ, num).Size;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x001568EC File Offset: 0x001558EC
	private sprᾔ ᜀ(DocumentObject A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			sprᢋ sprᢋ;
			sprᾔ sprᾔ;
			for (;;)
			{
				sprᢋ sprᢋ2;
				switch (num)
				{
				case 0:
				{
					DocumentObject documentObject;
					if (documentObject != null)
					{
						num = 10;
						continue;
					}
					goto IL_0176;
				}
				case 1:
					goto IL_0067;
				case 2:
					goto IL_012F;
				case 3:
				{
					if (sprᢋ == null)
					{
						num = 2;
						continue;
					}
					if (true)
					{
					}
					DocumentObject documentObject = sprᢋ.ParentObject;
					sprᾔ = sprᾔ.ᜀ();
					num = 0;
					continue;
				}
				case 4:
					sprᢋ2 = null;
					goto IL_0113;
				case 5:
					if (A_0.DocumentObjectType != DocumentObjectType.ShapeGroup)
					{
						num = 12;
						continue;
					}
					num = 8;
					continue;
				case 6:
					goto IL_009E;
				case 8:
					sprᢋ2 = (sprᢋ)A_0;
					goto IL_0113;
				case 9:
				{
					DocumentObject documentObject;
					sprᾔ = this.ᜀ(documentObject);
					num = 6;
					continue;
				}
				case 10:
					num = 11;
					continue;
				case 11:
				{
					DocumentObject documentObject;
					if (documentObject.DocumentObjectType == DocumentObjectType.ShapeGroup)
					{
						num = 9;
						continue;
					}
					goto IL_0176;
				}
				case 12:
					num = 4;
					continue;
				}
				if (A_0.DocumentObjectType == DocumentObjectType.Shape)
				{
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				IL_0113:
				sprᢋ = sprᢋ2;
				num = 3;
			}
			IL_0067:
			return this.ᜀ(A_0.ParentObject);
			IL_009E:
			goto IL_0176;
			IL_012F:
			return sprᾔ.ᜀ();
			IL_0176:
			SizeF sizeF = sprᢋ.ᝡ();
			spr\u25FD spr_u25FD = spr\u1BA8.ᜀ(sprᢋ, sizeF, false);
			spr_u25FD.ᜀ(sprᾔ.ᜂ(), MatrixOrder.Append);
			spr\u25FD spr_u25FD2 = spr\u1BA8.ᜀ(sprᢋ, sizeF, true);
			spr_u25FD2.ᜀ(sprᾔ.ᜂ(), MatrixOrder.Append);
			SizeF sizeF2 = spr\u1BA8.ᜀ(sprᢋ, sprᾔ.ᜃ(), sprᾔ.ᜁ());
			float width = sizeF2.Width;
			float height = sizeF2.Height;
			float num2 = sizeF.Width / (float)sprᢋ.\u1776() * width;
			float num3 = sizeF.Height / (float)sprᢋ.ឍ() * height;
			float num4 = (float)(sprᢋ.ម() + (double)sprᾔ.ᜄ());
			return new sprᾔ(spr_u25FD, num2, num3, num4);
		}
		}
	}
}
