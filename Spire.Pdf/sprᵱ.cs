using System;
using System.Collections;
using System.Drawing.Imaging;

// Token: 0x02000BBA RID: 3002
internal class sprᵱ
{
	// Token: 0x06005E21 RID: 24097 RVA: 0x004AF820 File Offset: 0x004AE820
	static sprᵱ()
	{
		for (;;)
		{
			IL_0018:
			sprᵱ.ᜀ = new Hashtable();
			ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
			int num = 0;
			for (;;)
			{
				IL_002A:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_003C;
					case 1:
						goto IL_003C;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002A;
						default:
						{
							if (false)
							{
							}
							if (num >= imageEncoders.Length)
							{
								num2 = 3;
								continue;
							}
							ImageCodecInfo imageCodecInfo = imageEncoders[num];
							sprᵱ.ᜀ[imageCodecInfo.FormatID] = imageCodecInfo;
							num++;
							num2 = 1;
							continue;
						}
						}
						break;
					case 3:
						return;
					}
					goto IL_0018;
					IL_003C:
					num2 = 2;
				}
			}
		}
	}

	// Token: 0x06005E22 RID: 24098 RVA: 0x004AF8D4 File Offset: 0x004AE8D4
	public static ImageCodecInfo ᜀ(ImageFormat A_0)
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
		return (ImageCodecInfo)sprᵱ.ᜀ[A_0.Guid];
	}

	// Token: 0x0400406D RID: 16493
	private static readonly Hashtable ᜀ;
}
