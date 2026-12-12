using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200044C RID: 1100
	internal class DtlsReliableHandshake
	{
		// Token: 0x06001D75 RID: 7541 RVA: 0x0009BEB8 File Offset: 0x0009AEB8
		internal DtlsReliableHandshake(TlsContext context, DtlsRecordLayer transport)
		{
			this.mRecordLayer = transport;
			this.mHandshakeHash = new DeferredHash();
			this.mHandshakeHash.Init(context);
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0009BF1C File Offset: 0x0009AF1C
		internal void NotifyHelloComplete()
		{
			this.mHandshakeHash = this.mHandshakeHash.NotifyPrfDetermined();
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0009BF3C File Offset: 0x0009AF3C
		internal TlsHandshakeHash HandshakeHash
		{
			get
			{
				return this.mHandshakeHash;
			}
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0009BF50 File Offset: 0x0009AF50
		internal TlsHandshakeHash PrepareToFinish()
		{
			TlsHandshakeHash tlsHandshakeHash = this.mHandshakeHash;
			this.mHandshakeHash = this.mHandshakeHash.StopTracking();
			return tlsHandshakeHash;
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0009BF78 File Offset: 0x0009AF78
		internal void SendMessage(byte msg_type, byte[] body)
		{
			TlsUtilities.CheckUint24(body.Length);
			if (!this.mSending)
			{
				this.CheckInboundFlight();
				this.mSending = true;
				this.mOutboundFlight.Clear();
			}
			DtlsReliableHandshake.Message message = new DtlsReliableHandshake.Message(this.mMessageSeq++, msg_type, body);
			this.mOutboundFlight.Add(message);
			this.WriteMessage(message);
			this.UpdateHandshakeMessagesDigest(message);
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0009BFE4 File Offset: 0x0009AFE4
		internal byte[] ReceiveMessageBody(byte msg_type)
		{
			DtlsReliableHandshake.Message message = this.ReceiveMessage();
			if (message.Type != msg_type)
			{
				throw new TlsFatalAlert(10);
			}
			return message.Body;
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0009C010 File Offset: 0x0009B010
		internal DtlsReliableHandshake.Message ReceiveMessage()
		{
			if (this.mSending)
			{
				this.mSending = false;
				this.PrepareInboundFlight();
			}
			DtlsReassembler dtlsReassembler = (DtlsReassembler)this.mCurrentInboundFlight[this.mNextReceiveSeq];
			if (dtlsReassembler != null)
			{
				byte[] bodyIfComplete = dtlsReassembler.GetBodyIfComplete();
				if (bodyIfComplete != null)
				{
					this.mPreviousInboundFlight = null;
					return this.UpdateHandshakeMessagesDigest(new DtlsReliableHandshake.Message(this.mNextReceiveSeq++, dtlsReassembler.MsgType, bodyIfComplete));
				}
			}
			byte[] array = null;
			int num = 1000;
			DtlsReliableHandshake.Message message;
			for (;;)
			{
				int receiveLimit = this.mRecordLayer.GetReceiveLimit();
				if (array != null && array.Length >= receiveLimit)
				{
					goto IL_0092;
				}
				array = new byte[receiveLimit];
				try
				{
					DtlsReassembler dtlsReassembler3;
					byte[] bodyIfComplete2;
					for (;;)
					{
						IL_0092:
						int num2 = this.mRecordLayer.Receive(array, 0, receiveLimit, num);
						if (num2 < 0)
						{
							goto IL_0214;
						}
						if (num2 >= 12)
						{
							int num3 = TlsUtilities.ReadUint24(array, 9);
							if (num2 == num3 + 12)
							{
								int num4 = TlsUtilities.ReadUint16(array, 4);
								if (num4 <= this.mNextReceiveSeq + 10)
								{
									byte b = TlsUtilities.ReadUint8(array, 0);
									int num5 = TlsUtilities.ReadUint24(array, 1);
									int num6 = TlsUtilities.ReadUint24(array, 6);
									if (num6 + num3 <= num5)
									{
										if (num4 < this.mNextReceiveSeq)
										{
											if (this.mPreviousInboundFlight != null)
											{
												DtlsReassembler dtlsReassembler2 = (DtlsReassembler)this.mPreviousInboundFlight[num4];
												if (dtlsReassembler2 != null)
												{
													dtlsReassembler2.ContributeFragment(b, num5, array, 12, num6, num3);
													if (DtlsReliableHandshake.CheckAll(this.mPreviousInboundFlight))
													{
														this.ResendOutboundFlight();
														num = Math.Min(num * 2, 60000);
														DtlsReliableHandshake.ResetAll(this.mPreviousInboundFlight);
													}
												}
											}
										}
										else
										{
											dtlsReassembler3 = (DtlsReassembler)this.mCurrentInboundFlight[num4];
											if (dtlsReassembler3 == null)
											{
												dtlsReassembler3 = new DtlsReassembler(b, num5);
												this.mCurrentInboundFlight[num4] = dtlsReassembler3;
											}
											dtlsReassembler3.ContributeFragment(b, num5, array, 12, num6, num3);
											if (num4 == this.mNextReceiveSeq)
											{
												bodyIfComplete2 = dtlsReassembler3.GetBodyIfComplete();
												if (bodyIfComplete2 != null)
												{
													break;
												}
											}
										}
									}
								}
							}
						}
					}
					this.mPreviousInboundFlight = null;
					message = this.UpdateHandshakeMessagesDigest(new DtlsReliableHandshake.Message(this.mNextReceiveSeq++, dtlsReassembler3.MsgType, bodyIfComplete2));
					break;
					IL_0214:;
				}
				catch (IOException)
				{
				}
				this.ResendOutboundFlight();
				num = Math.Min(num * 2, 60000);
			}
			return message;
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0009C270 File Offset: 0x0009B270
		internal void Finish()
		{
			DtlsHandshakeRetransmit dtlsHandshakeRetransmit = null;
			if (!this.mSending)
			{
				this.CheckInboundFlight();
			}
			else if (this.mCurrentInboundFlight != null)
			{
				dtlsHandshakeRetransmit = new DtlsReliableHandshake.Retransmit(this);
			}
			this.mRecordLayer.HandshakeSuccessful(dtlsHandshakeRetransmit);
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0009C2AC File Offset: 0x0009B2AC
		internal void ResetHandshakeMessagesDigest()
		{
			this.mHandshakeHash.Reset();
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0009C2C4 File Offset: 0x0009B2C4
		private void HandleRetransmittedHandshakeRecord(int epoch, byte[] buf, int off, int len)
		{
			if (len < 12)
			{
				return;
			}
			int num = TlsUtilities.ReadUint24(buf, off + 9);
			if (len != num + 12)
			{
				return;
			}
			int num2 = TlsUtilities.ReadUint16(buf, off + 4);
			if (num2 >= this.mNextReceiveSeq)
			{
				return;
			}
			byte b = TlsUtilities.ReadUint8(buf, off);
			int num3 = ((b == 20) ? 1 : 0);
			if (epoch != num3)
			{
				return;
			}
			int num4 = TlsUtilities.ReadUint24(buf, off + 1);
			int num5 = TlsUtilities.ReadUint24(buf, off + 6);
			if (num5 + num > num4)
			{
				return;
			}
			DtlsReassembler dtlsReassembler = (DtlsReassembler)this.mCurrentInboundFlight[num2];
			if (dtlsReassembler != null)
			{
				dtlsReassembler.ContributeFragment(b, num4, buf, off + 12, num5, num);
				if (DtlsReliableHandshake.CheckAll(this.mCurrentInboundFlight))
				{
					this.ResendOutboundFlight();
					DtlsReliableHandshake.ResetAll(this.mCurrentInboundFlight);
				}
			}
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0009C384 File Offset: 0x0009B384
		private void CheckInboundFlight()
		{
			foreach (object obj in this.mCurrentInboundFlight.Keys)
			{
				int num = (int)obj;
				int num2 = this.mNextReceiveSeq;
			}
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x0009C3F4 File Offset: 0x0009B3F4
		private void PrepareInboundFlight()
		{
			DtlsReliableHandshake.ResetAll(this.mCurrentInboundFlight);
			this.mPreviousInboundFlight = this.mCurrentInboundFlight;
			this.mCurrentInboundFlight = Platform.CreateHashtable();
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x0009C424 File Offset: 0x0009B424
		private void ResendOutboundFlight()
		{
			this.mRecordLayer.ResetWriteEpoch();
			for (int i = 0; i < this.mOutboundFlight.Count; i++)
			{
				this.WriteMessage((DtlsReliableHandshake.Message)this.mOutboundFlight[i]);
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0009C46C File Offset: 0x0009B46C
		private DtlsReliableHandshake.Message UpdateHandshakeMessagesDigest(DtlsReliableHandshake.Message message)
		{
			if (message.Type != 0)
			{
				byte[] body = message.Body;
				byte[] array = new byte[12];
				TlsUtilities.WriteUint8(message.Type, array, 0);
				TlsUtilities.WriteUint24(body.Length, array, 1);
				TlsUtilities.WriteUint16(message.Seq, array, 4);
				TlsUtilities.WriteUint24(0, array, 6);
				TlsUtilities.WriteUint24(body.Length, array, 9);
				this.mHandshakeHash.BlockUpdate(array, 0, array.Length);
				this.mHandshakeHash.BlockUpdate(body, 0, body.Length);
			}
			return message;
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0009C4E8 File Offset: 0x0009B4E8
		private void WriteMessage(DtlsReliableHandshake.Message message)
		{
			int sendLimit = this.mRecordLayer.GetSendLimit();
			int num = sendLimit - 12;
			if (num < 1)
			{
				throw new TlsFatalAlert(80);
			}
			int num2 = message.Body.Length;
			int num3 = 0;
			do
			{
				int num4 = Math.Min(num2 - num3, num);
				this.WriteHandshakeFragment(message, num3, num4);
				num3 += num4;
			}
			while (num3 < num2);
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0009C53C File Offset: 0x0009B53C
		private void WriteHandshakeFragment(DtlsReliableHandshake.Message message, int fragment_offset, int fragment_length)
		{
			DtlsReliableHandshake.RecordLayerBuffer recordLayerBuffer = new DtlsReliableHandshake.RecordLayerBuffer(12 + fragment_length);
			TlsUtilities.WriteUint8(message.Type, recordLayerBuffer);
			TlsUtilities.WriteUint24(message.Body.Length, recordLayerBuffer);
			TlsUtilities.WriteUint16(message.Seq, recordLayerBuffer);
			TlsUtilities.WriteUint24(fragment_offset, recordLayerBuffer);
			TlsUtilities.WriteUint24(fragment_length, recordLayerBuffer);
			recordLayerBuffer.Write(message.Body, fragment_offset, fragment_length);
			recordLayerBuffer.SendToRecordLayer(this.mRecordLayer);
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0009C5A4 File Offset: 0x0009B5A4
		private static bool CheckAll(IDictionary inboundFlight)
		{
			foreach (object obj in inboundFlight.Values)
			{
				DtlsReassembler dtlsReassembler = (DtlsReassembler)obj;
				if (dtlsReassembler.GetBodyIfComplete() == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0009C614 File Offset: 0x0009B614
		private static void ResetAll(IDictionary inboundFlight)
		{
			foreach (object obj in inboundFlight.Values)
			{
				DtlsReassembler dtlsReassembler = (DtlsReassembler)obj;
				dtlsReassembler.Reset();
			}
		}

		// Token: 0x040012A5 RID: 4773
		private const int MAX_RECEIVE_AHEAD = 10;

		// Token: 0x040012A6 RID: 4774
		private readonly DtlsRecordLayer mRecordLayer;

		// Token: 0x040012A7 RID: 4775
		private TlsHandshakeHash mHandshakeHash;

		// Token: 0x040012A8 RID: 4776
		private IDictionary mCurrentInboundFlight = Platform.CreateHashtable();

		// Token: 0x040012A9 RID: 4777
		private IDictionary mPreviousInboundFlight = null;

		// Token: 0x040012AA RID: 4778
		private IList mOutboundFlight = Platform.CreateArrayList();

		// Token: 0x040012AB RID: 4779
		private bool mSending = true;

		// Token: 0x040012AC RID: 4780
		private int mMessageSeq = 0;

		// Token: 0x040012AD RID: 4781
		private int mNextReceiveSeq = 0;

		// Token: 0x0200044D RID: 1101
		internal class Message
		{
			// Token: 0x06001D87 RID: 7559 RVA: 0x0009C678 File Offset: 0x0009B678
			internal Message(int message_seq, byte msg_type, byte[] body)
			{
				this.mMessageSeq = message_seq;
				this.mMsgType = msg_type;
				this.mBody = body;
			}

			// Token: 0x17000528 RID: 1320
			// (get) Token: 0x06001D88 RID: 7560 RVA: 0x0009C6A0 File Offset: 0x0009B6A0
			public int Seq
			{
				get
				{
					return this.mMessageSeq;
				}
			}

			// Token: 0x17000529 RID: 1321
			// (get) Token: 0x06001D89 RID: 7561 RVA: 0x0009C6B4 File Offset: 0x0009B6B4
			public byte Type
			{
				get
				{
					return this.mMsgType;
				}
			}

			// Token: 0x1700052A RID: 1322
			// (get) Token: 0x06001D8A RID: 7562 RVA: 0x0009C6C8 File Offset: 0x0009B6C8
			public byte[] Body
			{
				get
				{
					return this.mBody;
				}
			}

			// Token: 0x040012AE RID: 4782
			private readonly int mMessageSeq;

			// Token: 0x040012AF RID: 4783
			private readonly byte mMsgType;

			// Token: 0x040012B0 RID: 4784
			private readonly byte[] mBody;
		}

		// Token: 0x0200044E RID: 1102
		internal class RecordLayerBuffer : MemoryStream
		{
			// Token: 0x06001D8B RID: 7563 RVA: 0x0009C6DC File Offset: 0x0009B6DC
			internal RecordLayerBuffer(int size)
				: base(size)
			{
			}

			// Token: 0x06001D8C RID: 7564 RVA: 0x0009C6F0 File Offset: 0x0009B6F0
			internal void SendToRecordLayer(DtlsRecordLayer recordLayer)
			{
				byte[] buffer = this.GetBuffer();
				int num = (int)this.Length;
				recordLayer.Send(buffer, 0, num);
				Platform.Dispose(this);
			}
		}

		// Token: 0x0200044F RID: 1103
		internal class Retransmit : DtlsHandshakeRetransmit
		{
			// Token: 0x06001D8D RID: 7565 RVA: 0x0009C71C File Offset: 0x0009B71C
			internal Retransmit(DtlsReliableHandshake outer)
			{
				this.mOuter = outer;
			}

			// Token: 0x06001D8E RID: 7566 RVA: 0x0009C738 File Offset: 0x0009B738
			public void ReceivedHandshakeRecord(int epoch, byte[] buf, int off, int len)
			{
				this.mOuter.HandleRetransmittedHandshakeRecord(epoch, buf, off, len);
			}

			// Token: 0x040012B1 RID: 4785
			private readonly DtlsReliableHandshake mOuter;
		}
	}
}
