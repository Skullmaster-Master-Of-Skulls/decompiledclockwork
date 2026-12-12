using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Tsp;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000608 RID: 1544
	public class GenTimeAccuracy
	{
		// Token: 0x060030A0 RID: 12448 RVA: 0x00109084 File Offset: 0x00108084
		public GenTimeAccuracy(Accuracy accuracy)
		{
			this.accuracy = accuracy;
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x001090A0 File Offset: 0x001080A0
		public int Seconds
		{
			get
			{
				return this.GetTimeComponent(this.accuracy.Seconds);
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x001090C0 File Offset: 0x001080C0
		public int Millis
		{
			get
			{
				return this.GetTimeComponent(this.accuracy.Millis);
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x001090E0 File Offset: 0x001080E0
		public int Micros
		{
			get
			{
				return this.GetTimeComponent(this.accuracy.Micros);
			}
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x00109100 File Offset: 0x00108100
		private int GetTimeComponent(DerInteger time)
		{
			if (time != null)
			{
				return time.Value.IntValue;
			}
			return 0;
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x00109120 File Offset: 0x00108120
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Seconds,
				".",
				this.Millis.ToString("000"),
				this.Micros.ToString("000")
			});
		}

		// Token: 0x040017F7 RID: 6135
		private Accuracy accuracy;
	}
}
