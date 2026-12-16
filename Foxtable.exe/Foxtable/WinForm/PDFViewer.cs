using System;
using System.IO;
using System.Runtime.InteropServices;
using C1.Win.C1Document;
using C1.Win.FlexViewer;

namespace Foxtable.WinForm
{
	// Token: 0x0200050C RID: 1292
	[ComVisible(true)]
	public class PDFViewer : Control
	{
		// Token: 0x0600546A RID: 21610 RVA: 0x00258110 File Offset: 0x00256310
		internal PDFViewer(C1FlexViewer A_0) : base(A_0, ControlTypeEnum.PDFViewer)
		{
			this.O00Oo._0Oo0. = A_0;
			this.O00Oo._0Oo0..Ribbon.ConfigToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.TopToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.BottomToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.Qat.Visible = false;
			this.O00Oo._0Oo0..ShowOutlines = true;
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x0600546B RID: 21611 RVA: 0x00258191 File Offset: 0x00256391
		// (set) Token: 0x0600546C RID: 21612 RVA: 0x002581A3 File Offset: 0x002563A3
		public bool RibbonVisible
		{
			get
			{
				return this.O00Oo._0Oo0..Ribbon.Visible;
			}
			set
			{
				this.O00Oo._0Oo0..Ribbon.Visible = value;
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x002581B6 File Offset: 0x002563B6
		// (set) Token: 0x0600546E RID: 21614 RVA: 0x002581C8 File Offset: 0x002563C8
		public bool StatusBarVisible
		{
			get
			{
				return this.O00Oo._0Oo0..StatusBar.Visible;
			}
			set
			{
				this.O00Oo._0Oo0..StatusBar.Visible = value;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x0600546F RID: 21615 RVA: 0x002581DB File Offset: 0x002563DB
		public C1FlexViewer BaseViewer
		{
			get
			{
				return this.O00Oo._0Oo0.;
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06005470 RID: 21616 RVA: 0x002581E3 File Offset: 0x002563E3
		public RibbonElements RibbonElements
		{
			get
			{
				return this.O00Oo._0Oo0..RibbonElements;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06005471 RID: 21617 RVA: 0x002581F0 File Offset: 0x002563F0
		public StatusBarElements StatusBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..StatusBarElements;
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x002581FD File Offset: 0x002563FD
		public SearchBarElements SearchBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..SearchBarElements;
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06005473 RID: 21619 RVA: 0x0025820A File Offset: 0x0025640A
		public ContextMenuElements ContextMenuElements
		{
			get
			{
				return this.O00Oo._0Oo0..ContextMenuElements;
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x00258217 File Offset: 0x00256417
		public ToolBarElements ToolBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..ToolBarElements;
			}
		}

		// Token: 0x06005475 RID: 21621 RVA: 0x00258224 File Offset: 0x00256424
		public void ExecuteAction(FlexViewerAction action)
		{
			this.O00Oo._0Oo0..ExecuteAction(action);
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06005476 RID: 21622 RVA: 0x00258232 File Offset: 0x00256432
		// (set) Token: 0x06005477 RID: 21623 RVA: 0x0025823C File Offset: 0x0025643C
		public PDFCreator SourceDocument
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
			set
			{
				this.O0__o00_0_.0_. = value;
				C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
				MemoryStream memoryStream = new MemoryStream();
				value.Save(memoryStream);
				c1PdfDocumentSource.LoadFromStream(memoryStream);
				memoryStream.Close();
				memoryStream.Dispose();
				this.O00Oo._0Oo0..DocumentSource = c1PdfDocumentSource;
			}
		}

		// Token: 0x06005478 RID: 21624 RVA: 0x00258284 File Offset: 0x00256484
		public void LoadFromFile(string file)
		{
			C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
			c1PdfDocumentSource.LoadFromFile(file);
			this.O00Oo._0Oo0..DocumentSource = c1PdfDocumentSource;
		}

		// Token: 0x040022B8 RID: 8888
		private C1FlexViewer <<EMPTY_NAME>>;

		// Token: 0x040022B9 RID: 8889
		private PDFCreator <<EMPTY_NAME>>;
	}
}
