using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x02000093 RID: 147
	internal class SoapParameter
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0002B5C0 File Offset: 0x000297C0
		internal bool IsOut
		{
			get
			{
				return (this.codeFlags & CodeFlags.IsOut) > (CodeFlags)0;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0002B5CE File Offset: 0x000297CE
		internal bool IsByRef
		{
			get
			{
				return (this.codeFlags & CodeFlags.IsByRef) > (CodeFlags)0;
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0002B5DC File Offset: 0x000297DC
		internal static string[] GetTypeFullNames(IList parameters, int specifiedCount, CodeDomProvider codeProvider)
		{
			string[] array = new string[parameters.Count + specifiedCount];
			SoapParameter.GetTypeFullNames(parameters, array, 0, specifiedCount, codeProvider);
			return array;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0002B604 File Offset: 0x00029804
		internal static void GetTypeFullNames(IList parameters, string[] typeFullNames, int start, int specifiedCount, CodeDomProvider codeProvider)
		{
			int num = 0;
			for (int i = 0; i < parameters.Count; i++)
			{
				typeFullNames[i + start + num] = WebCodeGenerator.FullTypeName(((SoapParameter)parameters[i]).mapping, codeProvider);
				if (((SoapParameter)parameters[i]).mapping.CheckSpecified)
				{
					num++;
					typeFullNames[i + start + num] = typeof(bool).FullName;
				}
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0002B678 File Offset: 0x00029878
		internal static string[] GetNames(IList parameters, int specifiedCount)
		{
			string[] array = new string[parameters.Count + specifiedCount];
			SoapParameter.GetNames(parameters, array, 0, specifiedCount);
			return array;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0002B6A0 File Offset: 0x000298A0
		internal static void GetNames(IList parameters, string[] names, int start, int specifiedCount)
		{
			int num = 0;
			for (int i = 0; i < parameters.Count; i++)
			{
				names[i + start + num] = ((SoapParameter)parameters[i]).name;
				if (((SoapParameter)parameters[i]).mapping.CheckSpecified)
				{
					num++;
					names[i + start + num] = ((SoapParameter)parameters[i]).specifiedName;
				}
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0002B70C File Offset: 0x0002990C
		internal static CodeFlags[] GetCodeFlags(IList parameters, int specifiedCount)
		{
			CodeFlags[] array = new CodeFlags[parameters.Count + specifiedCount];
			SoapParameter.GetCodeFlags(parameters, array, 0, specifiedCount);
			return array;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0002B734 File Offset: 0x00029934
		internal static void GetCodeFlags(IList parameters, CodeFlags[] codeFlags, int start, int specifiedCount)
		{
			int num = 0;
			for (int i = 0; i < parameters.Count; i++)
			{
				codeFlags[i + start + num] = ((SoapParameter)parameters[i]).codeFlags;
				if (((SoapParameter)parameters[i]).mapping.CheckSpecified)
				{
					num++;
					codeFlags[i + start + num] = ((SoapParameter)parameters[i]).codeFlags;
				}
			}
		}

		// Token: 0x04000426 RID: 1062
		internal CodeFlags codeFlags;

		// Token: 0x04000427 RID: 1063
		internal string name;

		// Token: 0x04000428 RID: 1064
		internal XmlMemberMapping mapping;

		// Token: 0x04000429 RID: 1065
		internal string specifiedName;
	}
}
