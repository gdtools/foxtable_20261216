using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200043C RID: 1084
	[StandardModule]
	internal sealed class O_0_O_00_
	{
		// Token: 0x06004797 RID: 18327
		[DllImport("Foxtable.IO.dll")]
		private static extern int MD5Encrypt(string A_0, StringBuilder A_1, int A_2);

		// Token: 0x06004798 RID: 18328
		[DllImport("Foxtable.IO.dll")]
		private static extern int GetDllVersion(string A_0);

		// Token: 0x06004799 RID: 18329 RVA: 0x001D91CB File Offset: 0x001D73CB
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.oO0o._oo0oO.;
		}

		// Token: 0x0600479A RID: 18330 RVA: 0x001D91D2 File Offset: 0x001D73D2
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.OO00o0O.O0.;
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x001D91D9 File Offset: 0x001D73D9
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.o0Oooo0.0.;
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x001D91E0 File Offset: 0x001D73E0
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			StringBuilder stringBuilder = new StringBuilder(100);
			int length = A_0.Length;
			string result;
			if (O_0_O_00_.MD5Encrypt(A_0, stringBuilder, length) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x001D9218 File Offset: 0x001D7418
		internal static string <<EMPTY_NAME>>()
		{
			string[] array = new string[3];
			string result;
			if (Operators.CompareString(O_0_O_00_.o.o0___O., "", true) > 0)
			{
				result = O_0_O_00_.o.o0___O.;
			}
			else
			{
				if (!OO_00oOO.HardWareInfo.Ready)
				{
					OO_00oOO.HardWareInfo.initialize();
				}
				else
				{
					while (!OO_00oOO.HardWareInfo.ok)
					{
						Thread.Sleep(100);
					}
				}
				array[0] = OO_00oOO.HardWareInfo.CPU.Name + OO_00oOO.HardWareInfo.CPU.ProcessorId;
				array[1] = OO_00oOO.HardWareInfo.BaseBoard.Product + OO_00oOO.HardWareInfo.BaseBoard.SerialNumber;
				array[2] = OO_00oOO.HardWareInfo.Disk.Model + OO_00oOO.HardWareInfo.Disk.Signature;
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					array[i] = o__Oo__OOO0_.MD5Encrypt(array[i]);
					O_0_O_00_.o.o0___O. += array[i].Substring(0, 4).ToUpper();
				}
				O_0_O_00_.o.o0___O..Replace("O", "0");
				result = O_0_O_00_.o.o0___O.;
			}
			return result;
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x001D9340 File Offset: 0x001D7540
		internal static string <<EMPTY_NAME>>()
		{
			string result;
			if (Operators.CompareString(O_0_O_00_.Oo0o0.o., "", true) > 0)
			{
				result = O_0_O_00_.Oo0o0.o.;
			}
			else
			{
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					"(ProjectIdentify)",
					"(ProjectIdentify)"
				});
				if (dataRow != null && !dataRow.IsNull("Config"))
				{
					O_0_O_00_.Oo0o0.o. = o__Oo__OOO0_.oo00__O0_._oO.(dataRow["Config"].ToString(), O_0_O_00_.oO0o._oo0oO.(O00O0_oo_.O.oO__o.()), o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()));
					O_0_O_00_.Oo0o0.o. = O_0_O_00_.Oo0o0.o..Substring(0, O_0_O_00_.Oo0o0.o..IndexOf("|"));
					result = O_0_O_00_.Oo0o0.o.;
				}
				else
				{
					result = "0".PadLeft(28, '0');
				}
			}
			return result;
		}

		// Token: 0x0600479F RID: 18335 RVA: 0x001D9418 File Offset: 0x001D7618
		internal static string <<EMPTY_NAME>>()
		{
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
			{
				"(ProjectIdentify)",
				"(ProjectIdentify)"
			});
			string result;
			if (dataRow != null && !dataRow.IsNull("Config"))
			{
				string text = o__Oo__OOO0_.oo00__O0_._oO.(dataRow["Config"].ToString(), O_0_O_00_.oO0o._oo0oO.(O00O0_oo_.O.oO__o.()), o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()));
				result = text.Substring(text.IndexOf("|") + 1);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x001D94AF File Offset: 0x001D76AF
		internal static bool <<EMPTY_NAME>>()
		{
			o_0_oOO__.Oo._OOO.();
			return new O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002().ShowDialog() == DialogResult.OK;
		}

		// Token: 0x04001D46 RID: 7494
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.oo00__O0_._oO.(a.O_OOO_.0oo00__.(), "microsoft", "egridsoft") + Strings.Left(o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.o.O00OOO_oo00.(), "foxtable", O_0_O_00_.o.O00OOO_oo00.()).Replace("/", ""), 12);

		// Token: 0x04001D47 RID: 7495
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.oO0o._oo0oO., "foxsoft", O_0_O_00_.o.O00OOO_oo00.()).Substring(0, 12);

		// Token: 0x04001D48 RID: 7496
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.oO0o._oo0oO., "egridsoft", O_0_O_00_.o.O00OOO_oo00.()).Substring(0, 12);

		// Token: 0x04001D49 RID: 7497
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D4A RID: 7498
		private static string <<EMPTY_NAME>>;
	}
}
