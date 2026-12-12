using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000209 RID: 521
	public class Features : SignatureSubpacket
	{
		// Token: 0x06000D02 RID: 3330 RVA: 0x000330DC File Offset: 0x000320DC
		private static byte[] FeatureToByteArray(byte feature)
		{
			return new byte[] { feature };
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x000330F8 File Offset: 0x000320F8
		public Features(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.Features, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00033110 File Offset: 0x00032110
		public Features(bool critical, byte feature)
			: base(SignatureSubpacketTag.Features, critical, false, Features.FeatureToByteArray(feature))
		{
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00033130 File Offset: 0x00032130
		public bool SupportsModificationDetection
		{
			get
			{
				return this.SupportsFeature(Features.FEATURE_MODIFICATION_DETECTION);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00033148 File Offset: 0x00032148
		public bool SupportsFeature(byte feature)
		{
			return Array.IndexOf(this.data, feature) >= 0;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0003316C File Offset: 0x0003216C
		private void SetSupportsFeature(byte feature, bool support)
		{
			if (feature == 0)
			{
				throw new ArgumentException("cannot be 0", "feature");
			}
			int num = Array.IndexOf(this.data, feature);
			if (num >= 0 == support)
			{
				return;
			}
			if (support)
			{
				this.data = Arrays.Append(this.data, feature);
				return;
			}
			byte[] array = new byte[this.data.Length - 1];
			Array.Copy(this.data, 0, array, 0, num);
			Array.Copy(this.data, num + 1, array, num, array.Length - num);
			this.data = array;
		}

		// Token: 0x040007ED RID: 2029
		public static readonly byte FEATURE_MODIFICATION_DETECTION = 1;
	}
}
