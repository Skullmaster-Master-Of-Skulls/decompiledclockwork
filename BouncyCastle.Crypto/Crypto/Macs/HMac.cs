using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000364 RID: 868
	public class HMac : IMac
	{
		// Token: 0x06001741 RID: 5953 RVA: 0x00084228 File Offset: 0x00083228
		public HMac(IDigest digest)
		{
			this.digest = digest;
			this.digestSize = digest.GetDigestSize();
			this.blockLength = digest.GetByteLength();
			this.inputPad = new byte[this.blockLength];
			this.outputBuf = new byte[this.blockLength + this.digestSize];
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00084284 File Offset: 0x00083284
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "/HMAC";
			}
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x000842A8 File Offset: 0x000832A8
		public virtual IDigest GetUnderlyingDigest()
		{
			return this.digest;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x000842BC File Offset: 0x000832BC
		public virtual void Init(ICipherParameters parameters)
		{
			this.digest.Reset();
			byte[] key = ((KeyParameter)parameters).GetKey();
			int num = key.Length;
			if (num > this.blockLength)
			{
				this.digest.BlockUpdate(key, 0, num);
				this.digest.DoFinal(this.inputPad, 0);
				num = this.digestSize;
			}
			else
			{
				Array.Copy(key, 0, this.inputPad, 0, num);
			}
			Array.Clear(this.inputPad, num, this.blockLength - num);
			Array.Copy(this.inputPad, 0, this.outputBuf, 0, this.blockLength);
			HMac.XorPad(this.inputPad, this.blockLength, 54);
			HMac.XorPad(this.outputBuf, this.blockLength, 92);
			if (this.digest is IMemoable)
			{
				this.opadState = ((IMemoable)this.digest).Copy();
				((IDigest)this.opadState).BlockUpdate(this.outputBuf, 0, this.blockLength);
			}
			this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
			if (this.digest is IMemoable)
			{
				this.ipadState = ((IMemoable)this.digest).Copy();
			}
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x000843F8 File Offset: 0x000833F8
		public virtual int GetMacSize()
		{
			return this.digestSize;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0008440C File Offset: 0x0008340C
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00084428 File Offset: 0x00083428
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.digest.BlockUpdate(input, inOff, len);
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00084444 File Offset: 0x00083444
		public virtual int DoFinal(byte[] output, int outOff)
		{
			this.digest.DoFinal(this.outputBuf, this.blockLength);
			if (this.opadState != null)
			{
				((IMemoable)this.digest).Reset(this.opadState);
				this.digest.BlockUpdate(this.outputBuf, this.blockLength, this.digest.GetDigestSize());
			}
			else
			{
				this.digest.BlockUpdate(this.outputBuf, 0, this.outputBuf.Length);
			}
			int num = this.digest.DoFinal(output, outOff);
			Array.Clear(this.outputBuf, this.blockLength, this.digestSize);
			if (this.ipadState != null)
			{
				((IMemoable)this.digest).Reset(this.ipadState);
			}
			else
			{
				this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
			}
			return num;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x00084528 File Offset: 0x00083528
		public virtual void Reset()
		{
			this.digest.Reset();
			this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0008455C File Offset: 0x0008355C
		private static void XorPad(byte[] pad, int len, byte n)
		{
			for (int i = 0; i < len; i++)
			{
				IntPtr intPtr;
				pad[(int)(intPtr = (IntPtr)i)] = pad[(int)intPtr] ^ n;
			}
		}

		// Token: 0x04000E90 RID: 3728
		private const byte IPAD = 54;

		// Token: 0x04000E91 RID: 3729
		private const byte OPAD = 92;

		// Token: 0x04000E92 RID: 3730
		private readonly IDigest digest;

		// Token: 0x04000E93 RID: 3731
		private readonly int digestSize;

		// Token: 0x04000E94 RID: 3732
		private readonly int blockLength;

		// Token: 0x04000E95 RID: 3733
		private IMemoable ipadState;

		// Token: 0x04000E96 RID: 3734
		private IMemoable opadState;

		// Token: 0x04000E97 RID: 3735
		private readonly byte[] inputPad;

		// Token: 0x04000E98 RID: 3736
		private readonly byte[] outputBuf;
	}
}
