using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using Spire.Pdf.Actions;

namespace Spire.Pdf.HtmlConverter.Qt
{
	// Token: 0x02000CE7 RID: 3303
	internal class Proxy
	{
		// Token: 0x06006443 RID: 25667
		[DllImport("kernel32.dll")]
		private static extern bool SetDllDirectory(string path);

		// Token: 0x06006444 RID: 25668
		[DllImport("kernel32.dll")]
		private static extern IntPtr LoadLibrary(string path);

		// Token: 0x06006445 RID: 25669
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetProcAddress(IntPtr lib, string funcName);

		// Token: 0x06006446 RID: 25670
		[DllImport("kernel32.dll")]
		private static extern bool FreeLibrary(IntPtr lib);

		// Token: 0x06006447 RID: 25671
		[DllImport("kernel32.dll")]
		private static extern int GetLastError();

		// Token: 0x06006448 RID: 25672 RVA: 0x004FDAE8 File Offset: 0x004FCAE8
		static Proxy()
		{
			int num = 7;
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
				Proxy.hasProvider = false;
				try
				{
					Proxy.instance = new Proxy();
					Proxy.instance.Init();
					Proxy.hasProvider = true;
				}
				catch (Exception ex)
				{
					DebugLog.Print(PdfNamedAction.b("첄\ue986\ue088ﾊ권잎얐\ude92\ud994풖\uf698\uf59a\ueb9c爵펠힢袤\uf6a6\udda8讪쮬캮\ud8b0\udfb2킴펶鞸", num));
					DebugLog.Indent();
					DebugLog.WriteLine(ex);
					DebugLog.Unindent();
					Proxy.hasProvider = false;
				}
				break;
			}
		}

		// Token: 0x06006449 RID: 25673 RVA: 0x004FDB8C File Offset: 0x004FCB8C
		private Proxy()
		{
			int num = 16;
			this.pLogInfoMethod = IntPtr.Zero;
			this.hLib = IntPtr.Zero;
			base..ctor();
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				this.dllPath = httpContext.Server.MapPath(PdfNamedAction.b("\uf08d뾏\uf091ﶓ\uf895랗\uea99\uf09b\ueb9d잟쮡쪣향", num));
				return;
			}
			string directoryName = new FileInfo(Assembly.GetExecutingAssembly().Location).DirectoryName;
			this.dllPath = Path.Combine(directoryName, PdfNamedAction.b("ﺍﲏ\ue791\uf393ﾕ\uf697\ue999", num));
		}

		// Token: 0x0600644A RID: 25674 RVA: 0x004FDC18 File Offset: 0x004FCC18
		private Proxy(string dllPath)
		{
			this.pLogInfoMethod = IntPtr.Zero;
			this.hLib = IntPtr.Zero;
			base..ctor();
			this.dllPath = dllPath;
		}

		// Token: 0x0600644B RID: 25675 RVA: 0x004FDC48 File Offset: 0x004FCC48
		private void Init()
		{
			int num = 12;
			switch (0)
			{
			default:
			{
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
						if (true)
						{
						}
						bool flag = Proxy.SetDllDirectory(this.dllPath);
						DebugLog.Print(PdfNamedAction.b("\ud989\ue98b揄풏ﺑ\uf893튕\uf197\ue899鍊ﶝ풟춡횣\udfa5銧誩\ud7ab麭춯銱馳隵쎷讹솻", num), new object[] { this.dllPath, flag });
						this.hLib = Proxy.LoadLibrary(PdfNamedAction.b("슉\ud88b쎍\udc8f톑ﮓ\uf895\uee97ﾙ\uee9b\uea9d얟킡誣슥쒧용", num));
						break;
					}
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (this.hLib == IntPtr.Zero)
							{
								num2 = 2;
								continue;
							}
							DebugLog.Print(PdfNamedAction.b("욉\ue38b\uef8d\uf48f늑\udc93슕햗횙\udf9b\uf19d캟풡솣풥\udca7쾩\udeab肭풯\udeb1\ud8b3貵颷솹費쎽", num), new object[] { this.hLib });
							Proxy.CheckConverterDelegate checkConverterDelegate = (Proxy.CheckConverterDelegate)this.GetMethod<Proxy.CheckConverterDelegate>();
							num2 = 3;
							continue;
						}
						case 1:
							this.ConvertToHTMLMethod = (Proxy.ConvertToHTMLDelegate)this.GetMethod<Proxy.ConvertToHTMLDelegate>();
							num2 = 4;
							continue;
						case 2:
							goto IL_00E2;
						case 3:
						{
							Proxy.CheckConverterDelegate checkConverterDelegate;
							if (checkConverterDelegate())
							{
								num2 = 1;
								continue;
							}
							goto IL_0193;
						}
						case 4:
							goto IL_0101;
						}
						break;
					}
				}
				IL_00E2:
				int lastError = Proxy.GetLastError();
				DebugLog.Print(PdfNamedAction.b("첉\ued8b\ue78dﲏ\uf791\uf093뚕풗\uf599ﶛ瞧肟\ueaa1\uf0a3\ueba5\ue4a7\ue9a9쎫삭욯ힱ욳습\uddb7좹銻\udabd겿껁ﻃ\ue6c5돇韛뇋", num), new object[] { lastError });
				throw new Exception();
				IL_0101:
				IL_0193:
				Proxy.LogInfoDelegate logInfoDelegate = new Proxy.LogInfoDelegate(DebugLog.CLogInfo);
				this.pLogInfoMethod = Marshal.GetFunctionPointerForDelegate(logInfoDelegate);
				return;
			}
			}
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x004FDE04 File Offset: 0x004FCE04
		protected override void Finalize()
		{
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.Dispose();
			}
			finally
			{
				base.Finalize();
			}
			if (true)
			{
			}
		}

		// Token: 0x0600644D RID: 25677 RVA: 0x004FDE60 File Offset: 0x004FCE60
		private void Dispose()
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
		}

		// Token: 0x0600644E RID: 25678 RVA: 0x004FDE9C File Offset: 0x004FCE9C
		private Delegate GetMethod<T>()
		{
			int num = 0;
			Type typeFromHandle;
			string text;
			for (;;)
			{
				typeFromHandle = typeof(T);
				text = typeFromHandle.Name;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text.EndsWith(PdfNamedAction.b("㩽\ue57f\uee81\ue183\ue185\ue987ﺉ\ue98b", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_0079;
					case 1:
						text = text.Substring(0, text.Length - 8);
						num2 = 2;
						continue;
					case 2:
						if (true)
						{
						}
						goto IL_0079;
					}
					break;
					IL_0079:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0099;
					}
				}
			}
			IL_0099:
			if (false)
			{
			}
			IntPtr procAddress = Proxy.GetProcAddress(this.hLib, text);
			return Marshal.GetDelegateForFunctionPointer(procAddress, typeFromHandle);
		}

		// Token: 0x0600644F RID: 25679 RVA: 0x004FDF5C File Offset: 0x004FCF5C
		internal static bool HasProvider()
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
			return Proxy.hasProvider;
		}

		// Token: 0x06006450 RID: 25680 RVA: 0x004FDF9C File Offset: 0x004FCF9C
		private static Proxy Instance()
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
			return Proxy.instance;
		}

		// Token: 0x06006451 RID: 25681 RVA: 0x004FDFDC File Offset: 0x004FCFDC
		private static IntPtr CopyToUTF8(string str)
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			byte[] bytes = Encoding.UTF8.GetBytes(str + PdfNamedAction.b("覈", num));
			IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
			Marshal.Copy(bytes, 0, intPtr, bytes.Length);
			return intPtr;
		}

		// Token: 0x06006452 RID: 25682 RVA: 0x004FE054 File Offset: 0x004FD054
		internal static PdfLayoutHTMLResult ConvertToHTML(string url, string fileName, HTML2PDFOption option)
		{
			int num = 1;
			int num2 = 3;
			Proxy proxy;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_011F;
				case 1:
					option.InitViewSize.Width = option.PageSize.Width - option.PageMargins.Left - option.PageMargins.Right;
					num2 = 6;
					continue;
				case 2:
					goto IL_0103;
				case 4:
					if (option.InitViewSize.Width == 0f)
					{
						num2 = 1;
						continue;
					}
					goto IL_008A;
				case 5:
					goto IL_005B;
				case 6:
					goto IL_008A;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (option.Layout != PdfLayoutType.OnePage)
						{
							goto IL_0199;
						}
						break;
					}
					num2 = 10;
					continue;
				case 8:
					if (option.TrimPage != Clip.Width)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					goto IL_0103;
				case 9:
					num2 = 11;
					continue;
				case 10:
					num2 = 8;
					continue;
				case 11:
					if (option.TrimPage == Clip.Both)
					{
						num2 = 2;
						continue;
					}
					goto IL_0199;
				}
				if (!Proxy.HasProvider())
				{
					num2 = 5;
					continue;
				}
				proxy = Proxy.Instance();
				num2 = 4;
				continue;
				IL_008A:
				num2 = 7;
				continue;
				IL_0103:
				option.InitViewSize.Width = 1f;
				num2 = 0;
			}
			IL_005B:
			throw new InvalidOperationException(PdfNamedAction.b("㝾\ue080\uf082ꖄ\ue986\ue688ꮊﶌﶎﺐ\ue592ﲔ\uf396ﲘ\ue99a붜\uf09e잠\ueba2\uf1a4\ueaa6\ue5a8讪캬삮\udfb0얲킴얶춸\udeba쾼", num));
			IL_011F:
			IL_0199:
			PdfLayoutHTMLResult pdfLayoutHTMLResult = default(PdfLayoutHTMLResult);
			Proxy.LogInfoDelegate logInfoDelegate = new Proxy.LogInfoDelegate(DebugLog.CLogInfo);
			proxy.ConvertToHTMLMethod(url, fileName, proxy.dllPath, ref option, ref pdfLayoutHTMLResult, logInfoDelegate);
			return pdfLayoutHTMLResult;
		}

		// Token: 0x04004A86 RID: 19078
		private const string DllFileName = "HTMLConverter.dll";

		// Token: 0x04004A87 RID: 19079
		private static Proxy instance;

		/// <summary>
		/// Indicates whether QtWebkit HTML Engin can work.
		/// </summary>
		// Token: 0x04004A88 RID: 19080
		private static bool hasProvider;

		/// <summary>
		/// Pointer to DebugLog.CLogInfo, C module uses it to write log message.
		/// </summary>
		// Token: 0x04004A89 RID: 19081
		private IntPtr pLogInfoMethod;

		/// <summary>
		/// Pointer to HTMLConverter.dll
		/// </summary>
		// Token: 0x04004A8A RID: 19082
		private IntPtr hLib;

		/// <summary>
		/// Pointer to ConvertToHTML method.
		/// </summary>
		// Token: 0x04004A8B RID: 19083
		private Proxy.ConvertToHTMLDelegate ConvertToHTMLMethod;

		/// <summary>
		/// Path of dll folder, which contains HTMLConverter.dll
		/// </summary>
		// Token: 0x04004A8C RID: 19084
		private string dllPath;

		// Token: 0x02000CE8 RID: 3304
		// (Invoke) Token: 0x06006454 RID: 25684
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void LogInfoDelegate([MarshalAs(UnmanagedType.LPWStr)] [In] string strParam);

		// Token: 0x02000CE9 RID: 3305
		// (Invoke) Token: 0x06006458 RID: 25688
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ConvertToHTMLDelegate([MarshalAs(UnmanagedType.LPWStr)] [In] string url, [MarshalAs(UnmanagedType.LPWStr)] [In] string fileName, [MarshalAs(UnmanagedType.LPWStr)] [In] string libPath, [MarshalAs(UnmanagedType.Struct)] [In] ref HTML2PDFOption option, [MarshalAs(UnmanagedType.Struct)] [In] [Out] ref PdfLayoutHTMLResult result, [MarshalAs(UnmanagedType.FunctionPtr)] [In] Proxy.LogInfoDelegate logger);

		// Token: 0x02000CEA RID: 3306
		// (Invoke) Token: 0x0600645C RID: 25692
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate bool CheckConverterDelegate();
	}
}
