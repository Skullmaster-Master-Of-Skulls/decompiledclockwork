using System;
using System.Collections;
using System.IO;
using System.Text;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents a PST item of unknown type.
	/// </summary>
	/// <remarks>.PST files files can contain PST object of different types. Well-defined types (like <see cref="T:MailBee.Outlook.PstContact" />)
	/// are listed in <see cref="T:MailBee.Outlook.PstItemType" /> enumeration.
	/// For them, MailBee defines classes derived from <see cref="T:MailBee.Outlook.PstItem" />. If it encounters an item which does not correspond to
	/// any of the predefined types, such item will have <see cref="T:MailBee.Outlook.PstItem" /> type.</remarks>
	// Token: 0x020005AC RID: 1452
	public class PstItem
	{
		// Token: 0x060030D9 RID: 12505 RVA: 0x000E4164 File Offset: 0x000E3164
		internal PstItem(ii A_0)
		{
			this.c = "X-Pst-";
			this.a = A_0;
			this.b["MessageClass"] = A_0.gr();
			this.b["DisplayName"] = A_0.kn();
			this.b["AddrType"] = A_0.ff();
			this.b["EmailAddress"] = A_0.fb();
			this.b["Comment"] = A_0.e8();
			this.b["CreationTime"] = A_0.ko();
			this.b["LastModificationTime"] = A_0.e9();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Other" /> if this item is exactly an object of <see cref="T:MailBee.Outlook.PstItem" /> class.
		/// If this item is an object of a class derived from <see cref="T:MailBee.Outlook.PstItem" />, the return value is <see cref="T:MailBee.Outlook.PstItemType" /> value
		/// which corresponds to that class.</value>
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x000E4238 File Offset: 0x000E3238
		public virtual PstItemType PstType
		{
			get
			{
				if (this.a is fo)
				{
					return PstItemType.Contact;
				}
				if (this.a is h5)
				{
					return PstItemType.Rss;
				}
				if (this.a is cv)
				{
					return PstItemType.Task;
				}
				if (this.a is by)
				{
					return PstItemType.Appointment;
				}
				if (this.a is fm)
				{
					return PstItemType.Activity;
				}
				if (this.a is el)
				{
					return PstItemType.DistList;
				}
				if (this.a is co)
				{
					return PstItemType.Message;
				}
				return PstItemType.Other;
			}
		}

		/// <summary>
		/// Gets PST object fields collection.
		/// </summary>
		/// <remarks>
		/// <para>The below are PST fields keys which are not specific to items of concrete PST types (like <see cref="T:MailBee.Outlook.PstContact" />).
		/// Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Key Name</term><term>Type</term></listheader>
		/// <item><description>MessageClass</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>DisplayName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>AddrType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>EmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Comment</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CreationTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>LastModificationTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstItem.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Pst-" + PstFieldName headers. Example is "X-Pst-MessageClass".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060030DB RID: 12507 RVA: 0x000E42AF File Offset: 0x000E32AF
		public virtual Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets ";"-separated list of keywords associated with this item.
		/// </summary>
		/// <value>A ";"-separated list of keywords associated with this item, or an empty string if no keywords are defined or can be extracted.</value>
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x000E42B8 File Offset: 0x000E32B8
		public string Keywords
		{
			get
			{
				int num;
				if (this.a.u.h().TryGetValue("Keywords", out num))
				{
					e2 e = this.a.x.b(num);
					if (e != null)
					{
						string text = this.a(e);
						if (text != null)
						{
							return text;
						}
						return e.a();
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000E4314 File Offset: 0x000E3314
		private string a(e2 A_0)
		{
			bool flag = true;
			Encoding.Unicode.GetString(A_0.h, 0, A_0.h.Length);
			int num = p.f(A_0.h);
			int num2 = 4;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 1; i <= num + 1; i++)
			{
				int num3;
				if (i <= num)
				{
					num3 = p.i(A_0.h, i * 4);
				}
				else
				{
					num3 = A_0.h.Length;
				}
				if (i > 1)
				{
					if (num3 > A_0.h.Length)
					{
						flag = false;
						break;
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(Encoding.Unicode.GetString(A_0.h, num2, num3 - num2));
				}
				num2 = num3;
			}
			if (flag)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Pst" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstItem.PstFields" /> as the message headers.</remarks>
		// Token: 0x060030DE RID: 12510 RVA: 0x000E43DC File Offset: 0x000E33DC
		public virtual MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = new MailMessage();
			return this.a(mailMessage);
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000E43F8 File Offset: 0x000E33F8
		internal MailMessage a(MailMessage A_0)
		{
			foreach (object obj in this.b.Keys)
			{
				string text = (string)obj;
				if (this.b[text] != null && this.b[text].ToString() != string.Empty)
				{
					A_0.Headers[this.c + text] = this.b[text].ToString().Replace("\r\n\r\n", "\r\n").Replace("\r\n\r\n", "\r\n");
				}
			}
			return A_0;
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060030E0 RID: 12512 RVA: 0x000E44C4 File Offset: 0x000E34C4
		public virtual int PstID
		{
			get
			{
				return this.a.fd().a;
			}
		}

		/// <summary>
		/// Replaces all those characters in the supplied string which cannot be used in filenames, with "_" symbols.
		/// </summary>
		/// <param name="str">A string which may contain symbols not allowed in filenames.</param>
		/// <returns>A string safe to use as a filename, or an empty string if <paramref name="str" /> is empty.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="str" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060030E1 RID: 12513 RVA: 0x000E44D8 File Offset: 0x000E34D8
		public static string MakeStringSafeForFileName(string str)
		{
			if (str == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			foreach (char c in Path.GetInvalidFileNameChars())
			{
				if (str.IndexOf(c) != -1)
				{
					str = str.Replace(c, '_');
				}
			}
			return str;
		}

		// Token: 0x04002036 RID: 8246
		internal ii a;

		// Token: 0x04002037 RID: 8247
		internal Hashtable b = new Hashtable();

		// Token: 0x04002038 RID: 8248
		internal string c;

		// Token: 0x04002039 RID: 8249
		private const string d = "Keywords";
	}
}
