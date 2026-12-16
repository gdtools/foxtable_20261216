using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000253 RID: 595
	[o_00__("2486")]
	[StandardModule]
	public sealed class FoxFinger
	{
		// Token: 0x06001B83 RID: 7043 RVA: 0x000AE6C8 File Offset: 0x000AC8C8
		static FoxFinger()
		{
			if (FoxFinger.Reader == null)
			{
				FoxFinger.Reader = new oOO_oOoO();
			}
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000AE6DB File Offset: 0x000AC8DB
		public static void Start()
		{
			FoxFinger.Reader.O.o_O__0o.();
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000AE6E7 File Offset: 0x000AC8E7
		public static void Stop()
		{
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				FoxFinger.Reader.OOO.o_0oo0oOO.();
			}
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000AE700 File Offset: 0x000AC900
		public static string Enroll()
		{
			string result;
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				result = FoxFinger.Reader.o0Oo_O___.oOO.();
			}
			else
			{
				MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = "";
			}
			return result;
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000AE740 File Offset: 0x000AC940
		public static bool Verify(string TemplateString, string featuresString)
		{
			bool result;
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				result = FoxFinger.Reader.O.o_O__0o.(TemplateString, featuresString);
			}
			else
			{
				MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			return result;
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001B88 RID: 7048 RVA: 0x000AE780 File Offset: 0x000AC980
		public static string SerialNumber
		{
			get
			{
				string result;
				if (FoxFinger.Reader.o_____.Ooo_.())
				{
					result = FoxFinger.Reader.o_____.Ooo_.();
				}
				else
				{
					MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = "";
				}
				return result;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000AE7C0 File Offset: 0x000AC9C0
		public static bool Ready
		{
			get
			{
				return FoxFinger.Reader.o_____.Ooo_.();
			}
		}

		// Token: 0x04000BB9 RID: 3001
		private static oOO_oOoO Reader;
	}
}
