using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Native;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Represents the Certificate object.
	/// </summary>
	// Token: 0x02000D38 RID: 3384
	public class PdfCertificate
	{
		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600669E RID: 26270 RVA: 0x0052D20C File Offset: 0x0052C20C
		public int Version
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
				return this.ᜎ;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x0600669F RID: 26271 RVA: 0x0052D250 File Offset: 0x0052C250
		public byte[] SerialNumber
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
				return this.ᜏ;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060066A0 RID: 26272 RVA: 0x0052D294 File Offset: 0x0052C294
		public string IssuerName
		{
			get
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
				return this.ᜐ;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060066A1 RID: 26273 RVA: 0x0052D2D8 File Offset: 0x0052C2D8
		public string SubjectName
		{
			get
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
				return this.ᜑ;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060066A2 RID: 26274 RVA: 0x0052D31C File Offset: 0x0052C31C
		public DateTime ValidTo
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
				return this.\u1714;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060066A3 RID: 26275 RVA: 0x0052D360 File Offset: 0x0052C360
		public DateTime ValidFrom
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
				return this.\u1715;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060066A4 RID: 26276 RVA: 0x0052D3A4 File Offset: 0x0052C3A4
		internal IntPtr SysCertificate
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
				return this.\u1712;
			}
		}

		// Token: 0x060066A5 RID: 26277 RVA: 0x0052D3E8 File Offset: 0x0052C3E8
		public PdfCertificate(string pfxPath, string password)
		{
			int num = 1;
			base..ctor();
			if (pfxPath == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue780ﮂ햄\ue686ﶈ\ue38a", num));
			}
			if (password == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\uf082\uf684\uf086\ue688力\ue98c", num));
			}
			this.ᜀ(pfxPath, password);
		}

		// Token: 0x060066A6 RID: 26278 RVA: 0x0052D440 File Offset: 0x0052C440
		internal PdfCertificate(IntPtr A_0)
		{
			int num = 19;
			base..ctor();
			if (A_0 == IntPtr.Zero)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf290\uf692\ue794\ue396\uf098ﶚ\uf49cﲞ삠힢삤", num));
			}
			this.ᜁ(A_0);
		}

		// Token: 0x060066A7 RID: 26279 RVA: 0x0052D488 File Offset: 0x0052C488
		public static PdfCertificate[] GetCertificates()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C6:
				num = 3;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_004B;
				}
				break;
			}
			int count;
			PdfCertificate[] array;
			int num2;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					if (count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ED;
				case 1:
					return array;
				case 2:
					array = new PdfCertificate[count];
					num2 = 0;
					num = 4;
					continue;
				case 3:
					goto IL_0095;
				case 4:
					goto IL_0095;
				case 5:
					if (num2 >= count)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_00B8;
				}
				goto IL_004B;
				IL_0095:
				num = 5;
			}
			return array;
			IL_00B8:
			List<PdfCertificate> list;
			array[num2] = list[num2];
			num2++;
			goto IL_00C6;
			IL_00ED:
			return null;
			IL_004B:
			list = new List<PdfCertificate>();
			PdfCertificate.ᜀ(StoreType.CA, list);
			PdfCertificate.ᜀ(StoreType.MY, list);
			PdfCertificate.ᜀ(StoreType.ROOT, list);
			PdfCertificate.ᜀ(StoreType.SPC, list);
			count = list.Count;
			num = 0;
			goto IL_002C;
		}

		// Token: 0x060066A8 RID: 26280 RVA: 0x0052D584 File Offset: 0x0052C584
		private static void ᜀ(StoreType A_0, List<PdfCertificate> A_1)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						IntPtr intPtr = spr\u2336.CertOpenSystemStore(IntPtr.Zero, A_0.ToString());
						IntPtr intPtr2 = spr\u2336.CertEnumCertificatesInStore(intPtr, (IntPtr)0);
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return;
							case 1:
								if (true)
								{
								}
								goto IL_008D;
							case 2:
								spr\u2336.CertCloseStore(intPtr, 0);
								num = 0;
								continue;
							case 3:
								if (intPtr != IntPtr.Zero)
								{
									num = 2;
									continue;
								}
								return;
							case 4:
								goto IL_008D;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 6:
							{
								if (!(intPtr2 != IntPtr.Zero))
								{
									num = 5;
									continue;
								}
								IntPtr intPtr3 = spr\u2336.CertDuplicateCertificateContext(intPtr2);
								PdfCertificate pdfCertificate = new PdfCertificate(intPtr3);
								A_1.Add(pdfCertificate);
								intPtr2 = spr\u2336.CertEnumCertificatesInStore(intPtr, intPtr2);
								num = 4;
								continue;
							}
							}
							break;
							IL_008D:
							num = 6;
						}
					}
					break;
				}
			}
		}

		// Token: 0x060066A9 RID: 26281 RVA: 0x0052D6AC File Offset: 0x0052C6AC
		public static PdfCertificate FindBySubject(StoreType type, string subject)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				IntPtr intPtr3;
				for (;;)
				{
					IntPtr intPtr2;
					IntPtr intPtr;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CC;
						default:
							goto IL_01E2;
						}
						break;
					case 1:
					{
						string text;
						if (subject == text)
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr2, intPtr);
						num2 = 13;
						continue;
					}
					case 2:
						goto IL_006D;
					case 3:
						if (intPtr2 != IntPtr.Zero)
						{
							num2 = 4;
							continue;
						}
						goto IL_01ED;
					case 4:
						spr\u2336.CertCloseStore(intPtr2, 0);
						num2 = 10;
						continue;
					case 5:
						num2 = 3;
						continue;
					case 6:
						goto IL_00CC;
					case 7:
						num2 = 11;
						continue;
					case 9:
						spr\u2336.CertCloseStore(intPtr2, 0);
						num2 = 0;
						continue;
					case 10:
						goto IL_0143;
					case 11:
						if (intPtr2 != IntPtr.Zero)
						{
							num2 = 9;
							continue;
						}
						goto IL_0096;
					case 12:
					{
						if (!(intPtr != IntPtr.Zero))
						{
							num2 = 5;
							continue;
						}
						intPtr3 = spr\u2336.CertDuplicateCertificateContext(intPtr);
						string text = PdfCertificate.ᜀ(PdfCertificate.ᜀ(intPtr3).ᜆ);
						num2 = 1;
						continue;
					}
					case 13:
						goto IL_0072;
					}
					if (subject == null)
					{
						num2 = 2;
						continue;
					}
					intPtr2 = spr\u2336.CertOpenSystemStore(IntPtr.Zero, type.ToString());
					intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr2, (IntPtr)0);
					num2 = 6;
					continue;
					IL_0072:
					num2 = 12;
					continue;
					IL_00CC:
					goto IL_0072;
				}
				IL_006D:
				throw new ArgumentNullException(PdfNamedAction.b("\uf585ﶇ\ue889\ue68b\ueb8d\uf38f\ue691", num));
				IL_0096:
				return new PdfCertificate(intPtr3);
				IL_0143:
				goto IL_01ED;
				IL_01E2:
				if (false)
				{
				}
				goto IL_0096;
				IL_01ED:
				return null;
			}
			}
		}

		// Token: 0x060066AA RID: 26282 RVA: 0x0052D8A8 File Offset: 0x0052C8A8
		public static PdfCertificate FindByIssuer(StoreType type, string issuer)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				IntPtr intPtr2;
				for (;;)
				{
					IntPtr intPtr;
					IntPtr intPtr3;
					switch (num2)
					{
					case 0:
					{
						if (!(intPtr != IntPtr.Zero))
						{
							num2 = 1;
							continue;
						}
						intPtr2 = spr\u2336.CertDuplicateCertificateContext(intPtr);
						string text = PdfCertificate.ᜀ(PdfCertificate.ᜀ(intPtr2).ᜃ);
						num2 = 3;
						continue;
					}
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (intPtr3 != IntPtr.Zero)
						{
							num2 = 9;
							continue;
						}
						goto IL_01ED;
					case 3:
					{
						string text;
						if (issuer == text)
						{
							num2 = 12;
							continue;
						}
						intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr3, intPtr);
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_007A;
					case 5:
						spr\u2336.CertCloseStore(intPtr3, 0);
						num2 = 7;
						continue;
					case 6:
						goto IL_0075;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D4;
						default:
							goto IL_01E2;
						}
						break;
					case 8:
						goto IL_00D4;
					case 9:
						spr\u2336.CertCloseStore(intPtr3, 0);
						num2 = 11;
						continue;
					case 10:
						if (true)
						{
						}
						break;
					case 11:
						goto IL_014B;
					case 12:
						num2 = 13;
						continue;
					case 13:
						if (intPtr3 != IntPtr.Zero)
						{
							num2 = 5;
							continue;
						}
						goto IL_009E;
					}
					if (issuer == null)
					{
						num2 = 6;
						continue;
					}
					intPtr3 = spr\u2336.CertOpenSystemStore(IntPtr.Zero, type.ToString());
					intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr3, (IntPtr)0);
					num2 = 8;
					continue;
					IL_007A:
					num2 = 0;
					continue;
					IL_00D4:
					goto IL_007A;
				}
				IL_0075:
				throw new ArgumentNullException(PdfNamedAction.b("ᙾ\uf280\uf082\uf084\ue286ﮈ", num));
				IL_009E:
				return new PdfCertificate(intPtr2);
				IL_014B:
				goto IL_01ED;
				IL_01E2:
				if (false)
				{
				}
				goto IL_009E;
				IL_01ED:
				return null;
			}
			}
		}

		// Token: 0x060066AB RID: 26283 RVA: 0x0052DAA4 File Offset: 0x0052CAA4
		public static PdfCertificate FindBySerialId(StoreType type, byte[] certId)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 12;
				IntPtr intPtr2;
				for (;;)
				{
					IntPtr intPtr;
					IntPtr intPtr3;
					switch (num2)
					{
					case 0:
					{
						if (!(intPtr != IntPtr.Zero))
						{
							num2 = 13;
							continue;
						}
						intPtr2 = spr\u2336.CertDuplicateCertificateContext(intPtr);
						sprẺ sprẺ = PdfCertificate.ᜀ(intPtr2);
						byte[] array = new byte[sprẺ.ᜁ.ᜀ];
						Marshal.Copy(sprẺ.ᜁ.ᜁ, array, 0, array.Length);
						num2 = 11;
						continue;
					}
					case 1:
						num2 = 4;
						continue;
					case 2:
						goto IL_0072;
					case 3:
						goto IL_020D;
					case 4:
						if (intPtr3 != IntPtr.Zero)
						{
							num2 = 9;
							continue;
						}
						goto IL_00A0;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (intPtr3 != IntPtr.Zero)
							{
								num2 = 6;
								continue;
							}
							goto IL_0212;
						}
						break;
					case 6:
						spr\u2336.CertCloseStore(intPtr3, 0);
						num2 = 7;
						continue;
					case 7:
						goto IL_0167;
					case 8:
						goto IL_006D;
					case 9:
						spr\u2336.CertCloseStore(intPtr3, 0);
						num2 = 3;
						continue;
					case 10:
						goto IL_0072;
					case 11:
					{
						byte[] array;
						if (PdfCertificate.ᜀ(array, certId))
						{
							num2 = 1;
							continue;
						}
						intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr3, intPtr);
						num2 = 10;
						continue;
					}
					case 13:
						num2 = 5;
						continue;
					}
					if (certId == null)
					{
						num2 = 8;
						continue;
					}
					intPtr3 = spr\u2336.CertOpenSystemStore(IntPtr.Zero, type.ToString());
					intPtr = spr\u2336.CertEnumCertificatesInStore(intPtr3, (IntPtr)0);
					if (true)
					{
					}
					num2 = 2;
					continue;
					IL_0072:
					num2 = 0;
				}
				IL_006D:
				throw new ArgumentNullException(PdfNamedAction.b("\ue082\ue084\uf586ﶈ슊\ue98c", num));
				IL_00A0:
				return new PdfCertificate(intPtr2);
				IL_0167:
				goto IL_0212;
				IL_020D:
				goto IL_00A0;
				IL_0212:
				return null;
			}
			}
		}

		// Token: 0x060066AC RID: 26284 RVA: 0x0052DCC4 File Offset: 0x0052CCC4
		private void ᜀ(string A_0, string A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				for (;;)
				{
					IntPtr intPtr = IntPtr.Zero;
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01DA;
						case 1:
						{
							IntPtr intPtr2;
							if (!(intPtr2 != IntPtr.Zero))
							{
								num2 = 6;
								continue;
							}
							IntPtr intPtr3 = spr\u2336.CertDuplicateCertificateContext(intPtr2);
							this.ᜁ(intPtr3);
							intPtr2 = spr\u2336.CertEnumCertificatesInStore(intPtr, intPtr2);
							num2 = 3;
							continue;
						}
						case 2:
						{
							spr\u22F1 spr_u22F;
							if (!spr\u2336.PFXIsPFXBlob(ref spr_u22F))
							{
								num2 = 10;
								continue;
							}
							intPtr = spr\u2336.PFXImportCertStore(ref spr_u22F, A_1, 4096U);
							num2 = 7;
							continue;
						}
						case 3:
							goto IL_0083;
						case 4:
							goto IL_0083;
						case 5:
							goto IL_0212;
						case 6:
							if (true)
							{
							}
							num2 = 12;
							continue;
						case 7:
						{
							if (intPtr == IntPtr.Zero)
							{
								num2 = 5;
								continue;
							}
							spr\u22F1 spr_u22F;
							Marshal.FreeHGlobal(spr_u22F.ᜁ);
							IntPtr intPtr2 = spr\u2336.CertEnumCertificatesInStore(intPtr, (IntPtr)0);
							num2 = 4;
							continue;
						}
						case 8:
							goto IL_0074;
						case 9:
						{
							if (!File.Exists(A_0))
							{
								num2 = 8;
								continue;
							}
							byte[] array = PdfCertificate.ᜀ(A_0);
							spr\u22F1 spr_u22F = default(spr\u22F1);
							spr_u22F.ᜀ = array.Length;
							spr_u22F.ᜁ = Marshal.AllocHGlobal(array.Length);
							Marshal.Copy(array, 0, spr_u22F.ᜁ, array.Length);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						}
						case 10:
							goto IL_0157;
						case 11:
							spr\u2336.CertCloseStore(intPtr, 0);
							num2 = 0;
							continue;
						case 12:
							if (intPtr != IntPtr.Zero)
							{
								num2 = 11;
								continue;
							}
							return;
						}
						break;
						IL_0083:
						num2 = 1;
					}
				}
				IL_0074:
				throw new PdfException(PdfNamedAction.b("쎄\uee86\ue588\uee8a권\ue68e\ue290뎒ﮔ\uf896\ued98뮚ﮜ\uf09e풠춢솤", num));
				IL_0157:
				throw new ArgumentException(PdfNamedAction.b("쎄\uee86\ue588\uee8a권\ue78e\uf090\ue092떔\ue096\ueb98\uf49a\uf39c\uf89e膠얢쪤햦쒨쪪\ud9ac", num));
				IL_01DA:
				return;
				IL_0212:
				string message = new Win32Exception(Marshal.GetLastWin32Error()).Message;
				throw new ArgumentException(message);
			}
			}
		}

		// Token: 0x060066AD RID: 26285 RVA: 0x0052DF10 File Offset: 0x0052CF10
		private void ᜁ(IntPtr A_0)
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
			this.\u1712 = A_0;
			IntPtr intPtr = ((spr\u20D9)Marshal.PtrToStructure(A_0, typeof(spr\u20D9))).ᜃ;
			sprẺ sprẺ = (sprẺ)Marshal.PtrToStructure(intPtr, typeof(sprẺ));
			this.ᜎ = sprẺ.ᜀ;
			this.ᜏ = new byte[sprẺ.ᜁ.ᜀ];
			Marshal.Copy(sprẺ.ᜁ.ᜁ, this.ᜏ, 0, this.ᜏ.Length);
			string text = sprẺ.ᜂ.ᜀ;
			this.ᜐ = PdfCertificate.ᜀ(sprẺ.ᜃ);
			this.ᜑ = PdfCertificate.ᜀ(sprẺ.ᜆ);
			this.\u1715 = this.ᜀ(sprẺ.ᜄ);
			this.\u1714 = this.ᜀ(sprẺ.ᜅ);
			this.ᜍ = default(spr\u21F1);
			this.ᜍ.ᜀ = (uint)Marshal.SizeOf(typeof(spr\u21F1));
			this.ᜍ.ᜁ = 65537U;
			this.ᜍ.ᜂ = this.\u1712;
			this.ᜍ.ᜃ.ᜀ = text;
			this.ᜍ.ᜃ.ᜁ.ᜀ = 0;
			this.ᜍ.ᜄ = new IntPtr(0);
			this.ᜍ.ᜅ = 1U;
			this.ᜍ.ᜆ = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(IntPtr)));
			Marshal.StructureToPtr(this.\u1712, this.ᜍ.ᜆ, true);
			this.ᜍ.ᜇ = 0U;
			this.ᜍ.ᜈ = new IntPtr(0);
			this.ᜍ.ᜉ = 0U;
			this.ᜍ.ᜊ = new IntPtr(0);
			this.ᜍ.ᜋ = 0U;
			this.ᜍ.ᜌ = new IntPtr(0);
			this.ᜍ.ᜍ = 0U;
			this.ᜍ.ᜎ = 0U;
		}

		// Token: 0x060066AE RID: 26286 RVA: 0x0052E158 File Offset: 0x0052D158
		internal uint ᜁ()
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
						{
							bool flag;
							if (flag)
							{
								num = 2;
								continue;
							}
							goto IL_019A;
						}
						case 2:
							goto IL_0195;
						case 3:
						{
							string currentDirectory = Environment.CurrentDirectory;
							byte[] bytes = Encoding.UTF8.GetBytes(currentDirectory);
							int[] array = new int[] { bytes.Length };
							IntPtr intPtr = Marshal.AllocCoTaskMem(bytes.Length);
							Marshal.Copy(bytes, 0, intPtr, bytes.Length);
							IntPtr[] array2 = new IntPtr[] { intPtr };
							bool flag = !spr\u2336.CryptSignMessage(ref this.ᜍ, true, 1U, array2, array, IntPtr.Zero, ref this.\u1713);
							num = 0;
							continue;
						}
						}
						if (true)
						{
						}
						if (this.\u1713 != 0U)
						{
							goto IL_019A;
						}
						break;
					}
					num = 3;
				}
				IL_0195:
				uint lastError = spr\u222E.GetLastError();
				IntPtr intPtr2 = Marshal.AllocHGlobal(4);
				uint num2 = spr\u222E.FormatMessage(FormatMessageFlags.AllocateBuffer | FormatMessageFlags.FromSystem, (IntPtr)0, lastError, 0U, intPtr2, 4U, (IntPtr)0);
				byte[] array3 = new byte[4];
				Marshal.Copy(intPtr2, array3, 0, 4);
				int num3 = BitConverter.ToInt32(array3, 0);
				Marshal.FreeHGlobal(intPtr2);
				intPtr2 = new IntPtr(num3);
				array3 = new byte[num2];
				Marshal.Copy(intPtr2, array3, 0, (int)num2);
				Marshal.FreeHGlobal(intPtr2);
				string @string = Encoding.UTF8.GetString(array3);
				throw new Exception(@string);
				IL_019A:
				return this.\u1713;
			}
			}
		}

		// Token: 0x060066AF RID: 26287 RVA: 0x0052E308 File Offset: 0x0052D308
		internal byte[] ᜀ(byte[][] A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 1;
				int num4;
				IntPtr[] array2;
				int[] array3;
				uint num5;
				byte[] array4;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_005F;
					case 2:
					{
						if (num3 >= num4)
						{
							num2 = 4;
							continue;
						}
						byte[] array = A_0[num3];
						IntPtr intPtr = Marshal.AllocCoTaskMem(array.Length);
						Marshal.Copy(array, 0, intPtr, array.Length);
						array2[num3] = intPtr;
						array3[num3] = array.Length;
						num3++;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_010F;
					case 4:
						goto IL_012F;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AC;
						default:
							if (false)
							{
							}
							goto IL_010F;
						}
						break;
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					IL_00AC:
					num5 = this.ᜁ();
					num4 = A_0.Length;
					array4 = new byte[num5];
					array2 = new IntPtr[num4];
					array3 = new int[num4];
					num3 = 0;
					num2 = 5;
					continue;
					IL_010F:
					num2 = 2;
				}
				IL_005F:
				throw new ArgumentNullException(PdfNamedAction.b("\ue580\ue282\uf184\ue686쮈\ue78a\ue28c\uec8e敖\ue092", num));
				IL_012F:
				IntPtr intPtr2 = Marshal.AllocCoTaskMem((int)num5);
				spr\u2336.CryptSignMessage(ref this.ᜍ, true, (uint)num4, array2, array3, intPtr2, ref num5);
				Marshal.Copy(intPtr2, array4, 0, array4.Length);
				return array4;
			}
			}
		}

		// Token: 0x060066B0 RID: 26288 RVA: 0x0052E470 File Offset: 0x0052D470
		private static byte[] ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						FileStream fileStream;
						switch (num)
						{
						case 0:
							try
							{
								int num2 = (int)fileStream.Length;
								byte[] array = new byte[num2];
								fileStream.Seek(0L, SeekOrigin.Begin);
								fileStream.Read(array, 0, num2);
								return array;
							}
							finally
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_00CA;
									case 2:
										((IDisposable)fileStream).Dispose();
										num = 0;
										continue;
									}
									if (fileStream == null)
									{
										break;
									}
									num = 2;
								}
								IL_00CA:;
							}
							goto IL_00CD;
						case 2:
							goto IL_0063;
						}
						if (!File.Exists(A_0))
						{
							num = 2;
							continue;
						}
						IL_00CD:
						fileStream = File.OpenRead(A_0);
						break;
					}
					}
					if (true)
					{
					}
					num = 0;
				}
				IL_0063:
				return null;
			}
			}
		}

		// Token: 0x060066B1 RID: 26289 RVA: 0x0052E580 File Offset: 0x0052D580
		private DateTime ᜀ(sprᲒ A_0)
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
			sprᰢ sprᰢ = default(sprᰢ);
			IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(IntPtr)));
			Marshal.StructureToPtr(A_0, intPtr, true);
			spr\u222E.FileTimeToSystemTime(intPtr, ref sprᰢ);
			DateTime dateTime = new DateTime((int)sprᰢ.ᜀ, (int)sprᰢ.ᜁ, (int)sprᰢ.ᜃ, (int)sprᰢ.ᜄ, (int)sprᰢ.ᜅ, (int)sprᰢ.ᜆ, (int)sprᰢ.ᜇ);
			return dateTime;
		}

		// Token: 0x060066B2 RID: 26290 RVA: 0x0052E628 File Offset: 0x0052D628
		private static string ᜀ(spr\u216A A_0)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IntPtr intPtr = IntPtr.Zero;
					int num2 = 0;
					spr\u2336.CryptDecodeObject(65537U, 7U, A_0.ᜁ, A_0.ᜀ, 0U, intPtr, ref num2);
					intPtr = Marshal.AllocHGlobal(num2);
					spr\u2336.CryptDecodeObject(65537U, 7U, A_0.ᜁ, A_0.ᜀ, 0U, intPtr, ref num2);
					sprភ sprភ = (sprភ)Marshal.PtrToStructure(intPtr, typeof(sprភ));
					string empty = string.Empty;
					intPtr = sprភ.ᜁ;
					spr\u173B spr_u173B = default(spr\u173B);
					int num3 = 0;
					int num4 = 11;
					for (;;)
					{
						byte[] array;
						switch (num4)
						{
						case 0:
							num4 = 15;
							continue;
						case 1:
							if (array.Length == 0)
							{
								num4 = 8;
								continue;
							}
							text = null;
							Marshal.Copy(spr_u173B.ᜂ.ᜁ, array, 0, array.Length);
							num4 = 7;
							continue;
						case 2:
							if (spr_u173B.ᜁ != 12)
							{
								num4 = 17;
								continue;
							}
							goto IL_0276;
						case 3:
							if (spr_u173B.ᜁ == 5)
							{
								num4 = 12;
								continue;
							}
							goto IL_024E;
						case 4:
							if (spr_u173B.ᜁ == 13)
							{
								num4 = 9;
								continue;
							}
							goto IL_0327;
						case 5:
							if (PdfNamedAction.b("뮈ꖊ뢌ꆎꖐ붒Ꚕ", num) != empty)
							{
								num4 = 0;
								continue;
							}
							goto IL_02EE;
						case 6:
							goto IL_0112;
						case 7:
							if (spr_u173B.ᜁ == 4)
							{
								goto IL_00F3;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_024E;
							default:
								if (false)
								{
								}
								num4 = 13;
								continue;
							}
							break;
						case 8:
							goto IL_0322;
						case 9:
							goto IL_0276;
						case 10:
							goto IL_02EE;
						case 11:
							goto IL_017F;
						case 12:
							goto IL_00F3;
						case 13:
							num4 = 3;
							continue;
						case 14:
							goto IL_017F;
						case 15:
						{
							if (sprភ.ᜀ == num3)
							{
								num4 = 10;
								continue;
							}
							sprᶎ sprᶎ = (sprᶎ)Marshal.PtrToStructure(intPtr, typeof(sprᶎ));
							spr_u173B = (spr\u173B)Marshal.PtrToStructure(sprᶎ.ᜁ, typeof(spr\u173B));
							empty = spr_u173B.ᜀ;
							intPtr = new IntPtr(intPtr.ToInt32() + Marshal.SizeOf(sprᶎ));
							num3++;
							num4 = 14;
							continue;
						}
						case 16:
							goto IL_0295;
						case 17:
							num4 = 4;
							continue;
						}
						break;
						IL_00F3:
						text = new string(Encoding.UTF8.GetChars(array));
						num4 = 6;
						continue;
						IL_017F:
						num4 = 5;
						continue;
						IL_024E:
						num4 = 2;
						continue;
						IL_0276:
						text = Encoding.Unicode.GetString(array, 0, array.Length);
						num4 = 16;
						continue;
						IL_02EE:
						array = new byte[spr_u173B.ᜂ.ᜀ];
						num4 = 1;
					}
				}
				IL_0112:
				IL_0295:
				goto IL_0327;
				IL_0322:
				return null;
				IL_0327:
				if (true)
				{
				}
				return text;
			}
			}
		}

		// Token: 0x060066B3 RID: 26291 RVA: 0x0052E968 File Offset: 0x0052D968
		private static sprẺ ᜀ(IntPtr A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return (sprẺ)Marshal.PtrToStructure(((spr\u20D9)Marshal.PtrToStructure(A_0, typeof(spr\u20D9))).ᜃ, typeof(sprẺ));
		}

		// Token: 0x060066B4 RID: 26292 RVA: 0x0052E9D8 File Offset: 0x0052D9D8
		private static bool ᜀ(byte[] A_0, byte[] A_1)
		{
			int num = 4;
			int num2 = 12;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B7;
				case 1:
				{
					int num3;
					if (num3 >= A_0.Length)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 2:
					goto IL_010C;
				case 3:
					goto IL_0064;
				case 4:
				{
					if (true)
					{
					}
					int num3;
					if (A_0[num3] != A_1[num3])
					{
						num2 = 8;
						continue;
					}
					num3++;
					num2 = 2;
					continue;
				}
				case 5:
					if (flag)
					{
						num2 = 7;
						continue;
					}
					return flag;
				case 6:
					goto IL_010C;
				case 7:
					for (;;)
					{
						int num3 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0081;
						}
					}
					IL_0081:
					if (false)
					{
					}
					num2 = 6;
					continue;
				case 8:
					flag = false;
					num2 = 3;
					continue;
				case 9:
					goto IL_0058;
				case 10:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					flag = A_0.Length == A_1.Length;
					num2 = 5;
					continue;
				case 11:
					return flag;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
				IL_010C:
				num2 = 1;
			}
			IL_0058:
			throw new ArgumentNullException(PdfNamedAction.b("\ue381\uf683\uf485릇", num));
			IL_0064:
			return flag;
			IL_00B7:
			throw new ArgumentNullException(PdfNamedAction.b("\ue381\uf683\uf485몇", num));
		}

		// Token: 0x04004D37 RID: 19767
		private const uint ᜀ = 4096U;

		// Token: 0x04004D38 RID: 19768
		private const uint ᜁ = 65536U;

		// Token: 0x04004D39 RID: 19769
		private const uint ᜂ = 131072U;

		// Token: 0x04004D3A RID: 19770
		private const uint ᜃ = 32768U;

		// Token: 0x04004D3B RID: 19771
		private const uint ᜄ = 16384U;

		// Token: 0x04004D3C RID: 19772
		private const uint ᜅ = 1U;

		// Token: 0x04004D3D RID: 19773
		private const uint ᜆ = 65536U;

		// Token: 0x04004D3E RID: 19774
		private const string ᜇ = "MY";

		// Token: 0x04004D3F RID: 19775
		private int \u25D8\u0098\u009D\u0097;

		// Token: 0x04004D40 RID: 19776
		private const string ᜈ = "System";

		// Token: 0x04004D41 RID: 19777
		private const uint ᜉ = 65537U;

		// Token: 0x04004D42 RID: 19778
		private long[] \u2593\u008D\u0091\u007F;

		// Token: 0x04004D43 RID: 19779
		private const uint ᜊ = 114688U;

		// Token: 0x04004D44 RID: 19780
		private bool \u2460\u009D\u009F\u0091;

		// Token: 0x04004D45 RID: 19781
		private const int ᜋ = 7;

		// Token: 0x04004D46 RID: 19782
		private const string ᜌ = "2.5.4.3";

		// Token: 0x04004D47 RID: 19783
		private spr\u21F1 ᜍ;

		// Token: 0x04004D48 RID: 19784
		private int ᜎ;

		// Token: 0x04004D49 RID: 19785
		private byte[] ᜏ;

		// Token: 0x04004D4A RID: 19786
		private string ᜐ;

		// Token: 0x04004D4B RID: 19787
		private string ᜑ;

		// Token: 0x04004D4C RID: 19788
		private IntPtr \u1712;

		// Token: 0x04004D4D RID: 19789
		private uint \u1713;

		// Token: 0x04004D4E RID: 19790
		private DateTime \u1714;

		// Token: 0x04004D4F RID: 19791
		private DateTime \u1715;
	}
}
