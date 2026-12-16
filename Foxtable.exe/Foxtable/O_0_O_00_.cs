using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Foxtable.My;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044D RID: 1101
	[StandardModule]
	internal sealed class O_0_O_00_
	{
		// Token: 0x06004A4D RID: 19021
		[DllImport("Foxtable.IO.dll")]
		private static extern int MD5Encrypt(string A_0, StringBuilder A_1, int A_2);

		// Token: 0x06004A4E RID: 19022
		[DllImport("Foxtable.IO.dll")]
		private static extern int GetDllVersion(string A_0);

		// Token: 0x06004A4F RID: 19023 RVA: 0x0020DDC3 File Offset: 0x0020BFC3
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.oO0o._oo0oO.;
		}

		// Token: 0x06004A50 RID: 19024 RVA: 0x0020DDCA File Offset: 0x0020BFCA
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.OO00o0O.O0.;
		}

		// Token: 0x06004A51 RID: 19025 RVA: 0x0020DDD1 File Offset: 0x0020BFD1
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.o0Oooo0.0.;
		}

		// Token: 0x06004A52 RID: 19026 RVA: 0x0020DDD8 File Offset: 0x0020BFD8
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

		// Token: 0x06004A53 RID: 19027 RVA: 0x0020DE10 File Offset: 0x0020C010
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

		// Token: 0x06004A54 RID: 19028 RVA: 0x0020DF38 File Offset: 0x0020C138
		internal static string <<EMPTY_NAME>>()
		{
			string oo0o0.o.;
			if (Operators.CompareString(O_0_O_00_.Oo0o0.o., "", true) > 0)
			{
				oo0o0.o. = O_0_O_00_.Oo0o0.o.;
			}
			else
			{
				string[] array = new string[7];
				string str = "";
				string str2 = "";
				o_0_oOO__.o0.0oO0.(ref str, ref str2);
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
				array[0] = O__OO0__O.O.__.(OO_00oOO.HardWareInfo.CPU.Name + OO_00oOO.HardWareInfo.CPU.ProcessorId);
				array[1] = OO_00oOO.HardWareInfo.BaseBoard.Product + OO_00oOO.HardWareInfo.BaseBoard.SerialNumber;
				array[2] = O__OO0__O.O.__.(OO_00oOO.HardWareInfo.Bios.Manufacturer + OO_00oOO.HardWareInfo.Bios.SerialNumber);
				array[3] = Strings.Left(str, 4);
				array[4] = Strings.Right(str, 4);
				array[5] = Strings.Left(str2, 4);
				array[6] = Strings.Right(str2, 4);
				int num = 0;
				do
				{
					array[num] = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.EncryptText(array[num], "dr", "xy"));
					int num2 = Math.Min(3, array[num].Length - 1);
					for (int i = 0; i <= num2; i++)
					{
						O_0_O_00_.Oo0o0.o. += Conversions.ToString(Strings.Asc(array[num][i]) % 10);
					}
					num++;
				}
				while (num <= 2);
				if (!o_0_oOO__.O_0_oOO0ooO.O.())
				{
					array[5] = "0000";
					array[6] = "0000";
				}
				int num3 = 3;
				do
				{
					O_0_O_00_.Oo0o0.o. += array[num3];
					num3++;
				}
				while (num3 <= 6);
				oo0o0.o. = O_0_O_00_.Oo0o0.o.;
			}
			return oo0o0.o.;
		}

		// Token: 0x06004A55 RID: 19029 RVA: 0x0020E104 File Offset: 0x0020C304
		internal static string <<EMPTY_NAME>>()
		{
			int num = Conversions.ToInteger(c.oo0o__o00O._.().Registry.GetValue("HKEY_CURRENT_USER\\Software\\FoxTable", "RegisterCode", 1));
			num = (Math.Min(Math.Max(1, num), 3) - 1) * 50;
			string result;
			if (Operators.CompareString(o_0_oOO__.o0.0oO0.(num, 1, false), "Y", true) == 0)
			{
				result = o_0_oOO__.o0.0oO0.(num + 1, 36, false);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06004A56 RID: 19030 RVA: 0x0020E173 File Offset: 0x0020C373
		internal static bool <<EMPTY_NAME>>()
		{
			o_0_oOO__.Oo._OOO.();
			return new O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002().ShowDialog() == DialogResult.OK;
		}

		// Token: 0x04001E29 RID: 7721
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.oo00__O0_._oO.(Foxtable.My.Resources.a.O_OOO_.0oo00__.(), "microsoft", "egridsoft") + Strings.Left(o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.o.O00OOO_oo00.(), "foxtable", O_0_O_00_.o.O00OOO_oo00.()).Replace("/", ""), 12);

		// Token: 0x04001E2A RID: 7722
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.oO0o._oo0oO., "foxsoft", O_0_O_00_.o.O00OOO_oo00.()).Substring(0, 12);

		// Token: 0x04001E2B RID: 7723
		private static string <<EMPTY_NAME>> = o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.oO0o._oo0oO., "egridsoft", O_0_O_00_.o.O00OOO_oo00.()).Substring(0, 12);

		// Token: 0x04001E2C RID: 7724
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001E2D RID: 7725
		private static string <<EMPTY_NAME>>;
	}
}
