using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Web;
using C1.C1Word;

namespace Foxtable
{
	// Token: 0x020001F7 RID: 503
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_0___0
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x0009F1A8 File Offset: 0x0009D3A8
		internal O_0___0(HttpListenerResponse A_0, WordCreator A_1, string A_2, bool A_3)
		{
			this.o0oO0__.oo__. = A_0;
			this.o0oO0__.oo__. = A_1;
			this.o0oO0__.oo__. = A_2;
			this.o0oO0__.oo__. = A_3;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0009F1D0 File Offset: 0x0009D3D0
		internal void <<EMPTY_NAME>>(object A_0)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				this.o0oO0__.oo__..Save(memoryStream, FileFormat.OpenXml);
				memoryStream.Position = 0L;
				if (this.o0oO0__.oo__.)
				{
					this.o0oO0__.oo__..ContentType = "application/msword";
					this.o0oO0__.oo__..AddHeader("Content-Disposition", "inline;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o0oO0__.oo__.), this.o0oO0__.oo__..ContentEncoding));
				}
				else
				{
					this.o0oO0__.oo__..ContentType = "application/octet-stream";
					this.o0oO0__.oo__..AddHeader("Content-Disposition", "attachment;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o0oO0__.oo__.), this.o0oO0__.oo__..ContentEncoding));
				}
				this.o0oO0__.oo__..ContentLength64 = memoryStream.Length;
				byte[] array = new byte[51201];
				int num = memoryStream.Read(array, 0, array.Length);
				while (num > 0 && this.o0oO0__.oo__..OutputStream.CanWrite)
				{
					this.o0oO0__.oo__..OutputStream.Write(array, 0, num);
					num = memoryStream.Read(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.o0oO0__.oo__..OutputStream.Close();
				this.o0oO0__.oo__..Close();
				this.o0oO0__.oo__..Abort();
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
		}

		// Token: 0x04000A18 RID: 2584
		private WordCreator <<EMPTY_NAME>>;

		// Token: 0x04000A19 RID: 2585
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A1A RID: 2586
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A1B RID: 2587
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
