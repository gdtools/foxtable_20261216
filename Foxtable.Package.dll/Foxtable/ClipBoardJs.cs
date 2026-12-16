using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020000F8 RID: 248
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ClipBoardJs
	{
		// Token: 0x06000D5D RID: 3421 RVA: 0x0005F21D File Offset: 0x0005D41D
		public void SetDataObject(object data)
		{
			Clipboard.SetDataObject(RuntimeHelpers.GetObjectValue(data));
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0005F22A File Offset: 0x0005D42A
		public void SetImage(Image image)
		{
			Clipboard.SetImage(image);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0005F232 File Offset: 0x0005D432
		public void SetData(string format, object data)
		{
			Clipboard.SetData(format, RuntimeHelpers.GetObjectValue(data));
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0005F240 File Offset: 0x0005D440
		public void SetAudio(Stream audioStream)
		{
			Clipboard.SetAudio(audioStream);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0005F248 File Offset: 0x0005D448
		public void SetAudio(byte[] audioBytes)
		{
			Clipboard.SetAudio(audioBytes);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0005F250 File Offset: 0x0005D450
		public void SetText(string text)
		{
			Clipboard.SetText(text);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0005F258 File Offset: 0x0005D458
		public void SetText(string text, TextDataFormat format)
		{
			Clipboard.SetText(text, format);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0005F261 File Offset: 0x0005D461
		public void Clear()
		{
			Clipboard.Clear();
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0005F268 File Offset: 0x0005D468
		public void SetDataObject(object data, bool copy, int retryTimes, int retryDelay)
		{
			Clipboard.SetDataObject(RuntimeHelpers.GetObjectValue(data), copy, retryTimes, retryDelay);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0005F279 File Offset: 0x0005D479
		public void SetDataObject(object data, bool copy)
		{
			Clipboard.SetDataObject(RuntimeHelpers.GetObjectValue(data), copy);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0005F287 File Offset: 0x0005D487
		public bool ContainsImage()
		{
			return Clipboard.ContainsImage();
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0005F28E File Offset: 0x0005D48E
		public bool ContainsText()
		{
			return Clipboard.ContainsText();
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0005F295 File Offset: 0x0005D495
		public bool ContainsText(TextDataFormat format)
		{
			return Clipboard.ContainsText(format);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0005F29D File Offset: 0x0005D49D
		public bool ContainsData(string format)
		{
			return Clipboard.ContainsData(format);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0005F2A5 File Offset: 0x0005D4A5
		public object GetData(string format)
		{
			return Clipboard.GetData(format);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0005F2AD File Offset: 0x0005D4AD
		public Image GetImage()
		{
			return Clipboard.GetImage();
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0005F2B4 File Offset: 0x0005D4B4
		public string GetText()
		{
			return Clipboard.GetText();
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0005F2BB File Offset: 0x0005D4BB
		public string GetText(TextDataFormat format)
		{
			return Clipboard.GetText(format);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0005F2C3 File Offset: 0x0005D4C3
		public bool ContainsAudio()
		{
			return Clipboard.ContainsAudio();
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0005F2CA File Offset: 0x0005D4CA
		public IDataObject GetDataObject()
		{
			return Clipboard.GetDataObject();
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0005F2D1 File Offset: 0x0005D4D1
		public bool ContainsFileDropList()
		{
			return Clipboard.ContainsFileDropList();
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0005F2D8 File Offset: 0x0005D4D8
		public Stream GetAudioStream()
		{
			return Clipboard.GetAudioStream();
		}
	}
}
