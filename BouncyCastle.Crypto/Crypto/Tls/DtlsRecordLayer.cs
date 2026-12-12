using System;
using System.IO;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200044B RID: 1099
	internal class DtlsRecordLayer : DatagramTransport
	{
		// Token: 0x06001D61 RID: 7521 RVA: 0x0009B5EC File Offset: 0x0009A5EC
		internal DtlsRecordLayer(DatagramTransport transport, TlsContext context, TlsPeer peer, byte contentType)
		{
			this.mTransport = transport;
			this.mContext = context;
			this.mPeer = peer;
			this.mInHandshake = true;
			this.mCurrentEpoch = new DtlsEpoch(0, new TlsNullCipher(context));
			this.mPendingEpoch = null;
			this.mReadEpoch = this.mCurrentEpoch;
			this.mWriteEpoch = this.mCurrentEpoch;
			this.SetPlaintextLimit(16384);
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0009B6A0 File Offset: 0x0009A6A0
		internal virtual void SetPlaintextLimit(int plaintextLimit)
		{
			this.mPlaintextLimit = plaintextLimit;
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x0009B6B8 File Offset: 0x0009A6B8
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x0009B6D0 File Offset: 0x0009A6D0
		internal virtual ProtocolVersion ReadVersion
		{
			get
			{
				return this.mReadVersion;
			}
			set
			{
				this.mReadVersion = value;
			}
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0009B6E8 File Offset: 0x0009A6E8
		internal virtual void SetWriteVersion(ProtocolVersion writeVersion)
		{
			this.mWriteVersion = writeVersion;
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0009B700 File Offset: 0x0009A700
		internal virtual void InitPendingEpoch(TlsCipher pendingCipher)
		{
			if (this.mPendingEpoch != null)
			{
				throw new InvalidOperationException();
			}
			this.mPendingEpoch = new DtlsEpoch(this.mWriteEpoch.Epoch + 1, pendingCipher);
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0009B734 File Offset: 0x0009A734
		internal virtual void HandshakeSuccessful(DtlsHandshakeRetransmit retransmit)
		{
			if (this.mReadEpoch == this.mCurrentEpoch || this.mWriteEpoch == this.mCurrentEpoch)
			{
				throw new InvalidOperationException();
			}
			if (retransmit != null)
			{
				this.mRetransmit = retransmit;
				this.mRetransmitEpoch = this.mCurrentEpoch;
				this.mRetransmitExpiry = DateTimeUtilities.CurrentUnixMs() + 240000L;
			}
			this.mInHandshake = false;
			this.mCurrentEpoch = this.mPendingEpoch;
			this.mPendingEpoch = null;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0009B7A8 File Offset: 0x0009A7A8
		internal virtual void ResetWriteEpoch()
		{
			if (this.mRetransmitEpoch != null)
			{
				this.mWriteEpoch = this.mRetransmitEpoch;
				return;
			}
			this.mWriteEpoch = this.mCurrentEpoch;
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0009B7D8 File Offset: 0x0009A7D8
		public virtual int GetReceiveLimit()
		{
			return Math.Min(this.mPlaintextLimit, this.mReadEpoch.Cipher.GetPlaintextLimit(this.mTransport.GetReceiveLimit() - 13));
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0009B810 File Offset: 0x0009A810
		public virtual int GetSendLimit()
		{
			return Math.Min(this.mPlaintextLimit, this.mWriteEpoch.Cipher.GetPlaintextLimit(this.mTransport.GetSendLimit() - 13));
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0009B848 File Offset: 0x0009A848
		public virtual int Receive(byte[] buf, int off, int len, int waitMillis)
		{
			byte[] array = null;
			int num3;
			for (;;)
			{
				int num = Math.Min(len, this.GetReceiveLimit()) + 13;
				if (array == null || array.Length < num)
				{
					array = new byte[num];
				}
				try
				{
					if (this.mRetransmit != null && DateTimeUtilities.CurrentUnixMs() > this.mRetransmitExpiry)
					{
						this.mRetransmit = null;
						this.mRetransmitEpoch = null;
					}
					int num2 = this.ReceiveRecord(array, 0, num, waitMillis);
					if (num2 < 0)
					{
						num3 = num2;
					}
					else
					{
						if (num2 < 13)
						{
							continue;
						}
						int num4 = TlsUtilities.ReadUint16(array, 11);
						if (num2 != num4 + 13)
						{
							continue;
						}
						byte b = TlsUtilities.ReadUint8(array, 0);
						switch (b)
						{
						case 20:
						case 21:
						case 22:
						case 23:
						case 24:
						{
							int num5 = TlsUtilities.ReadUint16(array, 3);
							DtlsEpoch dtlsEpoch = null;
							if (num5 == this.mReadEpoch.Epoch)
							{
								dtlsEpoch = this.mReadEpoch;
							}
							else if (b == 22 && this.mRetransmitEpoch != null && num5 == this.mRetransmitEpoch.Epoch)
							{
								dtlsEpoch = this.mRetransmitEpoch;
							}
							if (dtlsEpoch == null)
							{
								continue;
							}
							long num6 = TlsUtilities.ReadUint48(array, 5);
							if (dtlsEpoch.ReplayWindow.ShouldDiscard(num6))
							{
								continue;
							}
							ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(array, 1);
							if (!protocolVersion.IsDtls)
							{
								continue;
							}
							if (this.mReadVersion != null && !this.mReadVersion.Equals(protocolVersion))
							{
								continue;
							}
							byte[] array2 = dtlsEpoch.Cipher.DecodeCiphertext(DtlsRecordLayer.GetMacSequenceNumber(dtlsEpoch.Epoch, num6), b, array, 13, num2 - 13);
							dtlsEpoch.ReplayWindow.ReportAuthenticated(num6);
							if (array2.Length > this.mPlaintextLimit)
							{
								continue;
							}
							if (this.mReadVersion == null)
							{
								this.mReadVersion = protocolVersion;
							}
							switch (b)
							{
							case 20:
							{
								for (int i = 0; i < array2.Length; i++)
								{
									byte b2 = TlsUtilities.ReadUint8(array2, i);
									if (b2 == 1 && this.mPendingEpoch != null)
									{
										this.mReadEpoch = this.mPendingEpoch;
									}
								}
								continue;
							}
							case 21:
								if (array2.Length == 2)
								{
									byte b3 = array2[0];
									byte b4 = array2[1];
									this.mPeer.NotifyAlertReceived(b3, b4);
									if (b3 == 2)
									{
										this.Fail(b4);
										throw new TlsFatalAlert(b4);
									}
									if (b4 == 0)
									{
										this.CloseTransport();
									}
								}
								continue;
							case 22:
								if (!this.mInHandshake)
								{
									if (this.mRetransmit != null)
									{
										this.mRetransmit.ReceivedHandshakeRecord(num5, array2, 0, array2.Length);
									}
									continue;
								}
								break;
							case 23:
								if (this.mInHandshake)
								{
									continue;
								}
								break;
							case 24:
								continue;
							}
							if (!this.mInHandshake && this.mRetransmit != null)
							{
								this.mRetransmit = null;
								this.mRetransmitEpoch = null;
							}
							Array.Copy(array2, 0, buf, off, array2.Length);
							num3 = array2.Length;
							break;
						}
						default:
							continue;
						}
					}
				}
				catch (IOException ex)
				{
					throw ex;
				}
				break;
			}
			return num3;
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0009BB40 File Offset: 0x0009AB40
		public virtual void Send(byte[] buf, int off, int len)
		{
			byte b = 23;
			if (this.mInHandshake || this.mWriteEpoch == this.mRetransmitEpoch)
			{
				b = 22;
				byte b2 = TlsUtilities.ReadUint8(buf, off);
				if (b2 == 20)
				{
					DtlsEpoch dtlsEpoch = null;
					if (this.mInHandshake)
					{
						dtlsEpoch = this.mPendingEpoch;
					}
					else if (this.mWriteEpoch == this.mRetransmitEpoch)
					{
						dtlsEpoch = this.mCurrentEpoch;
					}
					if (dtlsEpoch == null)
					{
						throw new InvalidOperationException();
					}
					byte[] array = new byte[] { 1 };
					this.SendRecord(20, array, 0, array.Length);
					this.mWriteEpoch = dtlsEpoch;
				}
			}
			this.SendRecord(b, buf, off, len);
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0009BBDC File Offset: 0x0009ABDC
		public virtual void Close()
		{
			if (!this.mClosed)
			{
				if (this.mInHandshake)
				{
					this.Warn(90, "User canceled handshake");
				}
				this.CloseTransport();
			}
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0009BC10 File Offset: 0x0009AC10
		internal virtual void Fail(byte alertDescription)
		{
			if (!this.mClosed)
			{
				try
				{
					this.RaiseAlert(2, alertDescription, null, null);
				}
				catch (Exception)
				{
				}
				this.mFailed = true;
				this.CloseTransport();
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0009BC64 File Offset: 0x0009AC64
		internal virtual void Warn(byte alertDescription, string message)
		{
			this.RaiseAlert(1, alertDescription, message, null);
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0009BC7C File Offset: 0x0009AC7C
		private void CloseTransport()
		{
			if (!this.mClosed)
			{
				try
				{
					if (!this.mFailed)
					{
						this.Warn(0, null);
					}
					this.mTransport.Close();
				}
				catch (Exception)
				{
				}
				this.mClosed = true;
			}
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0009BCDC File Offset: 0x0009ACDC
		private void RaiseAlert(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
			this.mPeer.NotifyAlertRaised(alertLevel, alertDescription, message, cause);
			this.SendRecord(21, new byte[] { alertLevel, alertDescription }, 0, 2);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0009BD14 File Offset: 0x0009AD14
		private int ReceiveRecord(byte[] buf, int off, int len, int waitMillis)
		{
			if (this.mRecordQueue.Available > 0)
			{
				int num = 0;
				if (this.mRecordQueue.Available >= 13)
				{
					byte[] array = new byte[2];
					this.mRecordQueue.Read(array, 0, 2, 11);
					num = TlsUtilities.ReadUint16(array, 0);
				}
				int num2 = Math.Min(this.mRecordQueue.Available, 13 + num);
				this.mRecordQueue.RemoveData(buf, off, num2, 0);
				return num2;
			}
			int num3 = this.mTransport.Receive(buf, off, len, waitMillis);
			if (num3 >= 13)
			{
				int num4 = TlsUtilities.ReadUint16(buf, off + 11);
				int num5 = 13 + num4;
				if (num3 > num5)
				{
					this.mRecordQueue.AddData(buf, off + num5, num3 - num5);
					num3 = num5;
				}
			}
			return num3;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0009BDCC File Offset: 0x0009ADCC
		private void SendRecord(byte contentType, byte[] buf, int off, int len)
		{
			if (this.mWriteVersion == null)
			{
				return;
			}
			if (len > this.mPlaintextLimit)
			{
				throw new TlsFatalAlert(80);
			}
			if (len < 1 && contentType != 23)
			{
				throw new TlsFatalAlert(80);
			}
			int epoch = this.mWriteEpoch.Epoch;
			long num = this.mWriteEpoch.AllocateSequenceNumber();
			byte[] array = this.mWriteEpoch.Cipher.EncodePlaintext(DtlsRecordLayer.GetMacSequenceNumber(epoch, num), contentType, buf, off, len);
			byte[] array2 = new byte[array.Length + 13];
			TlsUtilities.WriteUint8(contentType, array2, 0);
			ProtocolVersion protocolVersion = this.mWriteVersion;
			TlsUtilities.WriteVersion(protocolVersion, array2, 1);
			TlsUtilities.WriteUint16(epoch, array2, 3);
			TlsUtilities.WriteUint48(num, array2, 5);
			TlsUtilities.WriteUint16(array.Length, array2, 11);
			Array.Copy(array, 0, array2, 13, array.Length);
			this.mTransport.Send(array2, 0, array2.Length);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0009BEA0 File Offset: 0x0009AEA0
		private static long GetMacSequenceNumber(int epoch, long sequence_number)
		{
			return (((long)epoch & (long)((ulong)(-1))) << 48) | sequence_number;
		}

		// Token: 0x04001290 RID: 4752
		private const int RECORD_HEADER_LENGTH = 13;

		// Token: 0x04001291 RID: 4753
		private const int MAX_FRAGMENT_LENGTH = 16384;

		// Token: 0x04001292 RID: 4754
		private const long TCP_MSL = 120000L;

		// Token: 0x04001293 RID: 4755
		private const long RETRANSMIT_TIMEOUT = 240000L;

		// Token: 0x04001294 RID: 4756
		private readonly DatagramTransport mTransport;

		// Token: 0x04001295 RID: 4757
		private readonly TlsContext mContext;

		// Token: 0x04001296 RID: 4758
		private readonly TlsPeer mPeer;

		// Token: 0x04001297 RID: 4759
		private readonly ByteQueue mRecordQueue = new ByteQueue();

		// Token: 0x04001298 RID: 4760
		private volatile bool mClosed = false;

		// Token: 0x04001299 RID: 4761
		private volatile bool mFailed = false;

		// Token: 0x0400129A RID: 4762
		private volatile ProtocolVersion mReadVersion = null;

		// Token: 0x0400129B RID: 4763
		private volatile ProtocolVersion mWriteVersion = null;

		// Token: 0x0400129C RID: 4764
		private volatile bool mInHandshake;

		// Token: 0x0400129D RID: 4765
		private volatile int mPlaintextLimit;

		// Token: 0x0400129E RID: 4766
		private DtlsEpoch mCurrentEpoch;

		// Token: 0x0400129F RID: 4767
		private DtlsEpoch mPendingEpoch;

		// Token: 0x040012A0 RID: 4768
		private DtlsEpoch mReadEpoch;

		// Token: 0x040012A1 RID: 4769
		private DtlsEpoch mWriteEpoch;

		// Token: 0x040012A2 RID: 4770
		private DtlsHandshakeRetransmit mRetransmit = null;

		// Token: 0x040012A3 RID: 4771
		private DtlsEpoch mRetransmitEpoch = null;

		// Token: 0x040012A4 RID: 4772
		private long mRetransmitExpiry = 0L;
	}
}
