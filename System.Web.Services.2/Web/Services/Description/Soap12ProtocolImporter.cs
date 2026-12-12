using System;
using System.Security.Permissions;

namespace System.Web.Services.Description
{
	// Token: 0x02000084 RID: 132
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal class Soap12ProtocolImporter : SoapProtocolImporter
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0002A6F4 File Offset: 0x000288F4
		public override string ProtocolName
		{
			get
			{
				return "Soap12";
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0002A6FC File Offset: 0x000288FC
		protected override bool IsBindingSupported()
		{
			Soap12Binding soap12Binding = (Soap12Binding)base.Binding.Extensions.Find(typeof(Soap12Binding));
			if (soap12Binding == null)
			{
				return false;
			}
			if (base.GetTransport(soap12Binding.Transport) == null)
			{
				base.UnsupportedBindingWarning(Res.GetString("ThereIsNoSoapTransportImporterThatUnderstands1", new object[] { soap12Binding.Transport }));
				return false;
			}
			return true;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0002A760 File Offset: 0x00028960
		protected override bool IsSoapEncodingPresent(string uriList)
		{
			int num = 0;
			for (;;)
			{
				num = uriList.IndexOf("http://www.w3.org/2003/05/soap-encoding", num, StringComparison.Ordinal);
				if (num < 0)
				{
					goto IL_0052;
				}
				int num2 = num + "http://www.w3.org/2003/05/soap-encoding".Length;
				if ((num == 0 || uriList[num - 1] == ' ') && (num2 == uriList.Length || uriList[num2] == ' '))
				{
					break;
				}
				num = num2;
				if (num >= uriList.Length)
				{
					goto IL_0052;
				}
			}
			return true;
			IL_0052:
			if (base.IsSoapEncodingPresent(uriList))
			{
				base.UnsupportedOperationBindingWarning(Res.GetString("WebSoap11EncodingStyleNotSupported1", new object[] { "http://www.w3.org/2003/05/soap-encoding" }));
			}
			return false;
		}
	}
}
