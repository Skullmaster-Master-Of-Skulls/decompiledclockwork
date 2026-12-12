using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000339 RID: 825
	public class XSalsa20Engine : Salsa20Engine
	{
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x0007E0E4 File Offset: 0x0007D0E4
		public override string AlgorithmName
		{
			get
			{
				return "XSalsa20";
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0007E0F8 File Offset: 0x0007D0F8
		protected override int NonceSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x0007E108 File Offset: 0x0007D108
		protected override void SetKey(byte[] keyBytes, byte[] ivBytes)
		{
			if (keyBytes.Length != 32)
			{
				throw new ArgumentException(this.AlgorithmName + " requires a 256 bit key");
			}
			base.SetKey(keyBytes, ivBytes);
			this.engineState[8] = Pack.LE_To_UInt32(ivBytes, 8);
			this.engineState[9] = Pack.LE_To_UInt32(ivBytes, 12);
			uint[] array = new uint[this.engineState.Length];
			Salsa20Engine.SalsaCore(20, this.engineState, array);
			this.engineState[1] = array[0] - this.engineState[0];
			this.engineState[2] = array[5] - this.engineState[5];
			this.engineState[3] = array[10] - this.engineState[10];
			this.engineState[4] = array[15] - this.engineState[15];
			this.engineState[11] = array[6] - this.engineState[6];
			this.engineState[12] = array[7] - this.engineState[7];
			this.engineState[13] = array[8] - this.engineState[8];
			this.engineState[14] = array[9] - this.engineState[9];
			this.engineState[6] = Pack.LE_To_UInt32(ivBytes, 16);
			this.engineState[7] = Pack.LE_To_UInt32(ivBytes, 20);
			this.ResetCounter();
		}
	}
}
