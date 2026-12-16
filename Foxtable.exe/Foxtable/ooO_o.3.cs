using System;
using System.ComponentModel;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200046C RID: 1132
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class ooO_o
	{
		// Token: 0x06004D4B RID: 19787 RVA: 0x0022D7E0 File Offset: 0x0022B9E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string GetRemoteImageFile(string FileName, DataCol dc)
		{
			string result;
			if (!dc.Remote)
			{
				if (Operators.CompareString(dc.DefaultFolder, "", true) > 0)
				{
					FileName = dc.DefaultFolder.TrimEnd(new char[]
					{
						'\\'
					}) + "\\" + FileName;
				}
				FileName = O0_0_O__.oo_0._0.(FileName);
				result = FileName;
			}
			else if (dc.FTPClient != null)
			{
				string text = OO_00oOO.ProjectPath + "RemoteFiles\\" + FileName.Replace("/", "\\").Trim(new char[]
				{
					'\\'
				});
				if (OO_00oOO.FileSys.FileExists(text))
				{
					result = text;
				}
				else
				{
					if (O00O0_oo_.o0_.0..Contains(FileName.ToLower()))
					{
						do
						{
							Thread.Sleep(200);
						}
						while (O00O0_oo_.o0_.0..Contains(FileName.ToLower()));
					}
					else
					{
						dc.FTPClient.Download(FileName, text, true);
					}
					result = text;
				}
			}
			else
			{
				result = FileName;
			}
			return result;
		}
	}
}
