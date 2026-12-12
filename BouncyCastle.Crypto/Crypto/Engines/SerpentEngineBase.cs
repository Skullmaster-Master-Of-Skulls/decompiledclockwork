using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200032C RID: 812
	public abstract class SerpentEngineBase : IBlockCipher
	{
		// Token: 0x0600157E RID: 5502 RVA: 0x000748F4 File Offset: 0x000738F4
		public virtual void Init(bool encrypting, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to " + this.AlgorithmName + " init - " + Platform.GetTypeName(parameters));
			}
			this.encrypting = encrypting;
			this.wKey = this.MakeWorkingKey(((KeyParameter)parameters).GetKey());
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x00074948 File Offset: 0x00073948
		public virtual string AlgorithmName
		{
			get
			{
				return "Serpent";
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x0007495C File Offset: 0x0007395C
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0007496C File Offset: 0x0007396C
		public virtual int GetBlockSize()
		{
			return SerpentEngineBase.BlockSize;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x00074980 File Offset: 0x00073980
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (this.wKey == null)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			Check.DataLength(input, inOff, SerpentEngineBase.BlockSize, "input buffer too short");
			Check.OutputLength(output, outOff, SerpentEngineBase.BlockSize, "output buffer too short");
			if (this.encrypting)
			{
				this.EncryptBlock(input, inOff, output, outOff);
			}
			else
			{
				this.DecryptBlock(input, inOff, output, outOff);
			}
			return SerpentEngineBase.BlockSize;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000749F4 File Offset: 0x000739F4
		public virtual void Reset()
		{
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00074A04 File Offset: 0x00073A04
		protected static int RotateLeft(int x, int bits)
		{
			return (x << bits) | (int)((uint)x >> 32 - bits);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00074A24 File Offset: 0x00073A24
		private static int RotateRight(int x, int bits)
		{
			return (int)(((uint)x >> bits) | (uint)((uint)x << 32 - bits));
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00074A44 File Offset: 0x00073A44
		protected void Sb0(int a, int b, int c, int d)
		{
			int num = a ^ d;
			int num2 = c ^ num;
			int num3 = b ^ num2;
			this.X3 = (a & d) ^ num3;
			int num4 = a ^ (b & num);
			this.X2 = num3 ^ (c | num4);
			int num5 = this.X3 & (num2 ^ num4);
			this.X1 = ~num2 ^ num5;
			this.X0 = num5 ^ ~num4;
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x00074AA0 File Offset: 0x00073AA0
		protected void Ib0(int a, int b, int c, int d)
		{
			int num = ~a;
			int num2 = a ^ b;
			int num3 = d ^ (num | num2);
			int num4 = c ^ num3;
			this.X2 = num2 ^ num4;
			int num5 = num ^ (d & num2);
			this.X1 = num3 ^ (this.X2 & num5);
			this.X3 = (a & num3) ^ (num4 | this.X1);
			this.X0 = this.X3 ^ (num4 ^ num5);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00074B04 File Offset: 0x00073B04
		protected void Sb1(int a, int b, int c, int d)
		{
			int num = b ^ ~a;
			int num2 = c ^ (a | num);
			this.X2 = d ^ num2;
			int num3 = b ^ (d | num);
			int num4 = num ^ this.X2;
			this.X3 = num4 ^ (num2 & num3);
			int num5 = num2 ^ num3;
			this.X1 = this.X3 ^ num5;
			this.X0 = num2 ^ (num4 & num5);
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00074B64 File Offset: 0x00073B64
		protected void Ib1(int a, int b, int c, int d)
		{
			int num = b ^ d;
			int num2 = a ^ (b & num);
			int num3 = num ^ num2;
			this.X3 = c ^ num3;
			int num4 = b ^ (num & num2);
			int num5 = this.X3 | num4;
			this.X1 = num2 ^ num5;
			int num6 = ~this.X1;
			int num7 = this.X3 ^ num4;
			this.X0 = num6 ^ num7;
			this.X2 = num3 ^ (num6 | num7);
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00074BD0 File Offset: 0x00073BD0
		protected void Sb2(int a, int b, int c, int d)
		{
			int num = ~a;
			int num2 = b ^ d;
			int num3 = c & num;
			this.X0 = num2 ^ num3;
			int num4 = c ^ num;
			int num5 = c ^ this.X0;
			int num6 = b & num5;
			this.X3 = num4 ^ num6;
			this.X2 = a ^ ((d | num6) & (this.X0 | num4));
			this.X1 = num2 ^ this.X3 ^ (this.X2 ^ (d | num));
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00074C40 File Offset: 0x00073C40
		protected void Ib2(int a, int b, int c, int d)
		{
			int num = b ^ d;
			int num2 = ~num;
			int num3 = a ^ c;
			int num4 = c ^ num;
			int num5 = b & num4;
			this.X0 = num3 ^ num5;
			int num6 = a | num2;
			int num7 = d ^ num6;
			int num8 = num3 | num7;
			this.X3 = num ^ num8;
			int num9 = ~num4;
			int num10 = this.X0 | this.X3;
			this.X1 = num9 ^ num10;
			this.X2 = (d & num9) ^ (num3 ^ num10);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00074CB8 File Offset: 0x00073CB8
		protected void Sb3(int a, int b, int c, int d)
		{
			int num = a ^ b;
			int num2 = a & c;
			int num3 = a | d;
			int num4 = c ^ d;
			int num5 = num & num3;
			int num6 = num2 | num5;
			this.X2 = num4 ^ num6;
			int num7 = b ^ num3;
			int num8 = num6 ^ num7;
			int num9 = num4 & num8;
			this.X0 = num ^ num9;
			int num10 = this.X2 & this.X0;
			this.X1 = num8 ^ num10;
			this.X3 = (b | d) ^ (num4 ^ num10);
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00074D34 File Offset: 0x00073D34
		protected void Ib3(int a, int b, int c, int d)
		{
			int num = a | b;
			int num2 = b ^ c;
			int num3 = b & num2;
			int num4 = a ^ num3;
			int num5 = c ^ num4;
			int num6 = d | num4;
			this.X0 = num2 ^ num6;
			int num7 = num2 | num6;
			int num8 = d ^ num7;
			this.X2 = num5 ^ num8;
			int num9 = num ^ num8;
			int num10 = this.X0 & num9;
			this.X3 = num4 ^ num10;
			this.X1 = this.X3 ^ (this.X0 ^ num9);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00074DB0 File Offset: 0x00073DB0
		protected void Sb4(int a, int b, int c, int d)
		{
			int num = a ^ d;
			int num2 = d & num;
			int num3 = c ^ num2;
			int num4 = b | num3;
			this.X3 = num ^ num4;
			int num5 = ~b;
			int num6 = num | num5;
			this.X0 = num3 ^ num6;
			int num7 = a & this.X0;
			int num8 = num ^ num5;
			int num9 = num4 & num8;
			this.X2 = num7 ^ num9;
			this.X1 = a ^ num3 ^ (num8 & this.X2);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00074E20 File Offset: 0x00073E20
		protected void Ib4(int a, int b, int c, int d)
		{
			int num = c | d;
			int num2 = a & num;
			int num3 = b ^ num2;
			int num4 = a & num3;
			int num5 = c ^ num4;
			this.X1 = d ^ num5;
			int num6 = ~a;
			int num7 = num5 & this.X1;
			this.X3 = num3 ^ num7;
			int num8 = this.X1 | num6;
			int num9 = d ^ num8;
			this.X0 = this.X3 ^ num9;
			this.X2 = (num3 & num9) ^ (this.X1 ^ num6);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x00074E9C File Offset: 0x00073E9C
		protected void Sb5(int a, int b, int c, int d)
		{
			int num = ~a;
			int num2 = a ^ b;
			int num3 = a ^ d;
			int num4 = c ^ num;
			int num5 = num2 | num3;
			this.X0 = num4 ^ num5;
			int num6 = d & this.X0;
			int num7 = num2 ^ this.X0;
			this.X1 = num6 ^ num7;
			int num8 = num | this.X0;
			int num9 = num2 | num6;
			int num10 = num3 ^ num8;
			this.X2 = num9 ^ num10;
			this.X3 = b ^ num6 ^ (this.X1 & num10);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x00074F20 File Offset: 0x00073F20
		protected void Ib5(int a, int b, int c, int d)
		{
			int num = ~c;
			int num2 = b & num;
			int num3 = d ^ num2;
			int num4 = a & num3;
			int num5 = b ^ num;
			this.X3 = num4 ^ num5;
			int num6 = b | this.X3;
			int num7 = a & num6;
			this.X1 = num3 ^ num7;
			int num8 = a | d;
			int num9 = num ^ num6;
			this.X0 = num8 ^ num9;
			this.X2 = (b & num8) ^ (num4 | (a ^ c));
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00074F90 File Offset: 0x00073F90
		protected void Sb6(int a, int b, int c, int d)
		{
			int num = ~a;
			int num2 = a ^ d;
			int num3 = b ^ num2;
			int num4 = num | num2;
			int num5 = c ^ num4;
			this.X1 = b ^ num5;
			int num6 = num2 | this.X1;
			int num7 = d ^ num6;
			int num8 = num5 & num7;
			this.X2 = num3 ^ num8;
			int num9 = num5 ^ num7;
			this.X0 = this.X2 ^ num9;
			this.X3 = ~num5 ^ (num3 & num9);
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00075004 File Offset: 0x00074004
		protected void Ib6(int a, int b, int c, int d)
		{
			int num = ~a;
			int num2 = a ^ b;
			int num3 = c ^ num2;
			int num4 = c | num;
			int num5 = d ^ num4;
			this.X1 = num3 ^ num5;
			int num6 = num3 & num5;
			int num7 = num2 ^ num6;
			int num8 = b | num7;
			this.X3 = num5 ^ num8;
			int num9 = b | this.X3;
			this.X0 = num7 ^ num9;
			this.X2 = (d & num) ^ (num3 ^ num9);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00075074 File Offset: 0x00074074
		protected void Sb7(int a, int b, int c, int d)
		{
			int num = b ^ c;
			int num2 = c & num;
			int num3 = d ^ num2;
			int num4 = a ^ num3;
			int num5 = d | num;
			int num6 = num4 & num5;
			this.X1 = b ^ num6;
			int num7 = num3 | this.X1;
			int num8 = a & num4;
			this.X3 = num ^ num8;
			int num9 = num4 ^ num7;
			int num10 = this.X3 & num9;
			this.X2 = num3 ^ num10;
			this.X0 = ~num9 ^ (this.X3 & this.X2);
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x000750F4 File Offset: 0x000740F4
		protected void Ib7(int a, int b, int c, int d)
		{
			int num = c | (a & b);
			int num2 = d & (a | b);
			this.X3 = num ^ num2;
			int num3 = ~d;
			int num4 = b ^ num2;
			int num5 = num4 | (this.X3 ^ num3);
			this.X1 = a ^ num5;
			this.X0 = c ^ num4 ^ (d | this.X1);
			this.X2 = num ^ this.X1 ^ (this.X0 ^ (a & this.X3));
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00075168 File Offset: 0x00074168
		protected void LT()
		{
			int num = SerpentEngineBase.RotateLeft(this.X0, 13);
			int num2 = SerpentEngineBase.RotateLeft(this.X2, 3);
			int num3 = this.X1 ^ num ^ num2;
			int num4 = this.X3 ^ num2 ^ (num << 3);
			this.X1 = SerpentEngineBase.RotateLeft(num3, 1);
			this.X3 = SerpentEngineBase.RotateLeft(num4, 7);
			this.X0 = SerpentEngineBase.RotateLeft(num ^ this.X1 ^ this.X3, 5);
			this.X2 = SerpentEngineBase.RotateLeft(num2 ^ this.X3 ^ (this.X1 << 7), 22);
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x000751FC File Offset: 0x000741FC
		protected void InverseLT()
		{
			int num = SerpentEngineBase.RotateRight(this.X2, 22) ^ this.X3 ^ (this.X1 << 7);
			int num2 = SerpentEngineBase.RotateRight(this.X0, 5) ^ this.X1 ^ this.X3;
			int num3 = SerpentEngineBase.RotateRight(this.X3, 7);
			int num4 = SerpentEngineBase.RotateRight(this.X1, 1);
			this.X3 = num3 ^ num ^ (num2 << 3);
			this.X1 = num4 ^ num2 ^ num;
			this.X2 = SerpentEngineBase.RotateRight(num, 3);
			this.X0 = SerpentEngineBase.RotateRight(num2, 13);
		}

		// Token: 0x06001598 RID: 5528
		protected abstract int[] MakeWorkingKey(byte[] key);

		// Token: 0x06001599 RID: 5529
		protected abstract void EncryptBlock(byte[] input, int inOff, byte[] output, int outOff);

		// Token: 0x0600159A RID: 5530
		protected abstract void DecryptBlock(byte[] input, int inOff, byte[] output, int outOff);

		// Token: 0x04000D3D RID: 3389
		internal const int ROUNDS = 32;

		// Token: 0x04000D3E RID: 3390
		internal const int PHI = -1640531527;

		// Token: 0x04000D3F RID: 3391
		protected static readonly int BlockSize = 16;

		// Token: 0x04000D40 RID: 3392
		protected bool encrypting;

		// Token: 0x04000D41 RID: 3393
		protected int[] wKey;

		// Token: 0x04000D42 RID: 3394
		protected int X0;

		// Token: 0x04000D43 RID: 3395
		protected int X1;

		// Token: 0x04000D44 RID: 3396
		protected int X2;

		// Token: 0x04000D45 RID: 3397
		protected int X3;
	}
}
