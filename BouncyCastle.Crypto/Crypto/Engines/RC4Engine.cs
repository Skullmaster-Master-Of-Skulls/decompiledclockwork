using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000320 RID: 800
	public class RC4Engine : IStreamCipher
	{
		// Token: 0x060014F9 RID: 5369 RVA: 0x00070448 File Offset: 0x0006F448
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is KeyParameter)
			{
				this.workingKey = ((KeyParameter)parameters).GetKey();
				this.SetKey(this.workingKey);
				return;
			}
			throw new ArgumentException("invalid parameter passed to RC4 init - " + Platform.GetTypeName(parameters));
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00070490 File Offset: 0x0006F490
		public virtual string AlgorithmName
		{
			get
			{
				return "RC4";
			}
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000704A4 File Offset: 0x0006F4A4
		public virtual byte ReturnByte(byte input)
		{
			this.x = (this.x + 1) & 255;
			this.y = ((int)this.engineState[this.x] + this.y) & 255;
			byte b = this.engineState[this.x];
			this.engineState[this.x] = this.engineState[this.y];
			this.engineState[this.y] = b;
			return input ^ this.engineState[(int)((this.engineState[this.x] + this.engineState[this.y]) & byte.MaxValue)];
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x00070548 File Offset: 0x0006F548
		public virtual void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			Check.DataLength(input, inOff, length, "input buffer too short");
			Check.OutputLength(output, outOff, length, "output buffer too short");
			for (int i = 0; i < length; i++)
			{
				this.x = (this.x + 1) & 255;
				this.y = ((int)this.engineState[this.x] + this.y) & 255;
				byte b = this.engineState[this.x];
				this.engineState[this.x] = this.engineState[this.y];
				this.engineState[this.y] = b;
				output[i + outOff] = input[i + inOff] ^ this.engineState[(int)((this.engineState[this.x] + this.engineState[this.y]) & byte.MaxValue)];
			}
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x00070624 File Offset: 0x0006F624
		public virtual void Reset()
		{
			this.SetKey(this.workingKey);
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00070640 File Offset: 0x0006F640
		private void SetKey(byte[] keyBytes)
		{
			this.workingKey = keyBytes;
			this.x = 0;
			this.y = 0;
			if (this.engineState == null)
			{
				this.engineState = new byte[RC4Engine.STATE_LENGTH];
			}
			for (int i = 0; i < RC4Engine.STATE_LENGTH; i++)
			{
				this.engineState[i] = (byte)i;
			}
			int num = 0;
			int num2 = 0;
			for (int j = 0; j < RC4Engine.STATE_LENGTH; j++)
			{
				num2 = ((int)((keyBytes[num] & byte.MaxValue) + this.engineState[j]) + num2) & 255;
				byte b = this.engineState[j];
				this.engineState[j] = this.engineState[num2];
				this.engineState[num2] = b;
				num = (num + 1) % keyBytes.Length;
			}
		}

		// Token: 0x04000CF8 RID: 3320
		private static readonly int STATE_LENGTH = 256;

		// Token: 0x04000CF9 RID: 3321
		private byte[] engineState;

		// Token: 0x04000CFA RID: 3322
		private int x;

		// Token: 0x04000CFB RID: 3323
		private int y;

		// Token: 0x04000CFC RID: 3324
		private byte[] workingKey;
	}
}
