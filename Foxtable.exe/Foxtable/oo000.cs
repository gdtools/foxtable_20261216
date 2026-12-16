using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044A RID: 1098
	internal class oo000
	{
		// Token: 0x06004A16 RID: 18966 RVA: 0x0020CB94 File Offset: 0x0020AD94
		private byte[] <<EMPTY_NAME>>(string A_0, int A_1)
		{
			HashAlgorithm hashAlgorithm = new SHA1CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			return (byte[])Utils.CopyArray(hashAlgorithm.ComputeHash(bytes), new byte[A_1 - 1 + 1]);
		}

		// Token: 0x06004A17 RID: 18967 RVA: 0x0020CBCC File Offset: 0x0020ADCC
		public oo000(string A_0, string A_1)
		{
			this.o_oOo0o.O00oO. = new TripleDESCryptoServiceProvider();
			this.o_oOo0o.O00oO..Key = this.o_oOo0o.O00oO.(A_0, this.o_oOo0o.O00oO..KeySize / 8);
			this.o_oOo0o.O00oO..IV = this.o_oOo0o.O00oO.(A_1, this.o_oOo0o.O00oO..BlockSize / 8);
		}

		// Token: 0x06004A18 RID: 18968 RVA: 0x0020CC28 File Offset: 0x0020AE28
		internal string <<EMPTY_NAME>>(string A_0)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, this.o_oOo0o.O00oO..CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x06004A19 RID: 18969 RVA: 0x0020CC74 File Offset: 0x0020AE74
		internal string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.Length % 4 != 0)
			{
				result = "";
			}
			else
			{
				byte[] array = Convert.FromBase64String(A_0);
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, this.o_oOo0o.O00oO..CreateDecryptor(), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				result = Encoding.Unicode.GetString(memoryStream.ToArray());
			}
			return result;
		}

		// Token: 0x04001E18 RID: 7704
		private TripleDESCryptoServiceProvider <<EMPTY_NAME>>;
	}
}
