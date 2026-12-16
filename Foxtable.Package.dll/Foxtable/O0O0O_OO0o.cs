using System;
using System.IO;
using System.IO.Compression;
using System.Net;

namespace Foxtable
{
	// Token: 0x020001FA RID: 506
	internal class O0O0O_OO0o
	{
		// Token: 0x06001862 RID: 6242 RVA: 0x0009F589 File Offset: 0x0009D789
		internal O0O0O_OO0o(string A_0, HttpListenerResponse A_1)
		{
			this.o_0Oo0_oo.o0. = A_0;
			this.o_0Oo0_oo.o0. = A_1;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0009F5A0 File Offset: 0x0009D7A0
		internal void <<EMPTY_NAME>>(object A_0)
		{
			FileStream fileStream = new FileStream(this.o_0Oo0_oo.o0., FileMode.Open, FileAccess.Read, FileShare.Read);
			Stream stream = this.o_0Oo0_oo.o0..OutputStream;
			try
			{
				if (this.o_0Oo0_oo.o0..Headers["Content-Encoding"] == null)
				{
					this.o_0Oo0_oo.o0..ContentLength64 = fileStream.Length;
				}
				else if (this.o_0Oo0_oo.o0..Headers["Content-Encoding"].Contains("gzip"))
				{
					stream = new GZipStream(this.o_0Oo0_oo.o0..OutputStream, CompressionMode.Compress, false);
				}
				else if (this.o_0Oo0_oo.o0..Headers["Content-Encoding"].Contains("deflate"))
				{
					stream = new DeflateStream(this.o_0Oo0_oo.o0..OutputStream, CompressionMode.Compress, false);
				}
				else
				{
					this.o_0Oo0_oo.o0..ContentLength64 = fileStream.Length;
				}
				byte[] array = new byte[51201];
				int num = fileStream.Read(array, 0, array.Length);
				while (num > 0 && stream.CanWrite)
				{
					stream.Write(array, 0, num);
					num = fileStream.Read(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				try
				{
					fileStream.Close();
					stream.Flush();
					stream.Close();
					if (stream != this.o_0Oo0_oo.o0..OutputStream)
					{
						this.o_0Oo0_oo.o0..OutputStream.Close();
					}
					this.o_0Oo0_oo.o0..Close();
					this.o_0Oo0_oo.o0..Abort();
				}
				catch (Exception ex2)
				{
				}
			}
		}

		// Token: 0x04000A22 RID: 2594
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A23 RID: 2595
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
