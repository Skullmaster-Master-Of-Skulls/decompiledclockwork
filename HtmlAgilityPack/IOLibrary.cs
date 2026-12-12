using System;
using System.IO;

namespace HtmlAgilityPack
{
	// Token: 0x02000019 RID: 25
	internal struct IOLibrary
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x0000F8AA File Offset: 0x0000DAAA
		internal static void CopyAlways(string source, string target)
		{
			if (!File.Exists(source))
			{
				return;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(target));
			IOLibrary.MakeWritable(target);
			File.Copy(source, target, true);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000F8CF File Offset: 0x0000DACF
		internal static void MakeWritable(string path)
		{
			if (!File.Exists(path))
			{
				return;
			}
			File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
		}
	}
}
