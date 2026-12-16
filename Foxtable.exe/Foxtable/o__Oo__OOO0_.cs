using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044B RID: 1099
	[StandardModule]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class o__Oo__OOO0_
	{
		// Token: 0x06004A1A RID: 18970
		[DllImport("Foxtable.IO.dll")]
		private static extern int FileEncrypt(string A_0, string A_1, string A_2);

		// Token: 0x06004A1B RID: 18971
		[DllImport("Foxtable.IO.dll")]
		private static extern int FileDecrypt(string A_0, string A_1, string A_2);

		// Token: 0x06004A1C RID: 18972
		[DllImport("Foxtable.IO.dll")]
		private static extern int CRCFileCheck(string A_0, StringBuilder A_1);

		// Token: 0x06004A1D RID: 18973
		[DllImport("Foxtable.IO.dll")]
		private static extern int CRC32(string A_0, int A_1, StringBuilder A_2);

		// Token: 0x06004A1E RID: 18974 RVA: 0x0020CCD4 File Offset: 0x0020AED4
		[o_00__("0352")]
		public static string MD5Encrypt(string strToHash)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(strToHash);
			byte[] inArray = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x0020CD0C File Offset: 0x0020AF0C
		public static string MD5(string strToHash)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.ASCII.GetBytes(strToHash);
			byte[] value = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return BitConverter.ToString(value).Replace("-", "");
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x0020CD52 File Offset: 0x0020AF52
		[o_00__("0350")]
		public static string EncryptText(string Text, string Key, string IV)
		{
			return new OoO0O_OOoOO(Key, IV).Oo0o.0o_O.(Text);
		}

		// Token: 0x06004A21 RID: 18977 RVA: 0x0020CD64 File Offset: 0x0020AF64
		[o_00__("0351")]
		public static string DecryptText(string Text, string Key, string IV)
		{
			OoO0O_OOoOO ooO0O_OOoOO = new OoO0O_OOoOO(Key, IV);
			string result;
			if (Text == null || Text.Length == 0)
			{
				result = "";
			}
			else
			{
				result = ooO0O_OOoOO.oo.O_00Oo0.(Text);
			}
			return result;
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x0020CD98 File Offset: 0x0020AF98
		[o_00__("1489")]
		public static string CRCCheckFile(string FileName)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRCFileCheck(FileName, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x0020CDC8 File Offset: 0x0020AFC8
		[o_00__("1490")]
		public static string CRCCheckString(string strValue)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRC32(strValue, strValue.Length, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x0020CE00 File Offset: 0x0020B000
		[o_00__("1491")]
		public static bool EncryptFile(string InFile, string OutFile, string PassWord)
		{
			return Operators.CompareString(InFile, OutFile, true) != 0 && o__Oo__OOO0_.FileEncrypt(InFile, OutFile, PassWord) == 1;
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x0020CE30 File Offset: 0x0020B030
		[o_00__("1492")]
		public static bool DecryptFile(string InFile, string OutFile, string PassWord)
		{
			return Operators.CompareString(InFile, OutFile, true) != 0 && o__Oo__OOO0_.FileDecrypt(InFile, OutFile, PassWord) == 1;
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x0020CE5D File Offset: 0x0020B05D
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			return new oo000(A_1, A_2).o_oOo0o.O00oO.(A_0);
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x0020CE6C File Offset: 0x0020B06C
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			oo000 oo = new oo000(A_1, A_2);
			string result;
			if (A_0 == null || A_0.Length == 0)
			{
				result = "";
			}
			else
			{
				result = oo.o_.ooo.(A_0);
			}
			return result;
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x0020CEA0 File Offset: 0x0020B0A0
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			OoO0O_OOoOO ooO0O_OOoOO = new OoO0O_OOoOO(A_1, A_2);
			string result;
			if (A_0 == null || A_0.Length == 0)
			{
				result = "";
			}
			else
			{
				result = ooO0O_OOoOO.oo.O_00Oo0.(A_0);
			}
			return result;
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x0020CED4 File Offset: 0x0020B0D4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRCFileCheck(A_0, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06004A2A RID: 18986 RVA: 0x0020CF04 File Offset: 0x0020B104
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			byte[] inArray = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return Convert.ToBase64String(inArray);
		}
	}
}
