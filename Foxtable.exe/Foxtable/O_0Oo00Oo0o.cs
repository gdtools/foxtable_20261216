using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002D0 RID: 720
	[StandardModule]
	internal sealed class O_0Oo00Oo0o
	{
		// Token: 0x060027A2 RID: 10146
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(ref byte A_0, ref byte A_1, int A_2);

		// Token: 0x060027A3 RID: 10147
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(ref byte A_0, string A_1, int A_2);

		// Token: 0x060027A4 RID: 10148
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(StringBuilder A_0, ref byte A_1, int A_2);

		// Token: 0x060027A5 RID: 10149
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetAttributes(int A_0, ref O_0Oo00Oo0o.Ooo_oOo0O_O A_1);

		// Token: 0x060027A6 RID: 10150
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidD_GetHidGuid(ref O_0Oo00Oo0o.o0OOo_ooOoO A_0);

		// Token: 0x060027A7 RID: 10151
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetPreparsedData(int A_0, ref int A_1);

		// Token: 0x060027A8 RID: 10152
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidP_GetCaps(int A_0, ref O_0Oo00Oo0o.OO_OOo_00o_0O A_1);

		// Token: 0x060027A9 RID: 10153
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_FreePreparsedData(int A_0);

		// Token: 0x060027AA RID: 10154
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_SetFeature(int A_0, ref byte A_1, int A_2);

		// Token: 0x060027AB RID: 10155
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetFeature(int A_0, ref byte A_1, int A_2);

		// Token: 0x060027AC RID: 10156
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern int SetupDiGetClassDevsA(ref O_0Oo00Oo0o.o0OOo_ooOoO A_0, int A_1, int A_2, int A_3);

		// Token: 0x060027AD RID: 10157
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiDestroyDeviceInfoList(int A_0);

		// Token: 0x060027AE RID: 10158
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiGetDeviceInterfaceDetailA(int A_0, ref O_0Oo00Oo0o.Oo0O_O000 A_1, ref O_0Oo00Oo0o.OOO A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x060027AF RID: 10159
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiEnumDeviceInterfaces(int A_0, int A_1, ref O_0Oo00Oo0o.o0OOo_ooOoO A_2, int A_3, ref O_0Oo00Oo0o.Oo0O_O000 A_4);

		// Token: 0x060027B0 RID: 10160
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateFileA")]
		private static extern int <<EMPTY_NAME>>(string A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x060027B1 RID: 10161
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int GetLastError();

		// Token: 0x060027B2 RID: 10162
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "lstrcpyA")]
		private static extern int <<EMPTY_NAME>>(string A_0, ref byte A_1);

		// Token: 0x060027B3 RID: 10163
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateSemaphoreA")]
		private static extern int <<EMPTY_NAME>>(int A_0, int A_1, int A_2, string A_3);

		// Token: 0x060027B4 RID: 10164
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int WaitForSingleObject(int A_0, int A_1);

		// Token: 0x060027B5 RID: 10165
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int ReleaseSemaphore(int A_0, int A_1, ref int A_2);

		// Token: 0x060027B6 RID: 10166
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		public static extern int lstrlenA(string A_0);

		// Token: 0x060027B7 RID: 10167
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		public static extern void <<EMPTY_NAME>>(ref byte A_0, ref int A_1, int A_2);

		// Token: 0x060027B8 RID: 10168
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		public static extern void <<EMPTY_NAME>>(ref int A_0, ref byte A_1, int A_2);

		// Token: 0x060027B9 RID: 10169
		[DllImport("kernel32.dll")]
		internal static extern int CreateFile(string A_0, uint A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x060027BA RID: 10170
		[DllImport("kernel32.dll")]
		internal static extern int CloseHandle(int A_0);

		// Token: 0x060027BB RID: 10171
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool ReadFile(int A_0, byte[] A_1, uint A_2, ref int A_3, uint A_4);

		// Token: 0x060027BC RID: 10172
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool WriteFile(int A_0, byte[] A_1, uint A_2, ref int A_3, uint A_4);

		// Token: 0x060027BD RID: 10173
		[DllImport("kernel32.dll")]
		internal static extern int WaitNamedPipe(string A_0, int A_1);

		// Token: 0x060027BE RID: 10174
		[DllImport("user32.dll")]
		internal static extern IntPtr FindWindow(string A_0, string A_1);

		// Token: 0x060027BF RID: 10175
		[DllImport("user32.dll")]
		internal static extern int GetWindowText(IntPtr A_0, StringBuilder A_1, int A_2);

		// Token: 0x060027C0 RID: 10176
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int ShowWindow(IntPtr A_0, int A_1);

		// Token: 0x060027C1 RID: 10177
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int CloseWindow(IntPtr A_0);

		// Token: 0x060027C2 RID: 10178
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int DestroyWindow(IntPtr A_0);

		// Token: 0x060027C3 RID: 10179
		[DllImport("Foxtable.core.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		internal static extern bool LoadRuntime();

		// Token: 0x060027C4 RID: 10180 RVA: 0x0011F7A0 File Offset: 0x0011D9A0
		private static int <<EMPTY_NAME>>(string A_0)
		{
			A_0 = Strings.UCase(A_0);
			string str = "0123456789ABCDEF";
			int num = 1;
			int num2 = 0;
			for (int i = A_0.Length; i >= 1; i += -1)
			{
				string left = Strings.Mid(A_0, i, 1);
				int num3 = 0;
				int num4 = 1;
				do
				{
					if (Operators.CompareString(left, Strings.Mid(str, num4, 1), true) == 0)
					{
						num3 = num4 - 1;
					}
					num4++;
				}
				while (num4 <= 16);
				num2 += num3 * num;
				num *= 16;
			}
			return num2;
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0011F81C File Offset: 0x0011DA1C
		private static long <<EMPTY_NAME>>(long A_0, long A_1)
		{
			long num = A_0 & -2147483648L;
			long num2 = A_1 & -2147483648L;
			long num3 = A_0 & 1073741824L;
			long num4 = A_1 & 1073741824L;
			long num5 = (A_0 & 1073741823L) + (A_1 & 1073741823L);
			if ((num3 & num4) != 0L)
			{
				num5 = (num5 ^ -2147483648L ^ num ^ num2);
			}
			else if ((num3 | num4) != 0L)
			{
				if ((num5 & 1073741824L) != 0L)
				{
					num5 = (num5 ^ -1073741824L ^ num ^ num2);
				}
				else
				{
					num5 = (num5 ^ 1073741824L ^ num ^ num2);
				}
			}
			else
			{
				num5 = (num5 ^ num ^ num2);
			}
			return num5;
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0011F8C8 File Offset: 0x0011DAC8
		private static long <<EMPTY_NAME>>(long A_0, long A_1)
		{
			long num = A_0 & -2147483648L;
			long num2 = A_1 & -2147483648L;
			double num3 = (double)(A_0 & 2147483647L);
			double num4 = (double)(A_1 & 2147483647L);
			double num5;
			if (num != 0L)
			{
				if (num2 != 0L)
				{
					num5 = num3 - num4;
				}
				else
				{
					num3 += 2147483648.0;
					num5 = num3 - num4;
				}
			}
			else if (num2 != 0L)
			{
				num4 = (double)A_1;
				num5 = num3 - num4;
			}
			else
			{
				num5 = num3 - num4;
			}
			long result;
			if (num5 < 0.0)
			{
				result = (((long)Math.Round(2147483648.0 + num5) | -2147483648L) & -1L);
			}
			else if (num5 > 2147483647.0)
			{
				result = (((long)Math.Round(num5 - 2147483648.0) | -2147483648L) & -1L);
			}
			else
			{
				result = ((long)Math.Round(num5) & -1L);
			}
			return result;
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0011F9A4 File Offset: 0x0011DBA4
		private static long <<EMPTY_NAME>>(long A_0, int A_1)
		{
			A_1 %= 32;
			long num = A_0;
			long result;
			if (A_1 == 0)
			{
				result = num;
			}
			else
			{
				int num2 = A_1;
				for (int i = 1; i <= num2; i++)
				{
					long num3 = num & 1073741824L;
					num = (num & 1073741823L) * 2L;
					if ((num3 & 1073741824L) != 0L)
					{
						num |= -2147483648L;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0011F9FC File Offset: 0x0011DBFC
		private static long <<EMPTY_NAME>>(long A_0, int A_1)
		{
			long num = A_0;
			A_1 %= 32;
			long result;
			if (A_1 == 0)
			{
				result = num;
			}
			else
			{
				int num2 = A_1;
				for (int i = 1; i <= num2; i++)
				{
					long num3 = num & -2147483648L;
					num = (num & 2147483647L) / 2L;
					if (num3 != 0L)
					{
						num |= 1073741824L;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x0011FA4C File Offset: 0x0011DC4C
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(O_0Oo00Oo0o.o.OO_00. & 1L);
			byte b2 = (A_0 & 128) / 128;
			byte result = (A_0 & 127) * 2 | b;
			O_0Oo00Oo0o.o.OO_00. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0011FA88 File Offset: 0x0011DC88
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(O_0Oo00Oo0o.o.OO_00. & 128L);
			byte b2 = (A_0 & 1) * 128;
			byte result = A_0 / 2 | b;
			O_0Oo00Oo0o.o.OO_00. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0011FAC0 File Offset: 0x0011DCC0
		public static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			int result = A_0;
			byte[] array = new byte[4];
			O_0Oo00Oo0o.o_00.0.(ref array[0], ref result, 4);
			for (int i = 1; i <= A_1; i++)
			{
				O_0Oo00Oo0o.o.OO_00. = 0L;
				O_0Oo00Oo0o.ooO.00oO_O.(array[3]);
				int num = 0;
				do
				{
					array[num] = O_0Oo00Oo0o.ooO.00oO_O.(array[num]);
					num++;
				}
				while (num <= 3);
			}
			O_0Oo00Oo0o.o_00.0.(ref result, ref array[0], 4);
			return result;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0011FB34 File Offset: 0x0011DD34
		public static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			int result = A_0;
			byte[] array = new byte[4];
			O_0Oo00Oo0o.o_00.0.(ref array[0], ref result, 4);
			for (int i = 1; i <= A_1; i++)
			{
				O_0Oo00Oo0o.o.OO_00. = 0L;
				O_0Oo00Oo0o.o0Ooo_.o0Oo.(array[0]);
				int num = 3;
				do
				{
					array[num] = O_0Oo00Oo0o.o0Ooo_.o0Oo.(array[num]);
					num += -1;
				}
				while (num >= 0);
			}
			O_0Oo00Oo0o.o_00.0.(ref result, ref array[0], 4);
			return result;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0011FBA8 File Offset: 0x0011DDA8
		private static void <<EMPTY_NAME>>(long[] A_0, long[] A_1)
		{
			new long[2];
			long num = A_0[0];
			long num2 = A_0[1];
			long a_ = A_1[0];
			long a_2 = A_1[1];
			long a_3 = A_1[2];
			long a_4 = A_1[3];
			int num3 = 32;
			for (int i = 1; i <= num3; i++)
			{
				long num4 = O_0Oo00Oo0o.o0.O__oO_.(num4, -1640531527L);
				long num5 = O_0Oo00Oo0o.o0.O__oO_.(O_0Oo00Oo0o.o_O0OO._00.(num2, 4), a_);
				long num6 = O_0Oo00Oo0o.o0.O__oO_.(num2, num4);
				long num7 = O_0Oo00Oo0o.o0Ooo_.o0Oo.(num2, 5);
				num7 = O_0Oo00Oo0o.o0.O__oO_.(num7, a_2);
				long num8 = num5 ^ num6;
				num8 ^= num7;
				num = O_0Oo00Oo0o.o0.O__oO_.(num, num8);
				long num9 = O_0Oo00Oo0o.o0.O__oO_.(O_0Oo00Oo0o.o_O0OO._00.(num, 4), a_3);
				num6 = O_0Oo00Oo0o.o0.O__oO_.(num, num4);
				num7 = O_0Oo00Oo0o.o0Ooo_.o0Oo.(num, 5);
				num7 = O_0Oo00Oo0o.o0.O__oO_.(num7, a_4);
				num8 = (num9 ^ num6 ^ num7);
				num2 = O_0Oo00Oo0o.o0.O__oO_.(num2, num8);
			}
			A_0[0] = num;
			A_0[1] = num2;
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0011FC84 File Offset: 0x0011DE84
		private static void <<EMPTY_NAME>>(long[] A_0, long[] A_1)
		{
			new long[2];
			long num = A_0[0];
			long num2 = A_0[1];
			long a_ = A_1[0];
			long a_2 = A_1[1];
			long a_3 = A_1[2];
			long a_4 = A_1[3];
			int num3 = 32;
			long num4 = O_0Oo00Oo0o.o_O0OO._00.(-1640531527L, 5);
			int num5 = num3;
			for (int i = 1; i <= num5; i++)
			{
				long num6 = O_0Oo00Oo0o.o0.O__oO_.(O_0Oo00Oo0o.o_O0OO._00.(num, 4), a_3);
				long num7 = O_0Oo00Oo0o.o0.O__oO_.(num, num4);
				long num8 = O_0Oo00Oo0o.o0Ooo_.o0Oo.(num, 5);
				num8 = O_0Oo00Oo0o.o0.O__oO_.(num8, a_4);
				long a_5 = num6 ^ num7 ^ num8;
				num2 = O_0Oo00Oo0o.O_.O0__O00.(num2, a_5);
				long num9 = O_0Oo00Oo0o.o0.O__oO_.(O_0Oo00Oo0o.o_O0OO._00.(num2, 4), a_);
				num7 = O_0Oo00Oo0o.o0.O__oO_.(num2, num4);
				num8 = O_0Oo00Oo0o.o0Ooo_.o0Oo.(num2, 5);
				num8 = O_0Oo00Oo0o.o0.O__oO_.(num8, a_2);
				a_5 = (num9 ^ num7 ^ num8);
				num = O_0Oo00Oo0o.O_.O0__O00.(num, a_5);
				num4 = O_0Oo00Oo0o.O_.O0__O00.(num4, -1640531527L);
			}
			A_0[0] = num;
			A_0[1] = num2;
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0011FD6C File Offset: 0x0011DF6C
		private static void <<EMPTY_NAME>>(long[] A_0, byte[] A_1)
		{
			A_0[0] = 0L;
			A_0[1] = 0L;
			int num = 0;
			do
			{
				A_0[0] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)A_1[num], num * 8) | A_0[0]);
				A_0[1] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)A_1[num + 4], num * 8) | A_0[1]);
				num++;
			}
			while (num <= 3);
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0011FDB8 File Offset: 0x0011DFB8
		private static void <<EMPTY_NAME>>(long[] A_0, byte[] A_1)
		{
			int num = 0;
			do
			{
				A_1[num] = (byte)(O_0Oo00Oo0o.o_.OO_o_O_.((int)A_0[0], num * 8) & 255);
				A_1[num + 4] = (byte)(O_0Oo00Oo0o.o_.OO_o_O_.((int)A_0[1], num * 8) & 255);
				num++;
			}
			while (num <= 3);
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0011FE00 File Offset: 0x0011E000
		public static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			int num = O_0Oo00Oo0o.lstrlenA(A_0) + 1;
			int num2;
			if (num < 8)
			{
				num2 = 8;
			}
			else
			{
				num2 = num;
			}
			byte[] array3 = new byte[num2 + 1];
			byte[] array4 = new byte[num2 + 1];
			O_0Oo00Oo0o.o_00.0.(ref array3[0], A_0, num);
			array3.CopyTo(array4, 0);
			int num3 = num2 - 8;
			for (int i = 0; i <= num3; i += 8)
			{
				int num4 = 0;
				do
				{
					array[num4] = array3[num4 + i];
					num4++;
				}
				while (num4 <= 7);
				O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(array, array2, A_1);
				num4 = 0;
				do
				{
					array4[num4 + i] = array2[num4];
					num4++;
				}
				while (num4 <= 7);
			}
			string text = "";
			int num5 = num2 - 1;
			for (int i = 0; i <= num5; i++)
			{
				text += array4[i].ToString("X2");
			}
			return text;
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x0011FEF4 File Offset: 0x0011E0F4
		private static void <<EMPTY_NAME>>(string A_0, long[] A_1)
		{
			long[] array = new long[17];
			int num = Strings.Len(A_0);
			int num2 = 0;
			int num3 = num;
			int i;
			for (i = 1; i <= num3; i += 2)
			{
				string a_ = Strings.Mid(A_0, i, 2);
				array[num2] = (long)O_0Oo00Oo0o.OO0oOO._o0_Oo.(a_);
				num2++;
			}
			i = 0;
			do
			{
				A_1[i] = 0L;
				i++;
			}
			while (i <= 3);
			i = 0;
			do
			{
				A_1[0] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)array[i], i * 8) | A_1[0]);
				A_1[1] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)array[i + 4], i * 8) | A_1[1]);
				A_1[2] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)array[i + 4 + 4], i * 8) | A_1[2]);
				A_1[3] = ((long)O_0Oo00Oo0o.ooO_.___ooO.((int)array[i + 4 + 4 + 4], i * 8) | A_1[3]);
				i++;
			}
			while (i <= 3);
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x0011FFAC File Offset: 0x0011E1AC
		public static void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, string A_2)
		{
			new byte[17];
			long[] a_ = new long[3];
			long[] a_2 = new long[5];
			O_0Oo00Oo0o.oo_oO000.o_.(A_2, a_2);
			O_0Oo00Oo0o.o.0o00.(a_, A_0);
			O_0Oo00Oo0o.oo.0oo_o0___oo.(a_, a_2);
			O_0Oo00Oo0o.oo_oO000.o_.(a_, A_1);
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x0011FFEC File Offset: 0x0011E1EC
		public static void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, string A_2)
		{
			new byte[17];
			long[] a_ = new long[3];
			long[] a_2 = new long[5];
			O_0Oo00Oo0o.oo_oO000.o_.(A_2, a_2);
			O_0Oo00Oo0o.o.0o00.(a_, A_0);
			O_0Oo00Oo0o.o_.oO.(a_, a_2);
			O_0Oo00Oo0o.oo_oO000.o_.(a_, A_1);
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x0012002C File Offset: 0x0011E22C
		public static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			int length = A_0.Length;
			if (length < 16)
			{
			}
			int num = (int)Math.Round((double)length / 2.0);
			byte[] array3 = new byte[num + 1];
			byte[] array4 = new byte[num + 1];
			int num2 = 0;
			int num3 = length;
			for (int i = 1; i <= num3; i += 2)
			{
				string a_ = A_0.Substring(i - 1, 2);
				array3[num2] = (byte)O_0Oo00Oo0o.OO0oOO._o0_Oo.(a_);
				num2++;
			}
			array3.CopyTo(array4, 0);
			int num4 = num - 8;
			for (int i = 0; i <= num4; i += 8)
			{
				num2 = 0;
				do
				{
					array[num2] = array3[num2 + i];
					num2++;
				}
				while (num2 <= 7);
				O_0Oo00Oo0o.O.0_0Oo_OO00_.(array, array2, A_1);
				num2 = 0;
				do
				{
					array4[num2 + i] = array2[num2];
					num2++;
				}
				while (num2 <= 7);
			}
			StringBuilder stringBuilder = new StringBuilder("", num);
			O_0Oo00Oo0o.o_00.0.(stringBuilder, ref array4[0], num);
			return stringBuilder.ToString();
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x00120130 File Offset: 0x0011E330
		private static long <<EMPTY_NAME>>(string A_0, ref byte[] A_1)
		{
			int num = Strings.Len(A_0);
			if (num < 16)
			{
			}
			long num2 = (long)Math.Round((double)num / 2.0);
			A_1 = new byte[(int)num2 + 1];
			int num3 = 0;
			int num4 = num;
			for (int i = 1; i <= num4; i += 2)
			{
				string a_ = Strings.Mid(A_0, i, 2);
				A_1[num3] = (byte)O_0Oo00Oo0o.OO0oOO._o0_Oo.(a_);
				num3++;
			}
			return num2;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x00120194 File Offset: 0x0011E394
		private static bool <<EMPTY_NAME>>(int A_0, ref byte[] A_1, short A_2)
		{
			byte[] array = new byte[513];
			int a_;
			bool result;
			if (O_0Oo00Oo0o.HidD_GetPreparsedData(A_0, ref a_))
			{
				O_0Oo00Oo0o.OO_OOo_00o_0O oo_OOo_00o_0O;
				if (O_0Oo00Oo0o.HidP_GetCaps(a_, ref oo_OOo_00o_0O) == 0)
				{
					O_0Oo00Oo0o.HidD_FreePreparsedData(a_);
				}
				else
				{
					bool flag = true;
					array[0] = 1;
					bool flag2 = O_0Oo00Oo0o.HidD_GetFeature(A_0, ref array[0], (int)oo_OOo_00o_0O.FeatureReportByteLength);
					if (flag2)
					{
						short num = A_2 - 1;
						for (short num2 = 0; num2 <= num; num2 += 1)
						{
							A_1[(int)num2] = array[(int)num2];
						}
					}
					flag = (flag && flag2);
					O_0Oo00Oo0o.HidD_FreePreparsedData(a_);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x00120218 File Offset: 0x0011E418
		private static bool <<EMPTY_NAME>>(int A_0, ref byte[] A_1, short A_2)
		{
			byte[] array = new byte[513];
			int a_;
			bool result;
			if (O_0Oo00Oo0o.HidD_GetPreparsedData(A_0, ref a_))
			{
				O_0Oo00Oo0o.OO_OOo_00o_0O oo_OOo_00o_0O;
				if (O_0Oo00Oo0o.HidP_GetCaps(a_, ref oo_OOo_00o_0O) == 0)
				{
					O_0Oo00Oo0o.HidD_FreePreparsedData(a_);
				}
				else
				{
					bool flag = true;
					array[0] = 2;
					short num = A_2 - 1;
					for (short num2 = 0; num2 <= num; num2 += 1)
					{
						array[(int)(num2 + 1)] = A_1[(int)(num2 + 1)];
					}
					bool flag2 = O_0Oo00Oo0o.HidD_SetFeature(A_0, ref array[0], (int)oo_OOo_00o_0O.FeatureReportByteLength);
					flag = (flag && flag2);
					O_0Oo00Oo0o.HidD_FreePreparsedData(a_);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x0012029C File Offset: 0x0011E49C
		private static bool <<EMPTY_NAME>>(short A_0, ref short A_1, ref StringBuilder A_2)
		{
			O_0Oo00Oo0o.o0OOo_ooOoO o0OOo_ooOoO;
			O_0Oo00Oo0o.HidD_GetHidGuid(ref o0OOo_ooOoO);
			int num = O_0Oo00Oo0o.SetupDiGetClassDevsA(ref o0OOo_ooOoO, 0, 0, 18);
			bool result;
			if (num != -1)
			{
				O_0Oo00Oo0o.Oo0O_O000 oo0O_O;
				oo0O_O.cbSize = Strings.Len(oo0O_O);
				int num2;
				while (O_0Oo00Oo0o.SetupDiEnumDeviceInterfaces(num, 0, ref o0OOo_ooOoO, num2, ref oo0O_O) && O_0Oo00Oo0o.GetLastError() != 259)
				{
					O_0Oo00Oo0o.OOO ooo;
					ooo.cbSize = 5;
					int num3;
					if (!O_0Oo00Oo0o.SetupDiGetDeviceInterfaceDetailA(num, ref oo0O_O, ref ooo, 300, ref num3, 0))
					{
						O_0Oo00Oo0o.SetupDiDestroyDeviceInfoList(num);
						return result;
					}
					A_2 = new StringBuilder(new string(ooo.DevicePath), 260);
					int num4 = O_0Oo00Oo0o.o_00.0.(A_2.ToString(), 0, 3, 0, 3, 0, 0);
					if (-1 != num4)
					{
						O_0Oo00Oo0o.Ooo_oOo0O_O ooo_oOo0O_O;
						if (O_0Oo00Oo0o.HidD_GetAttributes(num4, ref ooo_oOo0O_O) && (ooo_oOo0O_O.ProductID == -30878 & ooo_oOo0O_O.VendorID == 13961))
						{
							if (A_0 == A_1)
							{
								O_0Oo00Oo0o.SetupDiDestroyDeviceInfoList(num);
								O_0Oo00Oo0o.CloseHandle(num4);
								return true;
							}
							A_1 += 1;
						}
						O_0Oo00Oo0o.CloseHandle(num4);
					}
					num2++;
				}
				O_0Oo00Oo0o.SetupDiDestroyDeviceInfoList(num);
			}
			return result;
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x001203B4 File Offset: 0x0011E5B4
		private static int <<EMPTY_NAME>>(short A_0, ref string A_1)
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			short num;
			int result;
			if (!O_0Oo00Oo0o.oo_oO000.o_.(A_0, ref num, ref stringBuilder))
			{
				result = -92;
			}
			else
			{
				A_1 = stringBuilder.ToString();
				result = 0;
			}
			return result;
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x001203F0 File Offset: 0x0011E5F0
		private static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			short num = A_0;
			while (num <= 256)
			{
				short num2;
				int result;
				if (!O_0Oo00Oo0o.oo_oO000.o_.(num, ref num2, ref stringBuilder))
				{
					result = -92;
				}
				else
				{
					short num3 = (short)O_0Oo00Oo0o.o.0Ooo_.(A_1, A_3);
					if (num3 != 0)
					{
						result = (int)num3;
					}
					else
					{
						int num4;
						num3 = (short)O_0Oo00Oo0o.ooO.00oO_O.(ref num4, A_3);
						if (num3 != 0)
						{
							result = (int)num3;
						}
						else
						{
							if (num4 != A_2)
							{
								num += 1;
								continue;
							}
							A_3 = stringBuilder.ToString();
							result = 0;
						}
					}
				}
				return result;
			}
			return -92;
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x00120470 File Offset: 0x0011E670
		private static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			if (Strings.Len(A_1) < 1)
			{
				StringBuilder stringBuilder = new StringBuilder("", 260);
				short num;
				if (!O_0Oo00Oo0o.oo_oO000.o_.(0, ref num, ref stringBuilder))
				{
					return -92;
				}
				A_0 = O_0Oo00Oo0o.o_00.0.(stringBuilder.ToString(), -1073741824, 3, 0, 3, 128, 0);
				if (A_0 == -1)
				{
					return -92;
				}
			}
			else
			{
				A_0 = O_0Oo00Oo0o.o_00.0.(A_1, -1073741824, 3, 0, 3, 128, 0);
				if (A_0 == -1)
				{
					return -92;
				}
			}
			return 0;
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x001204F0 File Offset: 0x0011E6F0
		private static int <<EMPTY_NAME>>(ref byte A_0, ref byte A_1, ref byte A_2, ref byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array, 5))
			{
				O_0Oo00Oo0o.CloseHandle(a_);
				result = -93;
			}
			else
			{
				O_0Oo00Oo0o.CloseHandle(a_);
				A_0 = array[0];
				A_1 = array[1];
				A_2 = array[2];
				A_3 = array[3];
				result = 0;
			}
			return result;
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x0012054C File Offset: 0x0011E74C
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 3;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 5))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x001205A8 File Offset: 0x0011E7A8
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 4;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 5))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x00120604 File Offset: 0x0011E804
		private static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_1) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 1;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 1))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 1))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					A_0 = (short)array2[0];
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x00120674 File Offset: 0x0011E874
		private static int <<EMPTY_NAME>>(ref int A_0, ref int A_1, string A_2)
		{
			int[] array = new int[9];
			byte[] array2 = new byte[26];
			byte[] array3 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array2[1] = 2;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array2, 1))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array3, 8))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					array[0] = (int)array3[0];
					array[1] = (int)array3[1];
					array[2] = (int)array3[2];
					array[3] = (int)array3[3];
					array[4] = (int)array3[4];
					array[5] = (int)array3[5];
					array[6] = (int)array3[6];
					array[7] = (int)array3[7];
					A_0 = (array[3] | array[2] << 8 | array[1] << 16 | array[0] << 24);
					A_1 = (array[7] | array[6] << 8 | array[5] << 16 | array[4] << 24);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x00120754 File Offset: 0x0011E954
		private static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, ref byte[] A_3, string A_4, short A_5)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else if (A_2 > 16)
			{
				result = -87;
			}
			else if (A_2 + A_1 > 495)
			{
				result = -88;
			}
			else
			{
				short num = (short)(A_1 >> 8) * 2;
				short num2 = A_1 & 255;
				int a_;
				if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 18;
					array[2] = (byte)num;
					array[3] = (byte)num2;
					array[4] = (byte)A_2;
					short num3 = 0;
					do
					{
						array[(int)(5 + num3)] = A_3[(int)num3];
						num3 += 1;
					}
					while (num3 <= 7);
					if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 13))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -93;
					}
					else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, A_2 + 1))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -94;
					}
					else
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						if (array2[0] != 0)
						{
							result = -83;
						}
						else
						{
							short num4 = A_2 - 1;
							for (num3 = 0; num3 <= num4; num3 += 1)
							{
								A_0[(int)(num3 + A_5)] = array2[(int)(num3 + 1)];
							}
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x0012086C File Offset: 0x0011EA6C
		private static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, ref byte[] A_3, string A_4, short A_5)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_2 > 8)
			{
				result = -87;
			}
			else if (A_1 + A_2 - 1 > 512 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				short num = (short)(A_1 >> 8) * 2;
				short num2 = A_1 & 255;
				int a_;
				if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 19;
					array[2] = (byte)num;
					array[3] = (byte)num2;
					array[4] = (byte)A_2;
					short num3 = 0;
					do
					{
						array[(int)(5 + num3)] = A_3[(int)num3];
						num3 += 1;
					}
					while (num3 <= 7);
					short num4 = A_2 - 1;
					for (num3 = 0; num3 <= num4; num3 += 1)
					{
						array[(int)(13 + num3)] = A_0[(int)(num3 + A_5)];
					}
					if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 13 + A_2))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -93;
					}
					else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -94;
					}
					else
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						if (array2[0] != 0)
						{
							result = -82;
						}
						else
						{
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x00120974 File Offset: 0x0011EB74
		private static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2, short A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 8;
				short num = 2;
				do
				{
					array[(int)num] = A_0[(int)(num - 2 + A_3)];
					num += 1;
				}
				while (num <= 9);
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					num = 0;
					do
					{
						A_1[(int)(num + A_3)] = array2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (array2[8] != 85)
					{
						result = -20;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x00120A1C File Offset: 0x0011EC1C
		private static int <<EMPTY_NAME>>(ref byte[] A_0, byte A_1, string A_2, short A_3)
		{
			byte[] array = new byte[31];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 9;
				array[2] = A_1;
				short num = 0;
				do
				{
					array[(int)(3 + num)] = A_0[(int)(num + A_3)];
					num += 1;
				}
				while (num <= 7);
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 11))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -94;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x00120AB0 File Offset: 0x0011ECB0
		private static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			byte b;
			byte b2;
			byte b3;
			byte b4;
			int result = O_0Oo00Oo0o.o0O.o_o_0.(ref b, ref b2, ref b3, ref b4, A_1);
			int num = (int)b;
			int num2 = (int)b2;
			int num3 = (int)b3;
			int num4 = (int)b4;
			A_0 = (num | num2 << 8 | num3 << 16 | num4 << 24);
			return result;
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x00120AEC File Offset: 0x0011ECEC
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return O_0Oo00Oo0o.ooO.00oO_O.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x00120B30 File Offset: 0x0011ED30
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return O_0Oo00Oo0o.o0Ooo_.o0Oo.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x00120B74 File Offset: 0x0011ED74
		public static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.oo_.Oo_0o0.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x00120BB4 File Offset: 0x0011EDB4
		public static int <<EMPTY_NAME>>(ref int A_0, ref int A_1, string A_2)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o_ooo0.__00oOO.(ref A_0, ref A_1, A_2);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00120BF4 File Offset: 0x0011EDF4
		public static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.ooO.00oO_O.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x00120C34 File Offset: 0x0011EE34
		public static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o.0Ooo_.(A_0, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x00120C74 File Offset: 0x0011EE74
		public static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 + A_2 - 1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				O_0Oo00Oo0o.oo_oO000.o_.(A_3, A_4, ref array);
				int num = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
				O_0Oo00Oo0o.WaitForSingleObject(num, -1);
				short num2 = A_1 % 16;
				short num3 = 16 - num2;
				if (num3 > A_2)
				{
					num3 = A_2;
				}
				int num6;
				int num7;
				if (num3 > 0)
				{
					short num4 = num3 / 8 - 1;
					short num5;
					for (num5 = 0; num5 <= num4; num5 += 1)
					{
						num6 = O_0Oo00Oo0o.o_.OO_o_O_.(ref A_0, A_1 + num5 * 8, 8, ref array, A_5, 8 * num5);
						if (num6 != 0)
						{
							int a_ = num;
							int a_2 = 1;
							num7 = 0;
							O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num7);
							O_0Oo00Oo0o.CloseHandle(num);
							return num6;
						}
					}
					if (num3 - 8 * num5 > 0)
					{
						num6 = O_0Oo00Oo0o.o_.OO_o_O_.(ref A_0, A_1 + num5 * 8, num3 - num5 * 8, ref array, A_5, 8 * num5);
						if (num6 != 0)
						{
							int a_3 = num;
							int a_4 = 1;
							num7 = 0;
							O_0Oo00Oo0o.ReleaseSemaphore(a_3, a_4, ref num7);
							O_0Oo00Oo0o.CloseHandle(num);
							return num6;
						}
					}
				}
				A_2 -= num3;
				A_1 += num3;
				if (A_2 > 0)
				{
					short num8 = A_2 / 8 - 1;
					short num5;
					for (num5 = 0; num5 <= num8; num5 += 1)
					{
						num6 = O_0Oo00Oo0o.o_.OO_o_O_.(ref A_0, A_1 + num5 * 8, 8, ref array, A_5, num3 + 8 * num5);
						if (num6 != 0)
						{
							int a_5 = num;
							int a_6 = 1;
							num7 = 0;
							O_0Oo00Oo0o.ReleaseSemaphore(a_5, a_6, ref num7);
							O_0Oo00Oo0o.CloseHandle(num);
							return num6;
						}
					}
					if (A_2 - 8 * num5 > 0)
					{
						num6 = O_0Oo00Oo0o.o_.OO_o_O_.(ref A_0, A_1 + num5 * 8, A_2 - num5 * 8, ref array, A_5, num3 + 8 * num5);
						if (num6 != 0)
						{
							int a_7 = num;
							int a_8 = 1;
							num7 = 0;
							O_0Oo00Oo0o.ReleaseSemaphore(a_7, a_8, ref num7);
							O_0Oo00Oo0o.CloseHandle(num);
							return num6;
						}
					}
				}
				int a_9 = num;
				int a_10 = 1;
				num7 = 0;
				O_0Oo00Oo0o.ReleaseSemaphore(a_9, a_10, ref num7);
				O_0Oo00Oo0o.CloseHandle(num);
				result = num6;
			}
			return result;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x00120E40 File Offset: 0x0011F040
		public static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 + A_2 - 1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				O_0Oo00Oo0o.oo_oO000.o_.(A_3, A_4, ref array);
				int num = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
				O_0Oo00Oo0o.WaitForSingleObject(num, -1);
				short num2 = A_2 / 16 - 1;
				short num3;
				int num4;
				int num5;
				for (num3 = 0; num3 <= num2; num3 += 1)
				{
					num4 = O_0Oo00Oo0o.o0O_oo_0O000._.(ref A_0, A_1 + num3 * 16, 16, ref array, A_5, num3 * 16);
					if (num4 != 0)
					{
						int a_ = num;
						int a_2 = 1;
						num5 = 0;
						O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num5);
						O_0Oo00Oo0o.CloseHandle(num);
						return num4;
					}
				}
				if (A_2 - 16 * num3 > 0)
				{
					num4 = O_0Oo00Oo0o.o0O_oo_0O000._.(ref A_0, A_1 + num3 * 16, A_2 - 16 * num3, ref array, A_5, 16 * num3);
					if (num4 != 0)
					{
						int a_3 = num;
						int a_4 = 1;
						num5 = 0;
						O_0Oo00Oo0o.ReleaseSemaphore(a_3, a_4, ref num5);
						O_0Oo00Oo0o.CloseHandle(num);
						return num4;
					}
				}
				int a_5 = num;
				int a_6 = 1;
				num5 = 0;
				O_0Oo00Oo0o.ReleaseSemaphore(a_5, a_6, ref num5);
				O_0Oo00Oo0o.CloseHandle(num);
				result = num4;
			}
			return result;
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x00120F40 File Offset: 0x0011F140
		public static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o_ooo0.__00oOO.(A_0, A_1, A_2, ref A_3);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x00120F80 File Offset: 0x0011F180
		public static int <<EMPTY_NAME>>(short A_0, ref string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o_ooo0.__00oOO.(A_0, ref A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x00120FC0 File Offset: 0x0011F1C0
		public static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.Oo_.__oo00oo.(A_0, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x00121000 File Offset: 0x0011F200
		private static string <<EMPTY_NAME>>(string A_0)
		{
			for (short num = (short)Strings.Len(A_0); num <= 7; num += 1)
			{
				A_0 = "0" + A_0;
			}
			return A_0;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x00121030 File Offset: 0x0011F230
		private static void <<EMPTY_NAME>>(string A_0, string A_1, ref byte[] A_2)
		{
			A_0 = O_0Oo00Oo0o.O.0_00.(A_0);
			A_1 = O_0Oo00Oo0o.O.0_00.(A_1);
			short num = 0;
			do
			{
				A_2[(int)num] = (byte)O_0Oo00Oo0o.OO0oOO._o0_Oo.(Strings.Mid(A_0, (int)(1 + num * 2), 2));
				num += 1;
			}
			while (num <= 3);
			num = 0;
			do
			{
				A_2[(int)(num + 4)] = (byte)O_0Oo00Oo0o.OO0oOO._o0_Oo.(Strings.Mid(A_1, (int)(1 + num * 2), 2));
				num += 1;
			}
			while (num <= 3);
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x00121094 File Offset: 0x0011F294
		public static int <<EMPTY_NAME>>(ref byte A_0, int A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array);
				int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
				O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
				int num = O_0Oo00Oo0o.O_.O0__O00.(ref A_0, (short)A_1, ref array, A_4);
				int a_2 = 1;
				int num2 = 0;
				O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
				O_0Oo00Oo0o.CloseHandle(a_);
				result = num;
			}
			return result;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x00121100 File Offset: 0x0011F300
		private static int <<EMPTY_NAME>>(ref byte A_0, short A_1, ref byte[] A_2, string A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				byte b = 128;
				if (A_1 > 255)
				{
					b = 160;
					A_1 -= 256;
				}
				int a_;
				if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_3) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 16;
					array[2] = b;
					array[3] = (byte)A_1;
					array[4] = (byte)A_1;
					short num = 0;
					do
					{
						array[(int)(5 + num)] = A_2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 13))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -93;
					}
					else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -94;
					}
					else
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						if (array2[0] != 83)
						{
							result = -83;
						}
						else
						{
							A_0 = array2[1];
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x001211DC File Offset: 0x0011F3DC
		public static int <<EMPTY_NAME>>(byte A_0, int A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 > 495 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array);
				int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
				O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
				int num = O_0Oo00Oo0o.O_.O0__O00.(A_0, (short)A_1, ref array, A_4);
				int a_2 = 1;
				int num2 = 0;
				O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
				O_0Oo00Oo0o.CloseHandle(a_);
				result = num;
			}
			return result;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x00121248 File Offset: 0x0011F448
		private static int <<EMPTY_NAME>>(byte A_0, short A_1, ref byte[] A_2, string A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_1 > 511 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				byte b = 64;
				if (A_1 > 255)
				{
					b = 96;
					A_1 -= 256;
				}
				int a_;
				if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_3) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 17;
					array[2] = b;
					array[3] = (byte)A_1;
					array[4] = A_0;
					short num = 0;
					do
					{
						array[(int)(5 + num)] = A_2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 13))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -93;
					}
					else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						result = -94;
					}
					else
					{
						O_0Oo00Oo0o.CloseHandle(a_);
						if (array2[1] != 1)
						{
							result = -82;
						}
						else
						{
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x00121318 File Offset: 0x0011F518
		public static int <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, A_1, ref array);
			O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array2);
			short a_ = 496;
			int a_2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_2, -1);
			int result = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, a_, 8, ref array, A_4, 0);
			int a_3 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_2, a_3, ref num);
			O_0Oo00Oo0o.CloseHandle(a_2);
			return result;
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x00121388 File Offset: 0x0011F588
		public static int <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, A_1, ref array);
			O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array2);
			short a_ = 504;
			int a_2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_2, -1);
			int result = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, a_, 8, ref array, A_4, 0);
			int a_3 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_2, a_3, ref num);
			O_0Oo00Oo0o.CloseHandle(a_2);
			return result;
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x001213F8 File Offset: 0x0011F5F8
		public static int <<EMPTY_NAME>>(string A_0, short A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 < 0)
			{
				result = -81;
			}
			else
			{
				O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array);
				short num = (short)O_0Oo00Oo0o.lstrlenA(A_0);
				byte[] array2 = new byte[(int)(num + 1)];
				O_0Oo00Oo0o.o_00.0.(ref array2[0], A_0, (int)num);
				if (A_1 + num > 495)
				{
					result = -47;
				}
				else
				{
					int num2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
					O_0Oo00Oo0o.WaitForSingleObject(num2, -1);
					short num3 = A_1 % 16;
					short num4 = 16 - num3;
					if (num4 > num)
					{
						num4 = num;
					}
					int num7;
					int num8;
					if (num4 > 0)
					{
						short num5 = num4 / 8 - 1;
						short num6;
						for (num6 = 0; num6 <= num5; num6 += 1)
						{
							num7 = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, A_1 + num6 * 8, 8, ref array, A_4, num6 * 8);
							if (num7 != 0)
							{
								int a_ = num2;
								int a_2 = 1;
								num8 = 0;
								O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num8);
								O_0Oo00Oo0o.CloseHandle(num2);
								return num7;
							}
						}
						if (num4 - 8 * num6 > 0)
						{
							num7 = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, A_1 + num6 * 8, num4 - num6 * 8, ref array, A_4, 8 * num6);
							if (num7 != 0)
							{
								int a_3 = num2;
								int a_4 = 1;
								num8 = 0;
								O_0Oo00Oo0o.ReleaseSemaphore(a_3, a_4, ref num8);
								O_0Oo00Oo0o.CloseHandle(num2);
								return num7;
							}
						}
					}
					num -= num4;
					A_1 += num4;
					if (num > 0)
					{
						short num9 = num / 8 - 1;
						short num6;
						for (num6 = 0; num6 <= num9; num6 += 1)
						{
							num7 = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, A_1 + num6 * 8, 8, ref array, A_4, num4 + num6 * 8);
							if (num7 != 0)
							{
								int a_5 = num2;
								int a_6 = 1;
								num8 = 0;
								O_0Oo00Oo0o.ReleaseSemaphore(a_5, a_6, ref num8);
								O_0Oo00Oo0o.CloseHandle(num2);
								return num7;
							}
						}
						if (num - 8 * num6 > 0)
						{
							num7 = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, A_1 + num6 * 8, num - num6 * 8, ref array, A_4, num4 + 8 * num6);
							if (num7 != 0)
							{
								int a_7 = num2;
								int a_8 = 1;
								num8 = 0;
								O_0Oo00Oo0o.ReleaseSemaphore(a_7, a_8, ref num8);
								O_0Oo00Oo0o.CloseHandle(num2);
								return num7;
							}
						}
					}
					int a_9 = num2;
					int a_10 = 1;
					num8 = 0;
					O_0Oo00Oo0o.ReleaseSemaphore(a_9, a_10, ref num8);
					O_0Oo00Oo0o.CloseHandle(num2);
					result = num7;
				}
			}
			return result;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x001215F4 File Offset: 0x0011F7F4
		public static short <<EMPTY_NAME>>(ref string A_0, short A_1, int A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[A_2 + 1];
			O_0Oo00Oo0o.oo_oO000.o_.(A_3, A_4, ref array);
			short result;
			if (A_1 < 0)
			{
				result = -81;
			}
			else if ((short)((int)A_1 + A_2) > 495)
			{
				result = -47;
			}
			else
			{
				int num = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
				O_0Oo00Oo0o.WaitForSingleObject(num, -1);
				short num2 = (short)(A_2 / 16 - 1);
				short num3;
				int num4;
				int num5;
				for (num3 = 0; num3 <= num2; num3 += 1)
				{
					num4 = O_0Oo00Oo0o.o0O_oo_0O000._.(ref array2, A_1 + num3 * 16, 16, ref array, A_5, num3 * 16);
					if (num4 != 0)
					{
						int a_ = num;
						int a_2 = 1;
						num5 = 0;
						O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num5);
						O_0Oo00Oo0o.CloseHandle(num);
						return (short)num4;
					}
				}
				if (A_2 - (int)(16 * num3) > 0)
				{
					num4 = O_0Oo00Oo0o.o0O_oo_0O000._.(ref array2, A_1 + num3 * 16, (short)(A_2 - (int)(16 * num3)), ref array, A_5, 16 * num3);
					if (num4 != 0)
					{
						int a_3 = num;
						int a_4 = 1;
						num5 = 0;
						O_0Oo00Oo0o.ReleaseSemaphore(a_3, a_4, ref num5);
						O_0Oo00Oo0o.CloseHandle(num);
						return (short)num4;
					}
				}
				int a_5 = num;
				int a_6 = 1;
				num5 = 0;
				O_0Oo00Oo0o.ReleaseSemaphore(a_5, a_6, ref num5);
				O_0Oo00Oo0o.CloseHandle(num);
				StringBuilder stringBuilder = new StringBuilder("", A_2);
				short num6 = (short)A_2;
				for (num3 = 1; num3 <= num6; num3 += 1)
				{
					stringBuilder.Append(0);
				}
				O_0Oo00Oo0o.o_00.0.(stringBuilder, ref array2[0], A_2);
				A_0 = stringBuilder.ToString();
				result = (short)num4;
			}
			return result;
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x00121750 File Offset: 0x0011F950
		public static int <<EMPTY_NAME>>(string A_0, string A_1)
		{
			new byte[9];
			byte[] array;
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, ref array);
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int num = O_0Oo00Oo0o.o_ooo0.__00oOO.(ref array, 0, A_1, 8);
			if (num == 0)
			{
				num = O_0Oo00Oo0o.o_ooo0.__00oOO.(ref array, 1, A_1, 0);
			}
			int a_2 = 1;
			int num2 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
			O_0Oo00Oo0o.CloseHandle(a_);
			return num;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x001217B0 File Offset: 0x0011F9B0
		public static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o_O0OO._00.(ref A_0, ref A_1, A_2, 0);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x001217F0 File Offset: 0x0011F9F0
		public static int <<EMPTY_NAME>>(string A_0, ref string A_1, string A_2)
		{
			int num = O_0Oo00Oo0o.lstrlenA(A_0) + 1;
			int a_ = num;
			if (num < 8)
			{
				num = 8;
			}
			else
			{
				num = num;
			}
			byte[] array = new byte[num + 1];
			byte[] array2 = new byte[num + 1];
			O_0Oo00Oo0o.o_00.0.(ref array[0], A_0, a_);
			array.CopyTo(array2, 0);
			int num2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(num2, -1);
			int num3 = num - 8;
			int num4;
			for (int i = 0; i <= num3; i += 8)
			{
				num4 = O_0Oo00Oo0o.o_O0OO._00.(ref array, ref array2, A_2, (short)i);
				if (num4 != 0)
				{
					break;
				}
			}
			int a_2 = num2;
			int a_3 = 1;
			int num5 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_2, a_3, ref num5);
			O_0Oo00Oo0o.CloseHandle(num2);
			A_1 = "";
			num5 = num - 1;
			for (int i = 0; i <= num5; i++)
			{
				A_1 += array2[i].ToString("X2");
			}
			return num4;
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x001218CC File Offset: 0x0011FACC
		public static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int num = O_0Oo00Oo0o.o.0Ooo_.(A_0, A_2);
			if (num == 0)
			{
				num = O_0Oo00Oo0o.ooO.00oO_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
			O_0Oo00Oo0o.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x00121914 File Offset: 0x0011FB14
		public static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int num = O_0Oo00Oo0o.Oo_.__oo00oo.(A_0, A_2);
			if (num == 0)
			{
				num = O_0Oo00Oo0o.ooO.00oO_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
			O_0Oo00Oo0o.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x0012195C File Offset: 0x0011FB5C
		public static int <<EMPTY_NAME>>(string A_0)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o0O.o_o_0.(A_0);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x00121998 File Offset: 0x0011FB98
		private static int <<EMPTY_NAME>>(string A_0)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_0) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 32;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x00121A0C File Offset: 0x0011FC0C
		public static int <<EMPTY_NAME>>(string A_0, string A_1)
		{
			new byte[9];
			byte[] array;
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, ref array);
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int num = O_0Oo00Oo0o.o0O.o_o_0.(ref array, 0, A_1, 8);
			if (num == 0)
			{
				num = O_0Oo00Oo0o.o0O.o_o_0.(ref array, 1, A_1, 0);
			}
			int a_2 = 1;
			int num2 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num2);
			O_0Oo00Oo0o.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x00121A6C File Offset: 0x0011FC6C
		public static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.oo_oO000.o_.(ref A_0, ref A_1, A_2, 0);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x00121AAC File Offset: 0x0011FCAC
		public static int <<EMPTY_NAME>>(string A_0, ref string A_1, string A_2)
		{
			int num = O_0Oo00Oo0o.lstrlenA(A_0) + 1;
			int a_ = num;
			if (num < 8)
			{
				num = 8;
			}
			else
			{
				num = num;
			}
			byte[] array = new byte[num + 1];
			byte[] array2 = new byte[num + 1];
			O_0Oo00Oo0o.o_00.0.(ref array[0], A_0, a_);
			array.CopyTo(array2, 0);
			int num2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(num2, -1);
			int num3 = num - 8;
			int num4;
			for (int i = 0; i <= num3; i += 8)
			{
				num4 = O_0Oo00Oo0o.oo_oO000.o_.(ref array, ref array2, A_2, (short)i);
				if (num4 != 0)
				{
					break;
				}
			}
			int a_2 = num2;
			int a_3 = 1;
			int num5 = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_2, a_3, ref num5);
			O_0Oo00Oo0o.CloseHandle(num2);
			A_1 = "";
			num5 = num - 1;
			for (int i = 0; i <= num5; i++)
			{
				A_1 += array2[i].ToString("X2");
			}
			return num4;
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x00121B88 File Offset: 0x0011FD88
		public static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.O.0_0Oo_OO00_.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x00121BC8 File Offset: 0x0011FDC8
		private static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2, short A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 12;
				short num = 2;
				do
				{
					array[(int)num] = A_0[(int)(num - 2 + A_3)];
					num += 1;
				}
				while (num <= 9);
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					num = 0;
					do
					{
						A_1[(int)(num + A_3)] = array2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (array2[8] != 85)
					{
						result = -20;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x00121C70 File Offset: 0x0011FE70
		private static int <<EMPTY_NAME>>(ref byte[] A_0, byte A_1, string A_2, short A_3)
		{
			byte[] array = new byte[31];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 13;
				array[2] = A_1;
				short num = 0;
				do
				{
					array[(int)(3 + num)] = A_0[(int)(num + A_3)];
					num += 1;
				}
				while (num <= 7);
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 11))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -94;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x00121D04 File Offset: 0x0011FF04
		private static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_1) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 5;
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 1))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 1))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					A_0 = (short)array2[0];
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x00121D74 File Offset: 0x0011FF74
		private static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, ref byte[] A_3, string A_4)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			int a_;
			if (A_2 > 8)
			{
				result = -87;
			}
			else if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 6;
				array[2] = 0;
				array[3] = 0;
				array[4] = (byte)A_2;
				short num = 0;
				do
				{
					array[(int)(5 + num)] = A_3[(int)num];
					num += 1;
				}
				while (num <= 7);
				short num2 = A_2 - 1;
				for (num = 0; num <= num2; num += 1)
				{
					array[(int)(13 + num)] = A_0[(int)num];
				}
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 13 + A_2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 2))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x00121E40 File Offset: 0x00120040
		public static int <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, A_1, ref array);
			O_0Oo00Oo0o.oo_oO000.o_.(A_2, A_3, ref array2);
			short a_ = 0;
			int a_2 = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_2, -1);
			int result = O_0Oo00Oo0o.o_.OO_o_O_.(ref array2, a_, 8, ref array, A_4);
			int a_3 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_2, a_3, ref num);
			O_0Oo00Oo0o.CloseHandle(a_2);
			return result;
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x00121EA8 File Offset: 0x001200A8
		private static int <<EMPTY_NAME>>(ref byte[] A_0, string A_1)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (O_0Oo00Oo0o.o000O.0Oo__.(ref a_, A_1) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 7;
				short num = 2;
				do
				{
					array[(int)num] = A_0[(int)(num - 2)];
					num += 1;
				}
				while (num <= 9);
				if (!O_0Oo00Oo0o.o_.oO.(a_, ref array, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else if (!O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(a_, ref array2, 9))
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					result = -93;
				}
				else
				{
					O_0Oo00Oo0o.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x00121F38 File Offset: 0x00120138
		public static int <<EMPTY_NAME>>(string A_0, string A_1)
		{
			byte[] array;
			O_0Oo00Oo0o.oo_oO000.o_.(A_0, ref array);
			int a_ = O_0Oo00Oo0o.o_00.0.(0, 1, 1, "ex_sim");
			O_0Oo00Oo0o.WaitForSingleObject(a_, -1);
			int result = O_0Oo00Oo0o.o0O.o_o_0.(ref array, A_1);
			int a_2 = 1;
			int num = 0;
			O_0Oo00Oo0o.ReleaseSemaphore(a_, a_2, ref num);
			O_0Oo00Oo0o.CloseHandle(a_);
			return result;
		}

		// Token: 0x04001052 RID: 4178
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04001053 RID: 4179
		private const short <<EMPTY_NAME>> = -30878;

		// Token: 0x04001054 RID: 4180
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04001055 RID: 4181
		private const short <<EMPTY_NAME>> = 16;

		// Token: 0x04001056 RID: 4182
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04001057 RID: 4183
		private const short <<EMPTY_NAME>> = 259;

		// Token: 0x04001058 RID: 4184
		private const int <<EMPTY_NAME>> = -2147483648;

		// Token: 0x04001059 RID: 4185
		private const int <<EMPTY_NAME>> = 1073741824;

		// Token: 0x0400105A RID: 4186
		private const short <<EMPTY_NAME>> = 1;

		// Token: 0x0400105B RID: 4187
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x0400105C RID: 4188
		private const short <<EMPTY_NAME>> = 3;

		// Token: 0x0400105D RID: 4189
		private const short <<EMPTY_NAME>> = 128;

		// Token: 0x0400105E RID: 4190
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x0400105F RID: 4191
		private const short <<EMPTY_NAME>> = 495;

		// Token: 0x04001060 RID: 4192
		private const long <<EMPTY_NAME>> = 4294967296L;

		// Token: 0x04001061 RID: 4193
		private const long <<EMPTY_NAME>> = 2147483647L;

		// Token: 0x04001062 RID: 4194
		private const long <<EMPTY_NAME>> = 2147483648L;

		// Token: 0x04001063 RID: 4195
		private const long <<EMPTY_NAME>> = -1640531527L;

		// Token: 0x04001064 RID: 4196
		private static long <<EMPTY_NAME>>;

		// Token: 0x020002D1 RID: 721
		private struct o0OOo_ooOoO
		{
			// Token: 0x04001065 RID: 4197
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public byte[] Data1;

			// Token: 0x04001066 RID: 4198
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] Data2;

			// Token: 0x04001067 RID: 4199
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] Data3;

			// Token: 0x04001068 RID: 4200
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public byte[] Data4;
		}

		// Token: 0x020002D2 RID: 722
		private struct Oo0O_O000
		{
			// Token: 0x04001069 RID: 4201
			public int cbSize;

			// Token: 0x0400106A RID: 4202
			public O_0Oo00Oo0o.o0OOo_ooOoO InterfaceClassGuid;

			// Token: 0x0400106B RID: 4203
			public int Flags;

			// Token: 0x0400106C RID: 4204
			public int Reserved;
		}

		// Token: 0x020002D3 RID: 723
		private struct O_0O_00O_o_
		{
			// Token: 0x0400106D RID: 4205
			public int cbSize;

			// Token: 0x0400106E RID: 4206
			public O_0Oo00Oo0o.o0OOo_ooOoO ClassGuid;

			// Token: 0x0400106F RID: 4207
			public int DevInst;

			// Token: 0x04001070 RID: 4208
			public int Reserved;
		}

		// Token: 0x020002D4 RID: 724
		private struct OOO
		{
			// Token: 0x04001071 RID: 4209
			public int cbSize;

			// Token: 0x04001072 RID: 4210
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] DevicePath;
		}

		// Token: 0x020002D5 RID: 725
		private struct Ooo_oOo0O_O
		{
			// Token: 0x04001073 RID: 4211
			public int Size;

			// Token: 0x04001074 RID: 4212
			public short VendorID;

			// Token: 0x04001075 RID: 4213
			public short ProductID;

			// Token: 0x04001076 RID: 4214
			public short VersionNumber;
		}

		// Token: 0x020002D6 RID: 726
		private struct OO_OOo_00o_0O
		{
			// Token: 0x04001077 RID: 4215
			public short Usage;

			// Token: 0x04001078 RID: 4216
			public short UsagePage;

			// Token: 0x04001079 RID: 4217
			public short InputReportByteLength;

			// Token: 0x0400107A RID: 4218
			public short OutputReportByteLength;

			// Token: 0x0400107B RID: 4219
			public short FeatureReportByteLength;

			// Token: 0x0400107C RID: 4220
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public short[] Reserved;

			// Token: 0x0400107D RID: 4221
			public short NumberLinkCollectionNodes;

			// Token: 0x0400107E RID: 4222
			public short NumberInputButtonCaps;

			// Token: 0x0400107F RID: 4223
			public short NumberInputValueCaps;

			// Token: 0x04001080 RID: 4224
			public short NumberInputDataIndices;

			// Token: 0x04001081 RID: 4225
			public short NumberOutputButtonCaps;

			// Token: 0x04001082 RID: 4226
			public short NumberOutputValueCaps;

			// Token: 0x04001083 RID: 4227
			public short NumberOutputDataIndices;

			// Token: 0x04001084 RID: 4228
			public short NumberFeatureButtonCaps;

			// Token: 0x04001085 RID: 4229
			public short NumberFeatureValueCaps;

			// Token: 0x04001086 RID: 4230
			public short NumberFeatureDataIndices;
		}
	}
}
