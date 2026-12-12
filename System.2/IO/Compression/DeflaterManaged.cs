using System;

namespace System.IO.Compression
{
	// Token: 0x02000420 RID: 1056
	internal class DeflaterManaged : IDeflater, IDisposable
	{
		// Token: 0x0600276C RID: 10092 RVA: 0x000B5762 File Offset: 0x000B3962
		internal DeflaterManaged()
		{
			this.deflateEncoder = new FastEncoder();
			this.copyEncoder = new CopyEncoder();
			this.input = new DeflateInput();
			this.output = new OutputBuffer();
			this.processingState = DeflaterManaged.DeflaterState.NotStarted;
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x000B579D File Offset: 0x000B399D
		private bool NeedsInput()
		{
			return ((IDeflater)this).NeedsInput();
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000B57A5 File Offset: 0x000B39A5
		bool IDeflater.NeedsInput()
		{
			return this.input.Count == 0 && this.deflateEncoder.BytesInHistory == 0;
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x000B57C4 File Offset: 0x000B39C4
		void IDeflater.SetInput(byte[] inputBuffer, int startIndex, int count)
		{
			this.input.Buffer = inputBuffer;
			this.input.Count = count;
			this.input.StartIndex = startIndex;
			if (count > 0 && count < 256)
			{
				DeflaterManaged.DeflaterState deflaterState = this.processingState;
				if (deflaterState != DeflaterManaged.DeflaterState.NotStarted)
				{
					if (deflaterState == DeflaterManaged.DeflaterState.CompressThenCheck)
					{
						this.processingState = DeflaterManaged.DeflaterState.HandlingSmallData;
						return;
					}
					if (deflaterState != DeflaterManaged.DeflaterState.CheckingForIncompressible)
					{
						return;
					}
				}
				this.processingState = DeflaterManaged.DeflaterState.StartingSmallData;
				return;
			}
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000B5824 File Offset: 0x000B3A24
		int IDeflater.GetDeflateOutput(byte[] outputBuffer)
		{
			this.output.UpdateBuffer(outputBuffer);
			switch (this.processingState)
			{
			case DeflaterManaged.DeflaterState.NotStarted:
			{
				DeflateInput.InputState inputState = this.input.DumpState();
				OutputBuffer.BufferState bufferState = this.output.DumpState();
				this.deflateEncoder.GetBlockHeader(this.output);
				this.deflateEncoder.GetCompressedData(this.input, this.output);
				if (!this.UseCompressed(this.deflateEncoder.LastCompressionRatio))
				{
					this.input.RestoreState(inputState);
					this.output.RestoreState(bufferState);
					this.copyEncoder.GetBlock(this.input, this.output, false);
					this.FlushInputWindows();
					this.processingState = DeflaterManaged.DeflaterState.CheckingForIncompressible;
					goto IL_023A;
				}
				this.processingState = DeflaterManaged.DeflaterState.CompressThenCheck;
				goto IL_023A;
			}
			case DeflaterManaged.DeflaterState.SlowDownForIncompressible1:
				this.deflateEncoder.GetBlockFooter(this.output);
				this.processingState = DeflaterManaged.DeflaterState.SlowDownForIncompressible2;
				break;
			case DeflaterManaged.DeflaterState.SlowDownForIncompressible2:
				break;
			case DeflaterManaged.DeflaterState.StartingSmallData:
				this.deflateEncoder.GetBlockHeader(this.output);
				this.processingState = DeflaterManaged.DeflaterState.HandlingSmallData;
				goto IL_0223;
			case DeflaterManaged.DeflaterState.CompressThenCheck:
				this.deflateEncoder.GetCompressedData(this.input, this.output);
				if (!this.UseCompressed(this.deflateEncoder.LastCompressionRatio))
				{
					this.processingState = DeflaterManaged.DeflaterState.SlowDownForIncompressible1;
					this.inputFromHistory = this.deflateEncoder.UnprocessedInput;
					goto IL_023A;
				}
				goto IL_023A;
			case DeflaterManaged.DeflaterState.CheckingForIncompressible:
			{
				DeflateInput.InputState inputState2 = this.input.DumpState();
				OutputBuffer.BufferState bufferState2 = this.output.DumpState();
				this.deflateEncoder.GetBlock(this.input, this.output, 8072);
				if (!this.UseCompressed(this.deflateEncoder.LastCompressionRatio))
				{
					this.input.RestoreState(inputState2);
					this.output.RestoreState(bufferState2);
					this.copyEncoder.GetBlock(this.input, this.output, false);
					this.FlushInputWindows();
					goto IL_023A;
				}
				goto IL_023A;
			}
			case DeflaterManaged.DeflaterState.HandlingSmallData:
				goto IL_0223;
			default:
				goto IL_023A;
			}
			if (this.inputFromHistory.Count > 0)
			{
				this.copyEncoder.GetBlock(this.inputFromHistory, this.output, false);
			}
			if (this.inputFromHistory.Count == 0)
			{
				this.deflateEncoder.FlushInput();
				this.processingState = DeflaterManaged.DeflaterState.CheckingForIncompressible;
				goto IL_023A;
			}
			goto IL_023A;
			IL_0223:
			this.deflateEncoder.GetCompressedData(this.input, this.output);
			IL_023A:
			return this.output.BytesWritten;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x000B5A78 File Offset: 0x000B3C78
		bool IDeflater.Finish(byte[] outputBuffer, out int bytesRead)
		{
			if (this.processingState == DeflaterManaged.DeflaterState.NotStarted)
			{
				bytesRead = 0;
				return true;
			}
			this.output.UpdateBuffer(outputBuffer);
			if (this.processingState == DeflaterManaged.DeflaterState.CompressThenCheck || this.processingState == DeflaterManaged.DeflaterState.HandlingSmallData || this.processingState == DeflaterManaged.DeflaterState.SlowDownForIncompressible1)
			{
				this.deflateEncoder.GetBlockFooter(this.output);
			}
			this.WriteFinal();
			bytesRead = this.output.BytesWritten;
			return true;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x000B5ADE File Offset: 0x000B3CDE
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x000B5AE0 File Offset: 0x000B3CE0
		protected void Dispose(bool disposing)
		{
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x000B5AE2 File Offset: 0x000B3CE2
		private bool UseCompressed(double ratio)
		{
			return ratio <= 1.0;
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x000B5AF3 File Offset: 0x000B3CF3
		private void FlushInputWindows()
		{
			this.deflateEncoder.FlushInput();
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x000B5B00 File Offset: 0x000B3D00
		private void WriteFinal()
		{
			this.copyEncoder.GetBlock(null, this.output, true);
		}

		// Token: 0x04002159 RID: 8537
		private const int MinBlockSize = 256;

		// Token: 0x0400215A RID: 8538
		private const int MaxHeaderFooterGoo = 120;

		// Token: 0x0400215B RID: 8539
		private const int CleanCopySize = 8072;

		// Token: 0x0400215C RID: 8540
		private const double BadCompressionThreshold = 1.0;

		// Token: 0x0400215D RID: 8541
		private FastEncoder deflateEncoder;

		// Token: 0x0400215E RID: 8542
		private CopyEncoder copyEncoder;

		// Token: 0x0400215F RID: 8543
		private DeflateInput input;

		// Token: 0x04002160 RID: 8544
		private OutputBuffer output;

		// Token: 0x04002161 RID: 8545
		private DeflaterManaged.DeflaterState processingState;

		// Token: 0x04002162 RID: 8546
		private DeflateInput inputFromHistory;

		// Token: 0x02000815 RID: 2069
		private enum DeflaterState
		{
			// Token: 0x04003575 RID: 13685
			NotStarted,
			// Token: 0x04003576 RID: 13686
			SlowDownForIncompressible1,
			// Token: 0x04003577 RID: 13687
			SlowDownForIncompressible2,
			// Token: 0x04003578 RID: 13688
			StartingSmallData,
			// Token: 0x04003579 RID: 13689
			CompressThenCheck,
			// Token: 0x0400357A RID: 13690
			CheckingForIncompressible,
			// Token: 0x0400357B RID: 13691
			HandlingSmallData
		}
	}
}
