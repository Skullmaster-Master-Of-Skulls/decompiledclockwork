using System;
using System.IO;
using System.Text;
using Novell.Directory.Ldap.Asn1;

namespace Novell.Directory.Ldap.Extensions
{
	// Token: 0x020000A3 RID: 163
	public class LdapBackupRequest : LdapExtendedOperation
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x000164F4 File Offset: 0x000154F4
		static LdapBackupRequest()
		{
			try
			{
				LdapExtendedResponse.register("2.16.840.1.113719.1.27.100.97", Type.GetType("Novell.Directory.Ldap.Extensions.LdapBackupResponse"));
			}
			catch (TypeLoadException ex)
			{
				Console.Error.WriteLine("Could not register Extended Response - Class not found");
			}
			catch (Exception ex2)
			{
				Console.Error.WriteLine(ex2.StackTrace);
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00016570 File Offset: 0x00015570
		public LdapBackupRequest(string objectDN, byte[] passwd, string stateInfo)
			: base("2.16.840.1.113719.1.27.100.96", null)
		{
			try
			{
				if (objectDN == null)
				{
					throw new ArgumentException("PARAM_ERROR");
				}
				if (passwd == null)
				{
					passwd = Encoding.UTF8.GetBytes("");
				}
				int num;
				int num2;
				if (stateInfo == null)
				{
					num = 0;
					num2 = 0;
				}
				else
				{
					stateInfo = stateInfo.Trim();
					int num3 = stateInfo.IndexOf('+');
					if (num3 == -1)
					{
						throw new ArgumentException("PARAM_ERROR");
					}
					string text = stateInfo.Substring(0, num3);
					string text2 = stateInfo.Substring(num3 + 1);
					try
					{
						num = int.Parse(text);
					}
					catch (FormatException ex)
					{
						throw new LdapLocalException("Invalid Modification Timestamp send in the request", 83);
					}
					try
					{
						num2 = int.Parse(text2);
					}
					catch (FormatException ex2)
					{
						throw new LdapLocalException("Invalid Revision send in the request", 83);
					}
				}
				MemoryStream memoryStream = new MemoryStream();
				LBEREncoder lberencoder = new LBEREncoder();
				Asn1OctetString asn1OctetString = new Asn1OctetString(objectDN);
				Asn1Integer asn1Integer = new Asn1Integer(num);
				Asn1Integer asn1Integer2 = new Asn1Integer(num2);
				Asn1OctetString asn1OctetString2 = new Asn1OctetString(SupportClass.ToSByteArray(passwd));
				asn1OctetString.encode(lberencoder, memoryStream);
				asn1Integer.encode(lberencoder, memoryStream);
				asn1Integer2.encode(lberencoder, memoryStream);
				asn1OctetString2.encode(lberencoder, memoryStream);
				this.setValue(SupportClass.ToSByteArray(memoryStream.ToArray()));
			}
			catch (IOException ex3)
			{
				throw new LdapException("ENCODING_ERROR", 83, null);
			}
		}
	}
}
