using System;
using System.Collections;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF8 RID: 3320
	public class FacilityManager
	{
		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060064B1 RID: 25777 RVA: 0x00503B58 File Offset: 0x00502B58
		public static ProgressWatch ProgressWatch
		{
			get
			{
				ProgressWatch progressWatch = (ProgressWatch)FacilityManager.ᜂ[spr\u238D.ᜇ.ᜀ()];
				if (progressWatch != null)
				{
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
						break;
					}
					return progressWatch;
				}
				return FacilityManager.ᜃ;
			}
		}

		// Token: 0x060064B2 RID: 25778 RVA: 0x00503BB4 File Offset: 0x00502BB4
		internal static void ᜀ(spr\u238D.ᜇ A_0, ProgressWatch A_1)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						goto IL_0055;
					}
					break;
				case 2:
					goto IL_003D;
				case 3:
					if (A_0 == null)
					{
						num = 1;
						continue;
					}
					goto IL_007D;
				}
				if (A_1 == null)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				IL_0062:
				num = 3;
			}
			IL_003D:
			throw new NullReferenceException();
			IL_0055:
			if (false)
			{
			}
			FacilityManager.ᜃ = A_1;
			return;
			IL_007D:
			FacilityManager.ᜂ[A_0] = A_1;
		}

		// Token: 0x060064B3 RID: 25779 RVA: 0x00503C4C File Offset: 0x00502C4C
		internal static void ᜀ(spr\u238D.ᜇ A_0, MsgLogger A_1)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0035;
				case 2:
					if (A_0 == null)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					goto IL_007D;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005A;
					default:
						goto IL_004D;
					}
					break;
				}
				if (A_1 == null)
				{
					num = 1;
					continue;
				}
				IL_005A:
				num = 2;
			}
			IL_0035:
			throw new NullReferenceException();
			IL_004D:
			if (false)
			{
			}
			FacilityManager.ᜁ = A_1;
			return;
			IL_007D:
			FacilityManager.ᜀ[A_0] = A_1;
		}

		// Token: 0x060064B4 RID: 25780 RVA: 0x00503CE4 File Offset: 0x00502CE4
		public static MsgLogger getMsgLogger()
		{
			MsgLogger msgLogger = (MsgLogger)FacilityManager.ᜀ[spr\u238D.ᜇ.ᜀ()];
			if (msgLogger != null)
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
					break;
				}
				if (true)
				{
				}
				return msgLogger;
			}
			return FacilityManager.ᜁ;
		}

		// Token: 0x060064B5 RID: 25781 RVA: 0x00503D40 File Offset: 0x00502D40
		internal static MsgLogger ᜀ(spr\u238D.ᜇ A_0)
		{
			MsgLogger msgLogger = (MsgLogger)FacilityManager.ᜀ[A_0];
			if (msgLogger != null)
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
					break;
				}
				return msgLogger;
			}
			return FacilityManager.ᜁ;
		}

		// Token: 0x060064B7 RID: 25783 RVA: 0x00503DAC File Offset: 0x00502DAC
		// Note: this type is marked as 'beforefieldinit'.
		static FacilityManager()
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
			FacilityManager.ᜀ = Hashtable.Synchronized(new Hashtable());
			FacilityManager.ᜁ = new StreamMsgLogger(Console.OpenStandardOutput(), Console.OpenStandardError(), 78);
			FacilityManager.ᜂ = Hashtable.Synchronized(new Hashtable());
			FacilityManager.ᜃ = null;
		}

		// Token: 0x04004AD5 RID: 19157
		private static readonly Hashtable ᜀ;

		// Token: 0x04004AD6 RID: 19158
		private int[] \u2609\u008E\u0086\u0082;

		// Token: 0x04004AD7 RID: 19159
		private static MsgLogger ᜁ;

		// Token: 0x04004AD8 RID: 19160
		private byte[] \u2593\u0091\u009C\u0098;

		// Token: 0x04004AD9 RID: 19161
		private static readonly Hashtable ᜂ;

		// Token: 0x04004ADA RID: 19162
		private int[] \u2460\u0087\u0097ª;

		// Token: 0x04004ADB RID: 19163
		private static ProgressWatch ᜃ;
	}
}
