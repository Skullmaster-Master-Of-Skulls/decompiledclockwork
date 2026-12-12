using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002D5 RID: 725
	public class SkeinEngine : IMemoable
	{
		// Token: 0x06001293 RID: 4755 RVA: 0x000529F8 File Offset: 0x000519F8
		static SkeinEngine()
		{
			SkeinEngine.InitialState(256, 128, new ulong[] { 16217771249220022880UL, 9817190399063458076UL, 1155188648486244218UL, 14769517481627992514UL });
			SkeinEngine.InitialState(256, 160, new ulong[] { 1450197650740764312UL, 3081844928540042640UL, 15310647011875280446UL, 3301952811952417661UL });
			SkeinEngine.InitialState(256, 224, new ulong[] { 14270089230798940683UL, 9758551101254474012UL, 11082101768697755780UL, 4056579644589979102UL });
			SkeinEngine.InitialState(256, 256, new ulong[] { 18202890402666165321UL, 3443677322885453875UL, 12915131351309911055UL, 7662005193972177513UL });
			SkeinEngine.InitialState(512, 128, new ulong[] { 12158729379475595090UL, 2204638249859346602UL, 3502419045458743507UL, 13617680570268287068UL, 983504137758028059UL, 1880512238245786339UL, 11730851291495443074UL, 7602827311880509485UL });
			SkeinEngine.InitialState(512, 160, new ulong[] { 2934123928682216849UL, 14047033351726823311UL, 1684584802963255058UL, 5744138295201861711UL, 2444857010922934358UL, 15638910433986703544UL, 13325156239043941114UL, 118355523173251694UL });
			SkeinEngine.InitialState(512, 224, new ulong[] { 14758403053642543652UL, 14674518637417806319UL, 10145881904771976036UL, 4146387520469897396UL, 1106145742801415120UL, 7455425944880474941UL, 11095680972475339753UL, 11397762726744039159UL });
			SkeinEngine.InitialState(512, 384, new ulong[] { 11814849197074935647UL, 12753905853581818532UL, 11346781217370868990UL, 15535391162178797018UL, 2000907093792408677UL, 9140007292425499655UL, 6093301768906360022UL, 2769176472213098488UL });
			SkeinEngine.InitialState(512, 512, new ulong[] { 5261240102383538638UL, 978932832955457283UL, 10363226125605772238UL, 11107378794354519217UL, 6752626034097301424UL, 16915020251879818228UL, 11029617608758768931UL, 12544957130904423475UL });
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00052B30 File Offset: 0x00051B30
		private static void InitialState(int blockSize, int outputSize, ulong[] state)
		{
			SkeinEngine.INITIAL_STATES.Add(SkeinEngine.VariantIdentifier(blockSize / 8, outputSize / 8), state);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00052B58 File Offset: 0x00051B58
		private static int VariantIdentifier(int blockSizeBytes, int outputSizeBytes)
		{
			return (outputSizeBytes << 16) | blockSizeBytes;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00052B6C File Offset: 0x00051B6C
		public SkeinEngine(int blockSizeBits, int outputSizeBits)
		{
			if (outputSizeBits % 8 != 0)
			{
				throw new ArgumentException("Output size must be a multiple of 8 bits. :" + outputSizeBits);
			}
			this.outputSizeBytes = outputSizeBits / 8;
			this.threefish = new ThreefishEngine(blockSizeBits);
			this.ubi = new SkeinEngine.UBI(this, this.threefish.GetBlockSize());
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00052BD4 File Offset: 0x00051BD4
		public SkeinEngine(SkeinEngine engine)
			: this(engine.BlockSize * 8, engine.OutputSize * 8)
		{
			this.CopyIn(engine);
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00052C00 File Offset: 0x00051C00
		private void CopyIn(SkeinEngine engine)
		{
			this.ubi.Reset(engine.ubi);
			this.chain = Arrays.Clone(engine.chain, this.chain);
			this.initialState = Arrays.Clone(engine.initialState, this.initialState);
			this.key = Arrays.Clone(engine.key, this.key);
			this.preMessageParameters = SkeinEngine.Clone(engine.preMessageParameters, this.preMessageParameters);
			this.postMessageParameters = SkeinEngine.Clone(engine.postMessageParameters, this.postMessageParameters);
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00052C94 File Offset: 0x00051C94
		private static SkeinEngine.Parameter[] Clone(SkeinEngine.Parameter[] data, SkeinEngine.Parameter[] existing)
		{
			if (data == null)
			{
				return null;
			}
			if (existing == null || existing.Length != data.Length)
			{
				existing = new SkeinEngine.Parameter[data.Length];
			}
			Array.Copy(data, 0, existing, 0, existing.Length);
			return existing;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00052CC8 File Offset: 0x00051CC8
		public IMemoable Copy()
		{
			return new SkeinEngine(this);
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00052CDC File Offset: 0x00051CDC
		public void Reset(IMemoable other)
		{
			SkeinEngine skeinEngine = (SkeinEngine)other;
			if (this.BlockSize != skeinEngine.BlockSize || this.outputSizeBytes != skeinEngine.outputSizeBytes)
			{
				throw new MemoableResetException("Incompatible parameters in provided SkeinEngine.");
			}
			this.CopyIn(skeinEngine);
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00052D20 File Offset: 0x00051D20
		public int OutputSize
		{
			get
			{
				return this.outputSizeBytes;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00052D34 File Offset: 0x00051D34
		public int BlockSize
		{
			get
			{
				return this.threefish.GetBlockSize();
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00052D4C File Offset: 0x00051D4C
		public void Init(SkeinParameters parameters)
		{
			this.chain = null;
			this.key = null;
			this.preMessageParameters = null;
			this.postMessageParameters = null;
			if (parameters != null)
			{
				byte[] array = parameters.GetKey();
				if (array.Length < 16)
				{
					throw new ArgumentException("Skein key must be at least 128 bits.");
				}
				this.InitParams(parameters.GetParameters());
			}
			this.CreateInitialState();
			this.UbiInit(48);
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00052DAC File Offset: 0x00051DAC
		private void InitParams(IDictionary parameters)
		{
			IEnumerator enumerator = parameters.Keys.GetEnumerator();
			IList list = Platform.CreateArrayList();
			IList list2 = Platform.CreateArrayList();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				int num = (int)obj;
				byte[] array = (byte[])parameters[num];
				if (num == 0)
				{
					this.key = array;
				}
				else if (num < 48)
				{
					list.Add(new SkeinEngine.Parameter(num, array));
				}
				else
				{
					list2.Add(new SkeinEngine.Parameter(num, array));
				}
			}
			this.preMessageParameters = new SkeinEngine.Parameter[list.Count];
			list.CopyTo(this.preMessageParameters, 0);
			Array.Sort(this.preMessageParameters);
			this.postMessageParameters = new SkeinEngine.Parameter[list2.Count];
			list2.CopyTo(this.postMessageParameters, 0);
			Array.Sort(this.postMessageParameters);
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x00052E80 File Offset: 0x00051E80
		private void CreateInitialState()
		{
			ulong[] array = (ulong[])SkeinEngine.INITIAL_STATES[SkeinEngine.VariantIdentifier(this.BlockSize, this.OutputSize)];
			if (this.key == null && array != null)
			{
				this.chain = Arrays.Clone(array);
			}
			else
			{
				this.chain = new ulong[this.BlockSize / 8];
				if (this.key != null)
				{
					this.UbiComplete(0, this.key);
				}
				this.UbiComplete(4, new SkeinEngine.Configuration((long)(this.outputSizeBytes * 8)).Bytes);
			}
			if (this.preMessageParameters != null)
			{
				for (int i = 0; i < this.preMessageParameters.Length; i++)
				{
					SkeinEngine.Parameter parameter = this.preMessageParameters[i];
					this.UbiComplete(parameter.Type, parameter.Value);
				}
			}
			this.initialState = Arrays.Clone(this.chain);
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00052F58 File Offset: 0x00051F58
		public void Reset()
		{
			Array.Copy(this.initialState, 0, this.chain, 0, this.chain.Length);
			this.UbiInit(48);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00052F88 File Offset: 0x00051F88
		private void UbiComplete(int type, byte[] value)
		{
			this.UbiInit(type);
			this.ubi.Update(value, 0, value.Length, this.chain);
			this.UbiFinal();
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00052FB8 File Offset: 0x00051FB8
		private void UbiInit(int type)
		{
			this.ubi.Reset(type);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00052FD4 File Offset: 0x00051FD4
		private void UbiFinal()
		{
			this.ubi.DoFinal(this.chain);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00052FF4 File Offset: 0x00051FF4
		private void CheckInitialised()
		{
			if (this.ubi == null)
			{
				throw new ArgumentException("Skein engine is not initialised.");
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00053014 File Offset: 0x00052014
		public void Update(byte inByte)
		{
			this.singleByte[0] = inByte;
			this.Update(this.singleByte, 0, 1);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00053038 File Offset: 0x00052038
		public void Update(byte[] inBytes, int inOff, int len)
		{
			this.CheckInitialised();
			this.ubi.Update(inBytes, inOff, len, this.chain);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00053060 File Offset: 0x00052060
		public int DoFinal(byte[] outBytes, int outOff)
		{
			this.CheckInitialised();
			if (outBytes.Length < outOff + this.outputSizeBytes)
			{
				throw new DataLengthException("Output buffer is too short to hold output");
			}
			this.UbiFinal();
			if (this.postMessageParameters != null)
			{
				for (int i = 0; i < this.postMessageParameters.Length; i++)
				{
					SkeinEngine.Parameter parameter = this.postMessageParameters[i];
					this.UbiComplete(parameter.Type, parameter.Value);
				}
			}
			int blockSize = this.BlockSize;
			int num = (this.outputSizeBytes + blockSize - 1) / blockSize;
			for (int j = 0; j < num; j++)
			{
				int num2 = Math.Min(blockSize, this.outputSizeBytes - j * blockSize);
				this.Output((ulong)((long)j), outBytes, outOff + j * blockSize, num2);
			}
			this.Reset();
			return this.outputSizeBytes;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0005311C File Offset: 0x0005211C
		private void Output(ulong outputSequence, byte[] outBytes, int outOff, int outputBytes)
		{
			byte[] array = new byte[8];
			ThreefishEngine.WordToBytes(outputSequence, array, 0);
			ulong[] array2 = new ulong[this.chain.Length];
			this.UbiInit(63);
			this.ubi.Update(array, 0, array.Length, array2);
			this.ubi.DoFinal(array2);
			int num = (outputBytes + 8 - 1) / 8;
			for (int i = 0; i < num; i++)
			{
				int num2 = Math.Min(8, outputBytes - i * 8);
				if (num2 == 8)
				{
					ThreefishEngine.WordToBytes(array2[i], outBytes, outOff + i * 8);
				}
				else
				{
					ThreefishEngine.WordToBytes(array2[i], array, 0);
					Array.Copy(array, 0, outBytes, outOff + i * 8, num2);
				}
			}
		}

		// Token: 0x04000B7A RID: 2938
		public const int SKEIN_256 = 256;

		// Token: 0x04000B7B RID: 2939
		public const int SKEIN_512 = 512;

		// Token: 0x04000B7C RID: 2940
		public const int SKEIN_1024 = 1024;

		// Token: 0x04000B7D RID: 2941
		private const int PARAM_TYPE_KEY = 0;

		// Token: 0x04000B7E RID: 2942
		private const int PARAM_TYPE_CONFIG = 4;

		// Token: 0x04000B7F RID: 2943
		private const int PARAM_TYPE_MESSAGE = 48;

		// Token: 0x04000B80 RID: 2944
		private const int PARAM_TYPE_OUTPUT = 63;

		// Token: 0x04000B81 RID: 2945
		private static readonly IDictionary INITIAL_STATES = Platform.CreateHashtable();

		// Token: 0x04000B82 RID: 2946
		private readonly ThreefishEngine threefish;

		// Token: 0x04000B83 RID: 2947
		private readonly int outputSizeBytes;

		// Token: 0x04000B84 RID: 2948
		private ulong[] chain;

		// Token: 0x04000B85 RID: 2949
		private ulong[] initialState;

		// Token: 0x04000B86 RID: 2950
		private byte[] key;

		// Token: 0x04000B87 RID: 2951
		private SkeinEngine.Parameter[] preMessageParameters;

		// Token: 0x04000B88 RID: 2952
		private SkeinEngine.Parameter[] postMessageParameters;

		// Token: 0x04000B89 RID: 2953
		private readonly SkeinEngine.UBI ubi;

		// Token: 0x04000B8A RID: 2954
		private readonly byte[] singleByte = new byte[1];

		// Token: 0x020002D6 RID: 726
		private class Configuration
		{
			// Token: 0x060012AA RID: 4778 RVA: 0x000531BC File Offset: 0x000521BC
			public Configuration(long outputSizeBits)
			{
				this.bytes[0] = 83;
				this.bytes[1] = 72;
				this.bytes[2] = 65;
				this.bytes[3] = 51;
				this.bytes[4] = 1;
				this.bytes[5] = 0;
				ThreefishEngine.WordToBytes((ulong)outputSizeBits, this.bytes, 8);
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x060012AB RID: 4779 RVA: 0x00053224 File Offset: 0x00052224
			public byte[] Bytes
			{
				get
				{
					return this.bytes;
				}
			}

			// Token: 0x04000B8B RID: 2955
			private byte[] bytes = new byte[32];
		}

		// Token: 0x020002D7 RID: 727
		public class Parameter
		{
			// Token: 0x060012AC RID: 4780 RVA: 0x00053238 File Offset: 0x00052238
			public Parameter(int type, byte[] value)
			{
				this.type = type;
				this.value = value;
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x060012AD RID: 4781 RVA: 0x0005325C File Offset: 0x0005225C
			public int Type
			{
				get
				{
					return this.type;
				}
			}

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x060012AE RID: 4782 RVA: 0x00053270 File Offset: 0x00052270
			public byte[] Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x04000B8C RID: 2956
			private int type;

			// Token: 0x04000B8D RID: 2957
			private byte[] value;
		}

		// Token: 0x020002D8 RID: 728
		private class UbiTweak
		{
			// Token: 0x060012AF RID: 4783 RVA: 0x00053284 File Offset: 0x00052284
			public UbiTweak()
			{
				this.Reset();
			}

			// Token: 0x060012B0 RID: 4784 RVA: 0x000532AC File Offset: 0x000522AC
			public void Reset(SkeinEngine.UbiTweak tweak)
			{
				this.tweak = Arrays.Clone(tweak.tweak, this.tweak);
				this.extendedPosition = tweak.extendedPosition;
			}

			// Token: 0x060012B1 RID: 4785 RVA: 0x000532DC File Offset: 0x000522DC
			public void Reset()
			{
				this.tweak[0] = 0UL;
				this.tweak[1] = 0UL;
				this.extendedPosition = false;
				this.First = true;
			}

			// Token: 0x170003B3 RID: 947
			// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0005330C File Offset: 0x0005230C
			// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0005332C File Offset: 0x0005232C
			public uint Type
			{
				get
				{
					return (uint)((this.tweak[1] >> 56) & 63UL);
				}
				set
				{
					this.tweak[1] = (this.tweak[1] & 18446743798831644672UL) | (((ulong)value & 63UL) << 56);
				}
			}

			// Token: 0x170003B4 RID: 948
			// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00053360 File Offset: 0x00052360
			// (set) Token: 0x060012B5 RID: 4789 RVA: 0x00053388 File Offset: 0x00052388
			public bool First
			{
				get
				{
					return (this.tweak[1] & 4611686018427387904UL) != 0UL;
				}
				set
				{
					ulong[] array;
					if (value)
					{
						(array = this.tweak)[1] = array[1] | 4611686018427387904UL;
						return;
					}
					(array = this.tweak)[1] = array[1] & 13835058055282163711UL;
				}
			}

			// Token: 0x170003B5 RID: 949
			// (get) Token: 0x060012B6 RID: 4790 RVA: 0x000533C8 File Offset: 0x000523C8
			// (set) Token: 0x060012B7 RID: 4791 RVA: 0x000533F0 File Offset: 0x000523F0
			public bool Final
			{
				get
				{
					return (this.tweak[1] & 9223372036854775808UL) != 0UL;
				}
				set
				{
					ulong[] array;
					if (value)
					{
						(array = this.tweak)[1] = array[1] | 9223372036854775808UL;
						return;
					}
					(array = this.tweak)[1] = array[1] & 9223372036854775807UL;
				}
			}

			// Token: 0x060012B8 RID: 4792 RVA: 0x00053430 File Offset: 0x00052430
			public void AdvancePosition(int advance)
			{
				if (this.extendedPosition)
				{
					ulong[] array = new ulong[]
					{
						this.tweak[0] & (ulong)(-1),
						(this.tweak[0] >> 32) & (ulong)(-1),
						this.tweak[1] & (ulong)(-1)
					};
					ulong num = (ulong)((long)advance);
					for (int i = 0; i < array.Length; i++)
					{
						num += array[i];
						array[i] = num;
						num >>= 32;
					}
					this.tweak[0] = ((array[1] & (ulong)(-1)) << 32) | (array[0] & (ulong)(-1));
					this.tweak[1] = (this.tweak[1] & 18446744069414584320UL) | (array[2] & (ulong)(-1));
					return;
				}
				ulong num2 = this.tweak[0];
				num2 += (ulong)advance;
				this.tweak[0] = num2;
				if (num2 > 18446744069414584320UL)
				{
					this.extendedPosition = true;
				}
			}

			// Token: 0x060012B9 RID: 4793 RVA: 0x00053500 File Offset: 0x00052500
			public ulong[] GetWords()
			{
				return this.tweak;
			}

			// Token: 0x060012BA RID: 4794 RVA: 0x00053514 File Offset: 0x00052514
			public override string ToString()
			{
				return string.Concat(new object[] { this.Type, " first: ", this.First, ", final: ", this.Final });
			}

			// Token: 0x04000B8E RID: 2958
			private const ulong LOW_RANGE = 18446744069414584320UL;

			// Token: 0x04000B8F RID: 2959
			private const ulong T1_FINAL = 9223372036854775808UL;

			// Token: 0x04000B90 RID: 2960
			private const ulong T1_FIRST = 4611686018427387904UL;

			// Token: 0x04000B91 RID: 2961
			private ulong[] tweak = new ulong[2];

			// Token: 0x04000B92 RID: 2962
			private bool extendedPosition;
		}

		// Token: 0x020002D9 RID: 729
		private class UBI
		{
			// Token: 0x060012BB RID: 4795 RVA: 0x00053568 File Offset: 0x00052568
			public UBI(SkeinEngine engine, int blockSize)
			{
				this.engine = engine;
				this.currentBlock = new byte[blockSize];
				this.message = new ulong[this.currentBlock.Length / 8];
			}

			// Token: 0x060012BC RID: 4796 RVA: 0x000535B0 File Offset: 0x000525B0
			public void Reset(SkeinEngine.UBI ubi)
			{
				this.currentBlock = Arrays.Clone(ubi.currentBlock, this.currentBlock);
				this.currentOffset = ubi.currentOffset;
				this.message = Arrays.Clone(ubi.message, this.message);
				this.tweak.Reset(ubi.tweak);
			}

			// Token: 0x060012BD RID: 4797 RVA: 0x00053608 File Offset: 0x00052608
			public void Reset(int type)
			{
				this.tweak.Reset();
				this.tweak.Type = (uint)type;
				this.currentOffset = 0;
			}

			// Token: 0x060012BE RID: 4798 RVA: 0x00053634 File Offset: 0x00052634
			public void Update(byte[] value, int offset, int len, ulong[] output)
			{
				int num = 0;
				while (len > num)
				{
					if (this.currentOffset == this.currentBlock.Length)
					{
						this.ProcessBlock(output);
						this.tweak.First = false;
						this.currentOffset = 0;
					}
					int num2 = Math.Min(len - num, this.currentBlock.Length - this.currentOffset);
					Array.Copy(value, offset + num, this.currentBlock, this.currentOffset, num2);
					num += num2;
					this.currentOffset += num2;
					this.tweak.AdvancePosition(num2);
				}
			}

			// Token: 0x060012BF RID: 4799 RVA: 0x000536C0 File Offset: 0x000526C0
			private void ProcessBlock(ulong[] output)
			{
				this.engine.threefish.Init(true, this.engine.chain, this.tweak.GetWords());
				for (int i = 0; i < this.message.Length; i++)
				{
					this.message[i] = ThreefishEngine.BytesToWord(this.currentBlock, i * 8);
				}
				this.engine.threefish.ProcessBlock(this.message, output);
				for (int j = 0; j < output.Length; j++)
				{
					IntPtr intPtr;
					output[(int)(intPtr = (IntPtr)j)] = output[(int)intPtr] ^ this.message[j];
				}
			}

			// Token: 0x060012C0 RID: 4800 RVA: 0x00053758 File Offset: 0x00052758
			public void DoFinal(ulong[] output)
			{
				for (int i = this.currentOffset; i < this.currentBlock.Length; i++)
				{
					this.currentBlock[i] = 0;
				}
				this.tweak.Final = true;
				this.ProcessBlock(output);
			}

			// Token: 0x04000B93 RID: 2963
			private readonly SkeinEngine.UbiTweak tweak = new SkeinEngine.UbiTweak();

			// Token: 0x04000B94 RID: 2964
			private readonly SkeinEngine engine;

			// Token: 0x04000B95 RID: 2965
			private byte[] currentBlock;

			// Token: 0x04000B96 RID: 2966
			private int currentOffset;

			// Token: 0x04000B97 RID: 2967
			private ulong[] message;
		}
	}
}
