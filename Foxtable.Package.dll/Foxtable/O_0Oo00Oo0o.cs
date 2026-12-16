using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C0 RID: 704
	[StandardModule]
	internal sealed class O_0Oo00Oo0o
	{
		// Token: 0x0600257E RID: 9598
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(ref byte A_0, ref byte A_1, int A_2);

		// Token: 0x0600257F RID: 9599
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(ref byte A_0, string A_1, int A_2);

		// Token: 0x06002580 RID: 9600
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(StringBuilder A_0, ref byte A_1, int A_2);

		// Token: 0x06002581 RID: 9601
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetAttributes(int A_0, ref O_0Oo00Oo0o.Ooo_oOo0O_O A_1);

		// Token: 0x06002582 RID: 9602
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidD_GetHidGuid(ref O_0Oo00Oo0o.o0OOo_ooOoO A_0);

		// Token: 0x06002583 RID: 9603
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetPreparsedData(int A_0, ref int A_1);

		// Token: 0x06002584 RID: 9604
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidP_GetCaps(int A_0, ref O_0Oo00Oo0o.OO_OOo_00o_0O A_1);

		// Token: 0x06002585 RID: 9605
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_FreePreparsedData(int A_0);

		// Token: 0x06002586 RID: 9606
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_SetFeature(int A_0, ref byte A_1, int A_2);

		// Token: 0x06002587 RID: 9607
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetFeature(int A_0, ref byte A_1, int A_2);

		// Token: 0x06002588 RID: 9608
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern int SetupDiGetClassDevsA(ref O_0Oo00Oo0o.o0OOo_ooOoO A_0, int A_1, int A_2, int A_3);

		// Token: 0x06002589 RID: 9609
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiDestroyDeviceInfoList(int A_0);

		// Token: 0x0600258A RID: 9610
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiGetDeviceInterfaceDetailA(int A_0, ref O_0Oo00Oo0o.Oo0O_O000 A_1, ref O_0Oo00Oo0o.OOO A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x0600258B RID: 9611
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiEnumDeviceInterfaces(int A_0, int A_1, ref O_0Oo00Oo0o.o0OOo_ooOoO A_2, int A_3, ref O_0Oo00Oo0o.Oo0O_O000 A_4);

		// Token: 0x0600258C RID: 9612
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateFileA")]
		private static extern int <<EMPTY_NAME>>(string A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x0600258D RID: 9613
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int GetLastError();

		// Token: 0x0600258E RID: 9614
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "lstrcpyA")]
		private static extern int <<EMPTY_NAME>>(string A_0, ref byte A_1);

		// Token: 0x0600258F RID: 9615
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateSemaphoreA")]
		private static extern int <<EMPTY_NAME>>(int A_0, int A_1, int A_2, string A_3);

		// Token: 0x06002590 RID: 9616
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int WaitForSingleObject(int A_0, int A_1);

		// Token: 0x06002591 RID: 9617
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int ReleaseSemaphore(int A_0, int A_1, ref int A_2);

		// Token: 0x06002592 RID: 9618
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		public static extern int lstrlenA(string A_0);

		// Token: 0x06002593 RID: 9619
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		public static extern void <<EMPTY_NAME>>(ref byte A_0, ref int A_1, int A_2);

		// Token: 0x06002594 RID: 9620
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		public static extern void <<EMPTY_NAME>>(ref int A_0, ref byte A_1, int A_2);

		// Token: 0x06002595 RID: 9621
		[DllImport("kernel32.dll")]
		internal static extern int CreateFile(string A_0, uint A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x06002596 RID: 9622
		[DllImport("kernel32.dll")]
		internal static extern int CloseHandle(int A_0);

		// Token: 0x06002597 RID: 9623
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool ReadFile(int A_0, byte[] A_1, uint A_2, ref int A_3, uint A_4);

		// Token: 0x06002598 RID: 9624
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool WriteFile(int A_0, byte[] A_1, uint A_2, ref int A_3, uint A_4);

		// Token: 0x06002599 RID: 9625
		[DllImport("kernel32.dll")]
		internal static extern int WaitNamedPipe(string A_0, int A_1);

		// Token: 0x0600259A RID: 9626
		[DllImport("user32.dll")]
		internal static extern IntPtr FindWindow(string A_0, string A_1);

		// Token: 0x0600259B RID: 9627
		[DllImport("user32.dll")]
		internal static extern int GetWindowText(IntPtr A_0, StringBuilder A_1, int A_2);

		// Token: 0x0600259C RID: 9628
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int ShowWindow(IntPtr A_0, int A_1);

		// Token: 0x0600259D RID: 9629
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int CloseWindow(IntPtr A_0);

		// Token: 0x0600259E RID: 9630
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int DestroyWindow(IntPtr A_0);

		// Token: 0x0600259F RID: 9631
		[DllImport("Foxtable.core.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		internal static extern bool LoadRuntime();

		// Token: 0x060025A0 RID: 9632 RVA: 0x000FFC10 File Offset: 0x000FDE10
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

		// Token: 0x060025A1 RID: 9633 RVA: 0x000FFC8C File Offset: 0x000FDE8C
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

		// Token: 0x060025A2 RID: 9634 RVA: 0x000FFD38 File Offset: 0x000FDF38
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

		// Token: 0x060025A3 RID: 9635 RVA: 0x000FFE14 File Offset: 0x000FE014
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

		// Token: 0x060025A4 RID: 9636 RVA: 0x000FFE6C File Offset: 0x000FE06C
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

		// Token: 0x060025A5 RID: 9637 RVA: 0x000FFEBC File Offset: 0x000FE0BC
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(O_0Oo00Oo0o.o.OO_00. & 1L);
			byte b2 = (A_0 & 128) / 128;
			byte result = (A_0 & 127) * 2 | b;
			O_0Oo00Oo0o.o.OO_00. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000FFEF8 File Offset: 0x000FE0F8
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(O_0Oo00Oo0o.o.OO_00. & 128L);
			byte b2 = (A_0 & 1) * 128;
			byte result = A_0 / 2 | b;
			O_0Oo00Oo0o.o.OO_00. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x000FFF30 File Offset: 0x000FE130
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

		// Token: 0x060025A8 RID: 9640 RVA: 0x000FFFA4 File Offset: 0x000FE1A4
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

		// Token: 0x060025A9 RID: 9641 RVA: 0x00100018 File Offset: 0x000FE218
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

		// Token: 0x060025AA RID: 9642 RVA: 0x001000F4 File Offset: 0x000FE2F4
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

		// Token: 0x060025AB RID: 9643 RVA: 0x001001DC File Offset: 0x000FE3DC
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

		// Token: 0x060025AC RID: 9644 RVA: 0x00100228 File Offset: 0x000FE428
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

		// Token: 0x060025AD RID: 9645 RVA: 0x00100270 File Offset: 0x000FE470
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

		// Token: 0x060025AE RID: 9646 RVA: 0x00100364 File Offset: 0x000FE564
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

		// Token: 0x060025AF RID: 9647 RVA: 0x0010041C File Offset: 0x000FE61C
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

		// Token: 0x060025B0 RID: 9648 RVA: 0x0010045C File Offset: 0x000FE65C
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

		// Token: 0x060025B1 RID: 9649 RVA: 0x0010049C File Offset: 0x000FE69C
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

		// Token: 0x060025B2 RID: 9650 RVA: 0x001005A0 File Offset: 0x000FE7A0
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

		// Token: 0x060025B3 RID: 9651 RVA: 0x00100604 File Offset: 0x000FE804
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

		// Token: 0x060025B4 RID: 9652 RVA: 0x00100688 File Offset: 0x000FE888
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

		// Token: 0x060025B5 RID: 9653 RVA: 0x0010070C File Offset: 0x000FE90C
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

		// Token: 0x060025B6 RID: 9654 RVA: 0x00100824 File Offset: 0x000FEA24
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

		// Token: 0x060025B7 RID: 9655 RVA: 0x00100860 File Offset: 0x000FEA60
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

		// Token: 0x060025B8 RID: 9656 RVA: 0x001008E0 File Offset: 0x000FEAE0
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

		// Token: 0x060025B9 RID: 9657 RVA: 0x00100960 File Offset: 0x000FEB60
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

		// Token: 0x060025BA RID: 9658 RVA: 0x001009BC File Offset: 0x000FEBBC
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

		// Token: 0x060025BB RID: 9659 RVA: 0x00100A18 File Offset: 0x000FEC18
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

		// Token: 0x060025BC RID: 9660 RVA: 0x00100A74 File Offset: 0x000FEC74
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

		// Token: 0x060025BD RID: 9661 RVA: 0x00100AE4 File Offset: 0x000FECE4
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

		// Token: 0x060025BE RID: 9662 RVA: 0x00100BC4 File Offset: 0x000FEDC4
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

		// Token: 0x060025BF RID: 9663 RVA: 0x00100CDC File Offset: 0x000FEEDC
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

		// Token: 0x060025C0 RID: 9664 RVA: 0x00100DE4 File Offset: 0x000FEFE4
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

		// Token: 0x060025C1 RID: 9665 RVA: 0x00100E8C File Offset: 0x000FF08C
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

		// Token: 0x060025C2 RID: 9666 RVA: 0x00100F20 File Offset: 0x000FF120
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

		// Token: 0x060025C3 RID: 9667 RVA: 0x00100F5C File Offset: 0x000FF15C
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return O_0Oo00Oo0o.ooO.00oO_O.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00100FA0 File Offset: 0x000FF1A0
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return O_0Oo00Oo0o.o0Ooo_.o0Oo.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00100FE4 File Offset: 0x000FF1E4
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

		// Token: 0x060025C6 RID: 9670 RVA: 0x00101024 File Offset: 0x000FF224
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

		// Token: 0x060025C7 RID: 9671 RVA: 0x00101064 File Offset: 0x000FF264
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

		// Token: 0x060025C8 RID: 9672 RVA: 0x001010A4 File Offset: 0x000FF2A4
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

		// Token: 0x060025C9 RID: 9673 RVA: 0x001010E4 File Offset: 0x000FF2E4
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

		// Token: 0x060025CA RID: 9674 RVA: 0x001012B0 File Offset: 0x000FF4B0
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

		// Token: 0x060025CB RID: 9675 RVA: 0x001013B0 File Offset: 0x000FF5B0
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

		// Token: 0x060025CC RID: 9676 RVA: 0x001013F0 File Offset: 0x000FF5F0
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

		// Token: 0x060025CD RID: 9677 RVA: 0x00101430 File Offset: 0x000FF630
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

		// Token: 0x060025CE RID: 9678 RVA: 0x00101470 File Offset: 0x000FF670
		private static string <<EMPTY_NAME>>(string A_0)
		{
			for (short num = (short)Strings.Len(A_0); num <= 7; num += 1)
			{
				A_0 = "0" + A_0;
			}
			return A_0;
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x001014A0 File Offset: 0x000FF6A0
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

		// Token: 0x060025D0 RID: 9680 RVA: 0x00101504 File Offset: 0x000FF704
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

		// Token: 0x060025D1 RID: 9681 RVA: 0x00101570 File Offset: 0x000FF770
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

		// Token: 0x060025D2 RID: 9682 RVA: 0x0010164C File Offset: 0x000FF84C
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

		// Token: 0x060025D3 RID: 9683 RVA: 0x001016B8 File Offset: 0x000FF8B8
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

		// Token: 0x060025D4 RID: 9684 RVA: 0x00101788 File Offset: 0x000FF988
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

		// Token: 0x060025D5 RID: 9685 RVA: 0x001017F8 File Offset: 0x000FF9F8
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

		// Token: 0x060025D6 RID: 9686 RVA: 0x00101868 File Offset: 0x000FFA68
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

		// Token: 0x060025D7 RID: 9687 RVA: 0x00101A64 File Offset: 0x000FFC64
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

		// Token: 0x060025D8 RID: 9688 RVA: 0x00101BC0 File Offset: 0x000FFDC0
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

		// Token: 0x060025D9 RID: 9689 RVA: 0x00101C20 File Offset: 0x000FFE20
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

		// Token: 0x060025DA RID: 9690 RVA: 0x00101C60 File Offset: 0x000FFE60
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

		// Token: 0x060025DB RID: 9691 RVA: 0x00101D3C File Offset: 0x000FFF3C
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

		// Token: 0x060025DC RID: 9692 RVA: 0x00101D84 File Offset: 0x000FFF84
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

		// Token: 0x060025DD RID: 9693 RVA: 0x00101DCC File Offset: 0x000FFFCC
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

		// Token: 0x060025DE RID: 9694 RVA: 0x00101E08 File Offset: 0x00100008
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

		// Token: 0x060025DF RID: 9695 RVA: 0x00101E7C File Offset: 0x0010007C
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

		// Token: 0x060025E0 RID: 9696 RVA: 0x00101EDC File Offset: 0x001000DC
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

		// Token: 0x060025E1 RID: 9697 RVA: 0x00101F1C File Offset: 0x0010011C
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

		// Token: 0x060025E2 RID: 9698 RVA: 0x00101FF8 File Offset: 0x001001F8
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

		// Token: 0x060025E3 RID: 9699 RVA: 0x00102038 File Offset: 0x00100238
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

		// Token: 0x060025E4 RID: 9700 RVA: 0x001020E0 File Offset: 0x001002E0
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

		// Token: 0x060025E5 RID: 9701 RVA: 0x00102174 File Offset: 0x00100374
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

		// Token: 0x060025E6 RID: 9702 RVA: 0x001021E4 File Offset: 0x001003E4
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

		// Token: 0x060025E7 RID: 9703 RVA: 0x001022B0 File Offset: 0x001004B0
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

		// Token: 0x060025E8 RID: 9704 RVA: 0x00102318 File Offset: 0x00100518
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

		// Token: 0x060025E9 RID: 9705 RVA: 0x001023A8 File Offset: 0x001005A8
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

		// Token: 0x04000F6D RID: 3949
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04000F6E RID: 3950
		private const short <<EMPTY_NAME>> = -30878;

		// Token: 0x04000F6F RID: 3951
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04000F70 RID: 3952
		private const short <<EMPTY_NAME>> = 16;

		// Token: 0x04000F71 RID: 3953
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04000F72 RID: 3954
		private const short <<EMPTY_NAME>> = 259;

		// Token: 0x04000F73 RID: 3955
		private const int <<EMPTY_NAME>> = -2147483648;

		// Token: 0x04000F74 RID: 3956
		private const int <<EMPTY_NAME>> = 1073741824;

		// Token: 0x04000F75 RID: 3957
		private const short <<EMPTY_NAME>> = 1;

		// Token: 0x04000F76 RID: 3958
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04000F77 RID: 3959
		private const short <<EMPTY_NAME>> = 3;

		// Token: 0x04000F78 RID: 3960
		private const short <<EMPTY_NAME>> = 128;

		// Token: 0x04000F79 RID: 3961
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04000F7A RID: 3962
		private const short <<EMPTY_NAME>> = 495;

		// Token: 0x04000F7B RID: 3963
		private const long <<EMPTY_NAME>> = 4294967296L;

		// Token: 0x04000F7C RID: 3964
		private const long <<EMPTY_NAME>> = 2147483647L;

		// Token: 0x04000F7D RID: 3965
		private const long <<EMPTY_NAME>> = 2147483648L;

		// Token: 0x04000F7E RID: 3966
		private const long <<EMPTY_NAME>> = -1640531527L;

		// Token: 0x04000F7F RID: 3967
		private static long <<EMPTY_NAME>>;

		// Token: 0x020002C1 RID: 705
		private struct o0OOo_ooOoO
		{
			// Token: 0x04000F80 RID: 3968
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public byte[] Data1;

			// Token: 0x04000F81 RID: 3969
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] Data2;

			// Token: 0x04000F82 RID: 3970
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] Data3;

			// Token: 0x04000F83 RID: 3971
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public byte[] Data4;
		}

		// Token: 0x020002C2 RID: 706
		private struct Oo0O_O000
		{
			// Token: 0x04000F84 RID: 3972
			public int cbSize;

			// Token: 0x04000F85 RID: 3973
			public O_0Oo00Oo0o.o0OOo_ooOoO InterfaceClassGuid;

			// Token: 0x04000F86 RID: 3974
			public int Flags;

			// Token: 0x04000F87 RID: 3975
			public int Reserved;
		}

		// Token: 0x020002C3 RID: 707
		private struct O_0O_00O_o_
		{
			// Token: 0x04000F88 RID: 3976
			public int cbSize;

			// Token: 0x04000F89 RID: 3977
			public O_0Oo00Oo0o.o0OOo_ooOoO ClassGuid;

			// Token: 0x04000F8A RID: 3978
			public int DevInst;

			// Token: 0x04000F8B RID: 3979
			public int Reserved;
		}

		// Token: 0x020002C4 RID: 708
		private struct OOO
		{
			// Token: 0x04000F8C RID: 3980
			public int cbSize;

			// Token: 0x04000F8D RID: 3981
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] DevicePath;
		}

		// Token: 0x020002C5 RID: 709
		private struct Ooo_oOo0O_O
		{
			// Token: 0x04000F8E RID: 3982
			public int Size;

			// Token: 0x04000F8F RID: 3983
			public short VendorID;

			// Token: 0x04000F90 RID: 3984
			public short ProductID;

			// Token: 0x04000F91 RID: 3985
			public short VersionNumber;
		}

		// Token: 0x020002C6 RID: 710
		private struct OO_OOo_00o_0O
		{
			// Token: 0x04000F92 RID: 3986
			public short Usage;

			// Token: 0x04000F93 RID: 3987
			public short UsagePage;

			// Token: 0x04000F94 RID: 3988
			public short InputReportByteLength;

			// Token: 0x04000F95 RID: 3989
			public short OutputReportByteLength;

			// Token: 0x04000F96 RID: 3990
			public short FeatureReportByteLength;

			// Token: 0x04000F97 RID: 3991
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public short[] Reserved;

			// Token: 0x04000F98 RID: 3992
			public short NumberLinkCollectionNodes;

			// Token: 0x04000F99 RID: 3993
			public short NumberInputButtonCaps;

			// Token: 0x04000F9A RID: 3994
			public short NumberInputValueCaps;

			// Token: 0x04000F9B RID: 3995
			public short NumberInputDataIndices;

			// Token: 0x04000F9C RID: 3996
			public short NumberOutputButtonCaps;

			// Token: 0x04000F9D RID: 3997
			public short NumberOutputValueCaps;

			// Token: 0x04000F9E RID: 3998
			public short NumberOutputDataIndices;

			// Token: 0x04000F9F RID: 3999
			public short NumberFeatureButtonCaps;

			// Token: 0x04000FA0 RID: 4000
			public short NumberFeatureValueCaps;

			// Token: 0x04000FA1 RID: 4001
			public short NumberFeatureDataIndices;
		}
	}
}
