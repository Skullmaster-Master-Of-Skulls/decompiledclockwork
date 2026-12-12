using System;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CFA RID: 3322
	public class ThreadPool
	{
		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060064BD RID: 25789 RVA: 0x005040F0 File Offset: 0x005030F0
		public virtual int Size
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ.Length;
			}
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x00504134 File Offset: 0x00503134
		public ThreadPool(int size, int priority, string name)
		{
			int num = 2;
			base..ctor();
			if (size <= 0)
			{
				throw new ArgumentException(PdfNamedAction.b("큿\ued81\ueb83\uea85ꢇ\ue789曆ﶍ\ue48f늑\uf693\uf395뢗\uf599瀞뺝킟춡힣쾥\udca7쎩\udaab쮭邯솱\uddb3첵\uddb7", num));
			}
			if (priority < 0)
			{
				this.ᜃ = (int)spr\u238D.ᜇ.ᜀ().ᜂ();
			}
			else
			{
				this.ᜃ = ((priority < 4) ? priority : 4);
			}
			if (name == null)
			{
				this.ᜂ = PdfNamedAction.b("셿\uec81\ueb83\ue885\uf187\ue789\ue38bﮍ\ue38f늑삓ﺕ\uea97ﾙﶛ瞧\uf09f춡쮣쪥", num);
			}
			else
			{
				this.ᜂ = name;
			}
			this.ᜀ = new ThreadPool.ᜀ[size];
			this.ᜁ = 0;
			for (int i = 0; i < size; i++)
			{
				ThreadPool.ᜀ ᜀ = new ThreadPool.ᜀ(this, i, this.ᜂ + PdfNamedAction.b("굿", num) + i);
				ᜀ.ᜉ();
			}
		}

		// Token: 0x060064BF RID: 25791 RVA: 0x0050421C File Offset: 0x0050321C
		public virtual bool runTarget(IThreadRunnable t, object l)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.runTarget(t, l, false, false);
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x00504264 File Offset: 0x00503264
		public virtual bool runTarget(IThreadRunnable t, object l, bool async)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.runTarget(t, l, async, false);
		}

		// Token: 0x060064C1 RID: 25793 RVA: 0x005042AC File Offset: 0x005032AC
		public virtual bool runTarget(IThreadRunnable t, object l, bool async, bool notifyAll)
		{
			ThreadPool.ᜀ ᜀ;
			for (;;)
			{
				ᜀ = this.ᜀ(async);
				if (ᜀ == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0025;
				}
			}
			return false;
			IL_0025:
			if (true)
			{
			}
			if (false)
			{
			}
			ᜀ.ᜀ(t, l, notifyAll);
			return true;
		}

		// Token: 0x060064C2 RID: 25794 RVA: 0x00504304 File Offset: 0x00503304
		public virtual void checkTargetErrors()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0032;
				case 1:
					goto IL_0057;
				case 2:
					if (this.ᜅ != null)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_008A;
					}
					break;
				}
				IL_0020:
				if (this.ᜄ != null)
				{
					num = 0;
					continue;
				}
				num = 2;
				continue;
				goto IL_0020;
			}
			IL_0032:
			throw this.ᜄ;
			IL_0057:
			if (true)
			{
			}
			throw this.ᜅ;
			IL_008A:
			if (false)
			{
			}
		}

		// Token: 0x060064C3 RID: 25795 RVA: 0x005043A4 File Offset: 0x005033A4
		public virtual void clearTargetErrors()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜄ = null;
			this.ᜅ = null;
		}

		// Token: 0x060064C4 RID: 25796 RVA: 0x005043F4 File Offset: 0x005033F4
		private void ᜀ(ThreadPool.ᜀ A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				lock (this.ᜀ)
				{
					for (;;)
					{
						this.ᜀ[this.ᜁ] = A_0;
						this.ᜁ++;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_009F;
							case 1:
								Monitor.Pulse(this.ᜀ);
								num = 2;
								continue;
							case 2:
								goto IL_0097;
							case 3:
								if (this.ᜁ == 1)
								{
									num = 1;
									continue;
								}
								goto IL_0097;
							}
							break;
							IL_0097:
							num = 0;
						}
					}
					IL_009F:;
				}
				break;
			}
		}

		// Token: 0x060064C5 RID: 25797 RVA: 0x005044C4 File Offset: 0x005034C4
		private ThreadPool.ᜀ ᜀ(bool A_0)
		{
			ThreadPool.ᜀ ᜀ;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				lock (this.ᜀ)
				{
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F4;
						case 1:
							goto IL_00CD;
						case 2:
							if (this.ᜁ != 0)
							{
								num = 1;
								continue;
							}
							try
							{
								Monitor.Wait(this.ᜀ);
								goto IL_0086;
							}
							catch (ThreadInterruptedException)
							{
								return null;
							}
							goto IL_00CD;
						case 3:
							if (true)
							{
							}
							num = 6;
							continue;
						case 4:
							ᜀ = null;
							num = 5;
							continue;
						case 5:
							goto IL_0084;
						case 6:
							if (this.ᜁ == 0)
							{
								num = 4;
								continue;
							}
							goto IL_00CD;
						}
						if (A_0)
						{
							num = 3;
							continue;
						}
						IL_0086:
						num = 2;
						continue;
						IL_00CD:
						this.ᜁ--;
						ᜀ = this.ᜀ[this.ᜁ];
						num = 0;
					}
					IL_0084:
					IL_00F4:;
				}
				break;
			}
			return ᜀ;
		}

		// Token: 0x04004AE1 RID: 19169
		public const string CONCURRENCY_PROP_NAME = "jj2000.j2k.util.ThreadPool.concurrency";

		// Token: 0x04004AE2 RID: 19170
		private ThreadPool.ᜀ[] ᜀ;

		// Token: 0x04004AE3 RID: 19171
		private int ᜁ;

		// Token: 0x04004AE4 RID: 19172
		private string ᜂ;

		// Token: 0x04004AE5 RID: 19173
		private int ᜃ;

		// Token: 0x04004AE6 RID: 19174
		private volatile ApplicationException ᜄ;

		// Token: 0x04004AE7 RID: 19175
		private volatile SystemException ᜅ;

		// Token: 0x02000CFB RID: 3323
		internal class ᜀ : spr\u238D.ᜇ
		{
			// Token: 0x060064C6 RID: 25798 RVA: 0x005045EC File Offset: 0x005035EC
			private void ᜀ(ThreadPool A_0)
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = A_0;
			}

			// Token: 0x060064C7 RID: 25799 RVA: 0x00504630 File Offset: 0x00503630
			public ThreadPool ᜀ()
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}

			// Token: 0x060064C8 RID: 25800 RVA: 0x00504674 File Offset: 0x00503674
			public ᜀ(ThreadPool A_0, int A_1, string A_2)
				: base(A_2)
			{
				this.ᜀ(A_0);
				base.ᜀ(true);
				base.ᜀ((ThreadPriority)this.ᜀ().ᜃ);
			}

			// Token: 0x060064C9 RID: 25801 RVA: 0x005046A8 File Offset: 0x005036A8
			public override void ᜁ()
			{
				int num = 5;
				if (true)
				{
				}
				switch (0)
				{
				default:
					this.ᜀ().ᜀ(this);
					lock (this)
					{
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (this.ᜂ != null)
								{
									num2 = 4;
									continue;
								}
								break;
							case 2:
								goto IL_013D;
							case 3:
								if (this.ᜁ != null)
								{
									num2 = 2;
									continue;
								}
								try
								{
									Monitor.Wait(this);
								}
								catch (ThreadInterruptedException)
								{
								}
								break;
							case 4:
							{
								object obj;
								Monitor.Enter(obj = this.ᜂ);
								num2 = 5;
								continue;
							}
							case 5:
								try
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_0106:
										num2 = 2;
										break;
									default:
										if (false)
										{
										}
										num2 = 4;
										break;
									}
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_0127;
										case 1:
											goto IL_0130;
										case 2:
											goto IL_0127;
										case 3:
											goto IL_00F9;
										}
										if (this.ᜃ)
										{
											num2 = 3;
											continue;
										}
										Monitor.Pulse(this.ᜂ);
										num2 = 0;
										continue;
										IL_0127:
										num2 = 1;
									}
									IL_00F9:
									Monitor.PulseAll(this.ᜂ);
									goto IL_0106;
									IL_0130:
									break;
								}
								finally
								{
									object obj;
									Monitor.Exit(obj);
								}
								goto Block_4;
							}
							IL_006B:
							num2 = 3;
							continue;
							goto IL_006B;
							Block_4:
							try
							{
								IL_013D:
								this.ᜁ.Run();
							}
							catch (ThreadAbortException ex)
							{
								FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("힂\ued84\uf586\uec88\uea8a\ue98cꆎ\ue290\ue792杖\ue796놘늚붜ﲞ삠쾢즤슦춨讪슬솮醰튲閴\ue3b6톸즺\ud8bc\udebeꗀ鏂\uaac4\ua8c6ꗈ\uebca만\ua7ceꏐ뛒듔돖律듚꿜\uffde뗠询韤苦裨迪ꧬ諮郰蟲鷴ퟶ跸鏺迼郾瘀洂⬄✆崈挊搌簎ㄐ稒昔㜖紘縚洜洞䐠䀢䐤匦䰨伪\u032c༮細尲嘴尶ᐸ为䴼Ἶⱀ⩂≄⽆㵈歊≌ⱎ㉐♒❔祖", num));
								throw ex;
							}
							catch (ApplicationException ex2)
							{
								this.ᜀ().ᜄ = ex2;
							}
							catch (SystemException ex3)
							{
								this.ᜀ().ᜅ = ex3;
							}
							catch (Exception)
							{
								this.ᜀ().ᜅ = new SystemException(PdfNamedAction.b("횂\ueb84\ue486\ue188\uee8a\uee8c\ue48e\uf490\uf792떔\uf296\ue198\uf89a\uf89c\uef9e햠쪢쪤즦覨\udfaa얬\uddae\udeb0쒲\udbb4鞶\udbb8슺鶼쮾ꃀ뇂ꋄꋆ뷈\uecca뻌\uefceꏐꛒ믔ￖ\uf0d8ﯚ냜뫞闠询諤菦짨苪菬쿮臰鳲髴鯶\ud9f8", num) + this.ᜀ().ᜂ + PdfNamedAction.b("궂", num));
							}
							this.ᜀ().ᜀ(this);
							this.ᜁ = null;
							num2 = 0;
						}
					}
					break;
				}
			}

			// Token: 0x060064CA RID: 25802 RVA: 0x00504980 File Offset: 0x00503980
			internal virtual void ᜀ(IThreadRunnable A_0, object A_1, bool A_2)
			{
				for (;;)
				{
					lock (this)
					{
						this.ᜁ = A_0;
						this.ᜂ = A_1;
						this.ᜃ = A_2;
						Monitor.Pulse(this);
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				if (true)
				{
				}
				if (false)
				{
				}
			}

			// Token: 0x04004AE8 RID: 19176
			private new ThreadPool ᜀ;

			// Token: 0x04004AE9 RID: 19177
			private new IThreadRunnable ᜁ;

			// Token: 0x04004AEA RID: 19178
			private object ᜂ;

			// Token: 0x04004AEB RID: 19179
			private bool ᜃ;
		}
	}
}
