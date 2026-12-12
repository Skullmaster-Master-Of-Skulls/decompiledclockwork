using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000368 RID: 872
	public class SkeinMac : IMac
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x00085830 File Offset: 0x00084830
		public SkeinMac(int stateSizeBits, int digestSizeBits)
		{
			this.engine = new SkeinEngine(stateSizeBits, digestSizeBits);
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00085850 File Offset: 0x00084850
		public SkeinMac(SkeinMac mac)
		{
			this.engine = new SkeinEngine(mac.engine);
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x00085874 File Offset: 0x00084874
		public string AlgorithmName
		{
			get
			{
				return string.Concat(new object[]
				{
					"Skein-MAC-",
					this.engine.BlockSize * 8,
					"-",
					this.engine.OutputSize * 8
				});
			}
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x000858C8 File Offset: 0x000848C8
		public void Init(ICipherParameters parameters)
		{
			SkeinParameters skeinParameters;
			if (parameters is SkeinParameters)
			{
				skeinParameters = (SkeinParameters)parameters;
			}
			else
			{
				if (!(parameters is KeyParameter))
				{
					throw new ArgumentException("Invalid parameter passed to Skein MAC init - " + Platform.GetTypeName(parameters));
				}
				skeinParameters = new SkeinParameters.Builder().SetKey(((KeyParameter)parameters).GetKey()).Build();
			}
			if (skeinParameters.GetKey() == null)
			{
				throw new ArgumentException("Skein MAC requires a key parameter.");
			}
			this.engine.Init(skeinParameters);
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00085940 File Offset: 0x00084940
		public int GetMacSize()
		{
			return this.engine.OutputSize;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00085958 File Offset: 0x00084958
		public void Reset()
		{
			this.engine.Reset();
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00085970 File Offset: 0x00084970
		public void Update(byte inByte)
		{
			this.engine.Update(inByte);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0008598C File Offset: 0x0008498C
		public void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.engine.Update(input, inOff, len);
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000859A8 File Offset: 0x000849A8
		public int DoFinal(byte[] output, int outOff)
		{
			return this.engine.DoFinal(output, outOff);
		}

		// Token: 0x04000EC3 RID: 3779
		public const int SKEIN_256 = 256;

		// Token: 0x04000EC4 RID: 3780
		public const int SKEIN_512 = 512;

		// Token: 0x04000EC5 RID: 3781
		public const int SKEIN_1024 = 1024;

		// Token: 0x04000EC6 RID: 3782
		private readonly SkeinEngine engine;
	}
}
