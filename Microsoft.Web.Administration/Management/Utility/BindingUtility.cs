using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace Microsoft.Web.Management.Utility
{
	// Token: 0x0200007E RID: 126
	internal static class BindingUtility
	{
		// Token: 0x06000388 RID: 904 RVA: 0x000093A4 File Offset: 0x000083A4
		public static IPEndPoint EndPointFromBindingInformation(string bindingInformation)
		{
			string empty = string.Empty;
			return BindingUtility.EndPointFromBindingInformation(bindingInformation, out empty);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000093C0 File Offset: 0x000083C0
		public static IPEndPoint EndPointFromBindingInformation(string bindingInformation, out string hostHeader)
		{
			IPEndPoint ipendPoint = null;
			string text = BindingUtility.ParseIPInfoFromBindingInformation(bindingInformation, 0);
			string text2 = BindingUtility.ParseIPInfoFromBindingInformation(bindingInformation, 1);
			hostHeader = BindingUtility.ParseIPInfoFromBindingInformation(bindingInformation, 2);
			int num = 0;
			if (int.TryParse(text2, out num))
			{
				try
				{
					if (text == "*" || string.IsNullOrEmpty(text))
					{
						ipendPoint = new IPEndPoint(IPAddress.Any, num);
					}
					else
					{
						IPAddress ipaddress = IPAddress.Parse(text);
						ipendPoint = new IPEndPoint(ipaddress, num);
					}
				}
				catch (Exception)
				{
				}
			}
			return ipendPoint;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00009440 File Offset: 0x00008440
		public static bool IsIPAddressValid(string ipAddress, out string formattedIPAddressString)
		{
			formattedIPAddressString = string.Empty;
			ipAddress = ipAddress.Trim();
			if (ipAddress == "*")
			{
				formattedIPAddressString = "*";
				return true;
			}
			IPAddress ipaddress;
			if (!IPAddress.TryParse(ipAddress, out ipaddress))
			{
				return false;
			}
			formattedIPAddressString = ipaddress.ToString();
			if (ipaddress.AddressFamily == AddressFamily.InterNetworkV6)
			{
				formattedIPAddressString = "[" + formattedIPAddressString + "]";
			}
			return true;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000094A4 File Offset: 0x000084A4
		public static string ParseIPInfoFromBindingInformation(string bindingInformation, int returnItem)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string[] array = bindingInformation.Split(new char[] { ':' });
			if (array.Length == 3)
			{
				text = array[0];
				text2 = array[1];
				text3 = array[2];
			}
			else if (array.Length > 2)
			{
				int num = bindingInformation.LastIndexOf(':');
				string text4 = bindingInformation.Substring(0, num);
				int num2 = text4.LastIndexOf(':');
				text = bindingInformation.Substring(0, num2);
				text2 = array[array.Length - 2];
				text3 = array[array.Length - 1];
			}
			if (returnItem == 0)
			{
				return text;
			}
			if (returnItem == 1)
			{
				return text2;
			}
			if (returnItem == 2)
			{
				return text3;
			}
			return string.Empty;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009544 File Offset: 0x00008544
		public static string ParseIPInfoFromBindingInformation(string bindingProtocol, string bindingInformation, int returnItem)
		{
			string text = bindingProtocol.ToUpper(CultureInfo.InvariantCulture);
			if (text.Equals("HTTP") || text.Equals("HTTPS") || text.Equals("FTP"))
			{
				return BindingUtility.ParseIPInfoFromBindingInformation(bindingInformation, returnItem);
			}
			return string.Empty;
		}
	}
}
